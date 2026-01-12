using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;
using Voucher = Aruba.Business.ReadModel.Voucher;
using VoucherDTO = Aruba.Business.DTO.Voucher;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessVoucherNotifications : OperationBase<DTO.ProcessVoucherNotificationsParameter, ReadModel.ProcessVoucherNotificationsResult, NullWorkflowOperationValidator<DTO.ProcessVoucherNotificationsParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessVoucherNotifications(DTO.ProcessVoucherNotificationsParameter parameter) : base(parameter) { }

        private static readonly DateTime OpenFiberWhiteArea2024VoucherStartDate = ConfigurationManager.AppSettings.Get("Fiber.Voucher.OpenFiberWhiteArea2024.StartDate").ToDateTime(new DateTime(2024, 4, 23));
        private static readonly DateTime OpenFiberWhiteArea2024VoucherEndDate = ConfigurationManager.AppSettings.Get("Fiber.Voucher.OpenFiberWhiteArea2024.EndDate").ToDateTime(new DateTime(2026, 1, 31));
        private static readonly string[] OpenFiberWhiteArea2024VoucherApplicableIstatCodes = (ConfigurationManager.AppSettings.Get("Fiber.Voucher.OpenFiberWhiteArea2024.ApplicableIstatCodes") ?? string.Empty)
            .Split(';')
            .Select(entry => entry.Trim())
            .Where(entry => !string.IsNullOrEmpty(entry))
            .Select(entry => entry.PadLeft(6, '0'))
            .ToArray();

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private CUST_ReadModelInterface custReadModelInterface;
        private NotificationHelper notificationHelper;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            notificationHelper = new NotificationHelper(custReadModelInterface);

            Result = new ReadModel.ProcessVoucherNotificationsResult
            {
                ToProcess = 0,
                Sent = 0,
                Failed = 0,
                Details = new List<ReadModel.ProcessVoucherNotificationDetail>()
            };

            try
            {
                List<ReadModel.FiberServiceVoucher> unprocessedVoucher = GetVouchersToProcessed();

                Result.ToProcess += unprocessedVoucher.Count;

                foreach (ReadModel.FiberServiceVoucher voucher in unprocessedVoucher)
                {
                    Process(voucher);
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_REMINDERS_COMMON_BATCHPROCESSINGFAILURE, ex);
            }

            if (Result.Failed > 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_REMINDERS_COMMON_PROCESSINGINCOMPLETE);
            }
        }

        private List<ReadModel.FiberServiceVoucher> GetVouchersToProcessed()
        {
            if (Parameter.FiberServiceVoucherTypeId == (int)DTO.Enums.FiberServiceVoucherType.OpenFiberWhiteArea2024)
            {
                DateTime processingOnUtc = DateTime.UtcNow;

                List<ReadModel.FiberServiceOpenFiberVoucherCandidate> openFiberVoucherCandidates = deliveryReadModelInterface.GetFiberServiceOpenFiberVoucherCandidates(OpenFiberWhiteArea2024VoucherStartDate, OpenFiberWhiteArea2024VoucherEndDate);
                foreach (ReadModel.FiberServiceOpenFiberVoucherCandidate openFiberVoucherCandidate in openFiberVoucherCandidates)
                {
                    if (!string.IsNullOrWhiteSpace(openFiberVoucherCandidate.ActivationIstatCode) && OpenFiberWhiteArea2024VoucherApplicableIstatCodes.Contains(openFiberVoucherCandidate.ActivationIstatCode.Trim().PadLeft(6, '0')))
                    {
                        deliveryModelInterface.CreateFiberServiceVoucher(
                            serviceId: openFiberVoucherCandidate.ServiceId,
                            code: string.Empty,
                            createdOnUtc: processingOnUtc,
                            updatedOnUtc: processingOnUtc,
                            fiberServiceVoucherType: DTO.Enums.FiberServiceVoucherType.OpenFiberWhiteArea2024
                        );
                    }
                }

                return deliveryReadModelInterface.GetFiberServiceVoucherUnprocessed(DTO.Enums.FiberServiceVoucherType.OpenFiberWhiteArea2024, includeNotActive: true);
            }

            return deliveryReadModelInterface.GetFiberServiceVoucherUnprocessed();
        }

        private void Process(ReadModel.FiberServiceVoucher voucher)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;
            var currentNumberOfAttempts = voucher.NumberOfAttempts + 1;
            bool isVoucherProcessed = false;

            try
            {
                if (voucher.Code == null)
                {
                    //get voucher code
                    voucher.Code = GetVoucherCode(voucher);
                    //store voucher code
                    deliveryModelInterface.SetFiberServiceVoucherCode(voucher.FiberServiceVoucherId, voucher.Code);
                }

                //send notification
                SendNotification(voucher);
                deliveryModelInterface.SetFiberServiceVoucherProcessed(voucher.FiberServiceVoucherId, true, currentNumberOfAttempts);
                isVoucherProcessed = true;
            }
            catch (WorkflowOperationException ex)
            {
                processingErrorCode = ex.MessageCode;
                processingException = ex.SystemException;
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_REMINDERS_COMMON_REMINDERPROCESSINGFAILURE;
                processingException = ex;
            }

            try
            {
                if (!isVoucherProcessed)
                {
                    //set voucher elaborated false
                    deliveryModelInterface.SetFiberServiceVoucherProcessed(voucher.FiberServiceVoucherId, false, currentNumberOfAttempts);
                }
            }
            catch (Exception)
            {
            }

            bool isProcessed = processingErrorCode == null;
            if (isProcessed)
            {
                Result.Sent++;
            }
            else
            {
                Result.Failed++;
            }

            Result.Details.Add(new ReadModel.ProcessVoucherNotificationDetail
            {
                FiberServiceVoucherId = voucher.FiberServiceVoucherId,
                IsProcessed = isProcessed,
                ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException),
            });
        }

        private void SendNotification(ReadModel.FiberServiceVoucher voucher)
        {
            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(voucher.ServiceId);
            ReadModel.Anagrafica customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);

            FiberCustomerNotification notificationData;

            switch (voucher.FiberServiceVoucherType)
            {
                case ReadModel.Enums.FiberServiceVoucherType.ArubaDrive:
                    notificationData = new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.Invio_Codice_Sconto,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                            new NTF.Parameter("CODICE_SCONTO", voucher.Code),
                            new NTF.Parameter("COGNOME", customer.CognomeRs),
                            new NTF.Parameter("LOGIN", service.Login),
                            new NTF.Parameter("NOME", customer.Nome)
                        },
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = false,
                        SendSmsToContactPerson = false,
                        SendOnce = true,
                        ContextCode = voucher.FiberServiceVoucherId.ToString()
                    };
                    break;

                case ReadModel.Enums.FiberServiceVoucherType.Purilian:
                    notificationData = new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.Invio_Voucher_Code,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                            new NTF.Parameter("COGNOME", customer.CognomeRs),
                            new NTF.Parameter("LOGIN", service.Login),
                            new NTF.Parameter("NOME", customer.Nome),
                            new NTF.Parameter("VOUCHER_CODE", voucher.Code),
                        },
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = false,
                        SendSmsToContactPerson = false,
                        SendOnce = true,
                        ContextCode = voucher.FiberServiceVoucherId.ToString()
                    };
                    break;

                case ReadModel.Enums.FiberServiceVoucherType.OpenFiberWhiteArea2024:
                    notificationData = new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.Codice_Voucher_Open_fiber,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                            new NTF.Parameter("COGNOME", customer.CognomeRs),
                            new NTF.Parameter("DATAFINE", OpenFiberWhiteArea2024VoucherEndDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
                            new NTF.Parameter("LOGIN", service.Login),
                            new NTF.Parameter("NOME", customer.Nome),
                            new NTF.Parameter("NUMEROCOMUNI", OpenFiberWhiteArea2024VoucherApplicableIstatCodes.Length)
                        },
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = false,
                        SendSmsToContactPerson = false,
                        SendOnce = true,
                        ContextCode = voucher.FiberServiceVoucherId.ToString()
                    };
                    break;

                default:
                    throw new Exception(string.Format("Cannot generate voucher for order {0}: FiberServiceVoucherType is not implemented", voucher.FiberServiceVoucherId));
            }

            notificationHelper.SendCustomerNotification(service, voucher.OrderId, notificationData);
        }

        public string GetVoucherCode(ReadModel.FiberServiceVoucher voucher)
        {
            switch (voucher.FiberServiceVoucherType)
            {
                case ReadModel.Enums.FiberServiceVoucherType.ArubaDrive:
                    {
                        VoucherDTO.VoucherTemplateInfo templateInfo = new VoucherDTO.VoucherTemplateInfo()
                        {
                            Company = UserContext.CompanyCode,
                            ValidityDate = voucher.CreatedOnUtc,
                            ProductFamilyCodes = new List<string>() { "6" } //connectivity
                        };

                        //retrieve voucher code:
                        var response = ExecuteWorkflow("Aruba.Workflow.ArubaWF.Voucher", "Aruba.Workflow.ArubaWF.Voucher.WFVoucher.WFGenerateTemplateVoucher", templateInfo, false);

                        if (response == null)
                            throw new Exception(string.Format("Cannot generate voucher for order {0}: voucher workflow response was null", voucher.FiberServiceVoucherId));

                        if (!response.Success)
                            throw new Exception(string.Format("Cannot generate voucher for order {0}: {1} [{2}]", voucher.FiberServiceVoucherId, response.Error.Message, response.Error.SystemException.Message));

                        //Getting connectivity voucher
                        var template = response.GetResultValue<Voucher.GetVoucherResult>();

                        if (string.IsNullOrWhiteSpace(template?.Code))
                            throw new Exception(string.Format("Cannot generate voucher code for order {0}: {1} [{2}]", voucher.FiberServiceVoucherId, response.Error.Message, response.Error.SystemException.Message));

                        return template.Code;
                    }

                case ReadModel.Enums.FiberServiceVoucherType.Purilian:
                    string code = ConfigurationManager.AppSettings.Get("Fiber.Voucher.Purilian.Code") ?? string.Empty;

                    if (string.IsNullOrEmpty(code))
                    {
                        throw new Exception(string.Format("Cannot generate voucher for order {0}: code is empty", voucher.FiberServiceVoucherId));
                    }

                    return code;

                default:
                    throw new Exception(string.Format("Cannot generate voucher for order {0}: FiberServiceVoucherType is not implemented", voucher.FiberServiceVoucherId));
            }


        }

        public override void Reverse()
        {
        }
    }
}