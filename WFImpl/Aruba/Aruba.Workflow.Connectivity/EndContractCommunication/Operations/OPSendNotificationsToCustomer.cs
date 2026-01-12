using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.Connectivity.EndContractCommunication.Operations
{
    public class OPSendNotificationsToCustomer : OperationBase<DTO.EndContractCommunicationSendNotificationParameters, ReadModel.EndContractCommunicationSendNotificationResponse, NullWorkflowOperationValidator<DTO.EndContractCommunicationSendNotificationParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly COMM_ReadModelInterface commReadModelInterface;
        private readonly CUST_ReadModelInterface custReadModelInterface;

        private readonly CatalogResolver catalogResolver;

        public OPSendNotificationsToCustomer(DTO.EndContractCommunicationSendNotificationParameters parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);

            catalogResolver = new CatalogResolver(commReadModelInterface);

            deliveryReadModelInterface.ReplaceDAL(deliveryModelInterface.GetDAL());
        }

        public override void Run()
        {
            var notificationHelper = new NotificationHelper(custReadModelInterface);

            Result = new ReadModel.EndContractCommunicationSendNotificationResponse();

            try
            {
                var fiberServiceToSendEndContractCommunicationList = deliveryReadModelInterface.GetFiberServiceToSendEndContractCommunications();

                foreach (var fiberServiceToSendECC in fiberServiceToSendEndContractCommunicationList)
                {
                    var currentResultDetail = new ReadModel.EndContractCommunicationSendNotificationResponseDetail();
                    Result.Details.Add(currentResultDetail);
                    Result.Picked++;
 
                    currentResultDetail.ServiceId = fiberServiceToSendECC.ServiceId;

                    try
                    {
                        deliveryModelInterface.BeginTransaction();

                        var fiberService = deliveryReadModelInterface.GetFiberService(fiberServiceToSendECC.ServiceId);
                        var customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(fiberService.CustomerID);
                        if (customer == null)
                        {
                            throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ENDCONTRACTCOMMUNICATION_OPSENDNOTIFACIONTOCUSTOMER_INVALIDCUSTOMER);
                        }

                        var miseVoucherAmount = 0;
                        decimal? monthlyFee = null;

                        if (fiberServiceToSendECC.IsMiseVoucherActive)
                        {
                            miseVoucherAmount = GetMiseVoucherAmount(fiberServiceToSendECC.DiscountCode);

                            var orderHelper = new CatalogOrderHelper(catalogResolver.GetCatalog(fiberService.PriceListCode));
                            monthlyFee = orderHelper.GetProductBasePrice(fiberService.FiberServiceTypeCode, ReadModel.Enums.PricingType.Renew);

                            if (!monthlyFee.HasValue)
                            {
                                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ENDCONTRACTCOMMUNICATION_OPSENDNOTIFACIONTOCUSTOMER_INVALIDMONTHLYFEE);
                            }
                        }

                        var notificationKey = fiberServiceToSendECC.ContractEndDate.Value.ToString("yyyyMMdd");
                        
                        try
                        {
                            notificationHelper.SendCustomerNotification(fiberService, null, GetNotificationData(fiberServiceToSendECC, fiberService, customer, miseVoucherAmount, monthlyFee));

                            Result.Processed++;
                            currentResultDetail.NotificationId = deliveryModelInterface.CreateServiceNotification(fiberServiceToSendECC.ServiceId, DTO.Enums.ServiceNotificationType.EndContract, notificationKey, DTO.Enums.ServiceNotificationStatus.Sent, DateTime.UtcNow);
                        }
                        catch (Exception ex)
                        {
                            Result.InError++;
                            currentResultDetail.NotificationId = deliveryModelInterface.CreateServiceNotification(fiberServiceToSendECC.ServiceId, DTO.Enums.ServiceNotificationType.EndContract, notificationKey, DTO.Enums.ServiceNotificationStatus.SentWithError, DateTime.UtcNow, ex.Message);
                        }

                        deliveryModelInterface.CommitTransaction();
                        currentResultDetail.IsProcessed = true;
                    }
                    catch (Exception ex)
                    {
                        deliveryModelInterface.RollbackTransaction();

                        currentResultDetail.ProcessingFail = ex.ToString();
                        Result.Failed++;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ENDCONTRACTCOMMUNICATION_OPSENDNOTIFACIONTOCUSTOMER, ex);
            }
        }
        
        /// <summary>
        /// Recupera importo voucher da Aruba.Workflow.Connectivity.config
        /// </summary>
        /// <param name="miseDiscountCode"></param>
        /// <returns></returns>
        /// <exception cref="WorkflowOperationException"></exception>
        private int GetMiseVoucherAmount(string miseDiscountCode)
        {
            if (string.IsNullOrEmpty(miseDiscountCode))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ENDCONTRACTCOMMUNICATION_OPSENDNOTIFACIONTOCUSTOMER_INVALIDDISCOUNTCODE);
            }

            var configKey = ConfigurationManager.AppSettings.Get($"FiberService.MiseVoucherAmount.{miseDiscountCode.ToUpper()}");
            if (string.IsNullOrEmpty(configKey))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ENDCONTRACTCOMMUNICATION_OPSENDNOTIFACIONTOCUSTOMER_DISCOUNTCODENOTFOUND.AddPar(configKey));
            }

            var miseVoucherAmount = 0;
            if (!int.TryParse(configKey, out miseVoucherAmount))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ENDCONTRACTCOMMUNICATION_OPSENDNOTIFACIONTOCUSTOMER_INVALIDDISCOUNTCODECONFIG.AddPar(configKey));
            }

            return miseVoucherAmount;
        }

        private FiberCustomerNotification GetNotificationData(ReadModel.FiberServiceToSendEndContractCommunication fiberServiceToSendEndContractCommunication, ReadModel.FiberService fiberService, ReadModel.Anagrafica customer, int miseVoucherAmount, decimal? monthlyFee)
        {
            ReadModel.FiberServiceBillingRate billingRate = deliveryReadModelInterface.GetFiberServiceBillingRates(fiberService.ServiceID).Single();
            decimal normalizedVatRate = billingRate.OrderVatRate + 1;
            
            return new FiberCustomerNotification
            {
                Type = NTF.NotificationTypes.EndOfContract,
                Parameters = new List<NTF.Parameter>
                {
                    new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                    new NTF.Parameter("COGNOME", customer.CognomeRs),
                    new NTF.Parameter("DATA_RINNOVO",  FormatDate(fiberServiceToSendEndContractCommunication.ContractEndDate)),
                    new NTF.Parameter("DURATA_CONTRATTO", fiberServiceToSendEndContractCommunication.DefaultContractDurationMonths.ToString()),
                    new NTF.Parameter("IMPORTO_VOUCHER", FormatCurrency(miseVoucherAmount)),
                    new NTF.Parameter("IS_MISE", fiberServiceToSendEndContractCommunication.IsMiseVoucherActive ? "SI": "NO"),
                    new NTF.Parameter("LOGIN", fiberService.Login),
                    new NTF.Parameter("NOME", customer.Nome),
                    new NTF.Parameter("SERVIZIO", fiberServiceToSendEndContractCommunication.FiberServiceTypeDescription),
                    new NTF.Parameter("CANONE_MENSILE", monthlyFee.HasValue ? FormatCurrency(monthlyFee.Value * normalizedVatRate) : string.Empty),
                },
                SendEmailToCustomer = true,
                SendSmsToCustomer = false,
                SendSmsToContactPerson = false,
                SendOnce = true,
                ContextCode = $"FiberCustomerNotification_{Guid.NewGuid()}"
            };
        }

        private static string FormatDate(DateTime? dateTime) => dateTime != null ? dateTime.Value.ToString("dd/MM/yyyy") : string.Empty;
        private static string FormatCurrency(decimal value) => Math.Round(value, 2).ToString("C", CultureInfo.GetCultureInfo("it-IT"));
        
        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
