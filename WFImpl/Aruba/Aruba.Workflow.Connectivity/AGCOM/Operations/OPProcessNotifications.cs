using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using static Aruba.Workflow.Connectivity.Common.ServiceOrder.ServiceOrderContents;
using Aruba.Workflow.Connectivity.Common.ServiceOrder;
using System.Threading;

namespace Aruba.Workflow.Connectivity.AGCOM.Operations
{
    public class OPProcessNotifications : OperationBase<DTO.FiberServiceComplianceCommunicationProcessAndSendParameters, ReadModel.FiberServiceComplianceCommunicationProcessAndSendResult, NullWorkflowOperationValidator<DTO.FiberServiceComplianceCommunicationProcessAndSendParameters>>
    {
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private readonly CUST_ReadModelInterface custReadModelInterface;
        private readonly COMM_ReadModelInterface commReadModelInterface;

        private readonly CatalogResolver catalogResolver;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessNotifications(DTO.FiberServiceComplianceCommunicationProcessAndSendParameters parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            commReadModelInterface = new COMM_ReadModelInterface(UserContext);

            deliveryReadModelInterface.ReplaceDAL(deliveryModelInterface.GetDAL());

            catalogResolver = new CatalogResolver(commReadModelInterface);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceComplianceCommunicationProcessAndSendResult();

            PrepareNotifications();
            SendNotifications();
        }

        #region Prepare

        private void PrepareNotifications()
        {
            try
            {
                var toProcess = deliveryReadModelInterface.GetFiberServiceComplianceCommunications(DTO.Enums.ServiceNotificationsStatuses.ToBeProcessed);
                foreach (var communication in toProcess)
                {
                    var currentResultDetail = new ReadModel.FiberServiceComplianceCommunicationProcessDetail();
                    Result.Process.Details.Add(currentResultDetail);
                    Result.Process.Picked++;

                    currentResultDetail.Id = communication.FiberServiceComplianceCommunicationId;
                    currentResultDetail.Year = communication.Year;
                    currentResultDetail.CommunicationTypes = communication.CommunicationType;

                    deliveryModelInterface.SetFiberServiceComplianceCommunicationExecutionStarted(communication.FiberServiceComplianceCommunicationId, DateTime.UtcNow);

                    try
                    {
                        deliveryModelInterface.BeginTransaction();

                        var fiberServices = PrepareFiberServices(currentResultDetail, communication.CommunicationType);
                        InsertCommunicationDetails(communication.FiberServiceComplianceCommunicationId, fiberServices);

                        deliveryModelInterface.SetFiberServiceComplianceCommunicationStatus(communication.FiberServiceComplianceCommunicationId, DTO.Enums.ServiceNotificationsStatuses.Processed);

                        deliveryModelInterface.CommitTransaction();

                        currentResultDetail.IsProcessed = true;
                        Result.Process.Processed++;
                    }
                    catch (Exception ex)
                    {
                        deliveryModelInterface.RollbackTransactionSafe();

                        currentResultDetail.ProcessingFail = ex.ToString();
                        Result.Process.Failed++;

                        deliveryModelInterface.SetFiberServiceComplianceCommunicationStatus(communication.FiberServiceComplianceCommunicationId, DTO.Enums.ServiceNotificationsStatuses.ProcessedWithErrors, ex.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AGCOM_PREPARENOTIFICATION, ex);
            }
        }

        private List<ReadModel.FiberServiceComplianceCommunicationDetails> PrepareFiberServices(
    ReadModel.FiberServiceComplianceCommunicationProcessDetail currentResultDetail,
    ReadModel.Enums.FiberServiceComplianceCommunicationTypes fiberServiceComplianceCommunicationType)
        {
            var result = new List<ReadModel.FiberServiceComplianceCommunicationDetails>();
            IEnumerable<int> fiberServiceIds;

            switch (fiberServiceComplianceCommunicationType)
            {
                case ReadModel.Enums.FiberServiceComplianceCommunicationTypes.EconomicAgreementCommunication:
                    fiberServiceIds = deliveryReadModelInterface.GetFiberServices(connectivityStatusIds: "5,6").Select(x => x.ServiceId);
                    break;

                case ReadModel.Enums.FiberServiceComplianceCommunicationTypes.AnnualContractCommunication:
                    fiberServiceIds = deliveryReadModelInterface.GetFiberServicesForAnnualContractCommunication();
                    break;

                default:
                    return result; // Unknown type; return empty list
            }

            foreach (var fiberServiceId in fiberServiceIds)
            {
                try
                {
                    var fiberService = deliveryReadModelInterface.GetFiberService(fiberServiceId);
                    var customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(fiberService.CustomerID);
                    var billingRate = deliveryReadModelInterface.GetFiberServiceBillingRates(fiberServiceId).Single();

                    var baseFiberServiceOrderItem = ContentProduct.Create(fiberService.FiberServiceTypeCode, fiberService.PriceListCode)
                        .ToServiceOrderItem(catalogResolver.GetCatalog, null, ReadModel.Enums.PricingType.Renew);

                    var hasVoice = fiberService.VoiceAdditionalServiceId.HasValue
                        && fiberService.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.ToBeDeactivated
                        && fiberService.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.Deactivating
                        && fiberService.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.Deactivated
                        && fiberService.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.DeactivatingError
                        && fiberService.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.ActivationCanceled;

                    result.Add(new ReadModel.FiberServiceComplianceCommunicationDetails
                    {
                        FiberServiceComplianceCommunicationServiceTypeId = ReadModel.Enums.FiberServiceComplianceCommunicationServiceTypes.Fibra,
                        ServiceId = fiberServiceId,
                        LineIdentificationCode = fiberService.OFResourceId,
                        Login = fiberService.Login,
                        CustomerSurname = customer.CognomeRs,
                        CustomerName = customer.Nome,
                        Email = customer.Email,
                        Service = fiberService.FiberServiceTypeDescription,
                        HasVoice = fiberService.VoiceIncluded || hasVoice,
                        ContractRenewDate = fiberService.ContractRenewDate,
                        OrderId = fiberService.OrderID,
                        PeriodFeePriceList = baseFiberServiceOrderItem.Price * fiberService.Duration,
                        PeriodFeePromotion = GetFiberServicePeriodFeePromotion(fiberService, baseFiberServiceOrderItem),
                        ActivationCost = 0,
                        VatRate = billingRate.OrderVatRate * 100,
                        PaymentPeriod = fiberService.Duration
                    });
                }
                catch (ApplicationException ex)
                {
                    currentResultDetail.ProcessingErrors.Add($"Fiber service {fiberServiceId} error {ex.Message}");
                }
                catch (Exception ex)
                {
                    currentResultDetail.ProcessingErrors.Add($"Fiber service {fiberServiceId} exception {ex}");
                }
            }

            return result;
        }

        private decimal? GetFiberServicePeriodFeePromotion(ReadModel.FiberService fiberService, ServiceOrderItem baseFiberServiceOrderItem)
        {
            List<ReadModel.FiberServiceAppliedDiscount> appliedDiscounts = deliveryReadModelInterface.GetFiberServiceAppliedDiscounts(fiberService.ServiceID)
                .Where(discount => discount.IsCurrent && !discount.IsVoucher)
                .ToList();

            ServiceOrderDiscountMatcher discountMatcher = ServiceOrderDiscountMatchingContext.FromService(fiberService, appliedDiscounts)
                .GetMatcher(commReadModelInterface);

            List<DiscountToApply> discountsToApply = discountMatcher.GetRenewDiscounts(new List<ServiceOrderItem> { baseFiberServiceOrderItem });

            decimal regularPeriodCost = baseFiberServiceOrderItem.Price * fiberService.Duration;
            decimal periodDiscount = discountsToApply.Sum(discount => discount.Amount);

            if (periodDiscount == 0)
            {
                return null;
            }

            if (fiberService.IsMise)
            {
                ServiceOrderItem miseOnlyVatItem = ContentProduct.Create("FIBER_EXTRA_MISE_VAT", fiberService.PriceListCode)
                    .ToServiceOrderItem(catalogResolver.GetCatalog, new List<string> { baseFiberServiceOrderItem.Product.ProductCode }, ReadModel.Enums.PricingType.Renew);

                return miseOnlyVatItem.Price;
            }

            return Math.Max(regularPeriodCost - periodDiscount, 0);
        }

        private void InsertCommunicationDetails(int complianceCommunicationId, List<ReadModel.FiberServiceComplianceCommunicationDetails> complianceCommunicationDetails)
        {
            foreach (var currentDetail in complianceCommunicationDetails)
            {
                deliveryModelInterface.CreateFiberServiceComplianceCommunicationDetail(complianceCommunicationId,
                    DTO.Enums.FiberServiceComplianceCommunicationDetailStatuses.NotSent,
                    (DTO.Enums.FiberServiceComplianceCommunicationServiceTypes)currentDetail.FiberServiceComplianceCommunicationServiceTypeId,
                    currentDetail.ServiceId, currentDetail.LineIdentificationCode,
                    currentDetail.Login, currentDetail.CustomerSurname, currentDetail.CustomerName, currentDetail.Email,
                    currentDetail.Service,
                    currentDetail.HasVoice,
                    currentDetail.ContractRenewDate,
                    currentDetail.OrderId,
                    currentDetail.PeriodFeePriceList,
                    currentDetail.PeriodFeePromotion,
                    currentDetail.ActivationCost,
                    currentDetail.VatRate,
                    currentDetail.PaymentPeriod);
            }
        }

        #endregion

        #region Send

        private void SendNotifications()
        {
            var toSend = deliveryReadModelInterface.GetFiberServiceComplianceCommunications(DTO.Enums.ServiceNotificationsStatuses.Processed);
            foreach (var communication in toSend)
            {
                var currentResultDetail = new ReadModel.FiberServiceComplianceCommunicationSendDetail();
                Result.Send.Details.Add(currentResultDetail);
                Result.Send.Picked++;

                currentResultDetail.Id = communication.FiberServiceComplianceCommunicationId;
                currentResultDetail.Year = communication.Year;
                currentResultDetail.CommunicationTypes = communication.CommunicationType;

                try
                {
                    deliveryModelInterface.BeginTransaction();

                    SendNotification(communication, currentResultDetail);

                    deliveryModelInterface.CommitTransaction();

                    currentResultDetail.IsProcessed = true;
                    Result.Send.Processed++;
                }
                catch (Exception ex)
                {
                    deliveryModelInterface.RollbackTransactionSafe();

                    currentResultDetail.ProcessingFail = ex.ToString();
                    Result.Send.Failed++;

                    deliveryModelInterface.SetFiberServiceComplianceCommunicationStatus(communication.FiberServiceComplianceCommunicationId, DTO.Enums.ServiceNotificationsStatuses.SentWithErrors, ex.ToString());
                }

            }
        }

        private void SendNotification(ReadModel.FiberServiceComplianceCommunications communication, ReadModel.FiberServiceComplianceCommunicationSendDetail currentResultDetail)
        {
            var details = deliveryReadModelInterface.GetFiberServiceComplianceCommunicationDetails(communication.FiberServiceComplianceCommunicationId)
                .Where(fsccd => fsccd.FiberServiceComplianceCommunicationDetailStatusId != ReadModel.Enums.FiberServiceComplianceCommunicationDetailStatuses.Sent);
            var communicationStatus = DTO.Enums.ServiceNotificationsStatuses.Sent;

            const int SendBatchSize = 50;
            const float SendBatchDurationSeconds = 1;

            var sentCounter = 0;
            var sendBatchStartDate = DateTime.Now;

            foreach (var notification in details)
            {
                try
                {
                    CheckNotificationFields(notification);
                    SendMail(notification, communication.CommunicationType);

                    deliveryModelInterface.SetFiberServiceComplianceCommunicationDetailStatus(notification.FiberServiceComplianceCommunicationDetailId, DTO.Enums.FiberServiceComplianceCommunicationDetailStatuses.Sent, sendAtUtc: DateTime.UtcNow);
                    currentResultDetail.Sent++;
                }
                catch (Exception ex)
                {
                    deliveryModelInterface.SetFiberServiceComplianceCommunicationDetailStatus(notification.FiberServiceComplianceCommunicationDetailId, DTO.Enums.FiberServiceComplianceCommunicationDetailStatuses.Error, ex.Message, DateTime.UtcNow);
                    communicationStatus = DTO.Enums.ServiceNotificationsStatuses.SentWithErrors;

                    currentResultDetail.ProcessingErrors.Add($"{notification.FiberServiceComplianceCommunicationServiceTypeId.ToString()} service {notification.ServiceId} error {ex}");
                    currentResultDetail.SentWithError++;
                }

                sentCounter++;
                if (sentCounter % SendBatchSize == 0)
                {
                    var deltaTime = DateTime.Now - sendBatchStartDate;
                    if (deltaTime <= TimeSpan.FromSeconds(SendBatchDurationSeconds))
                    {
                        Thread.Sleep(deltaTime);
                    }

                    sendBatchStartDate = DateTime.Now;
                }
            }

            deliveryModelInterface.SetFiberServiceComplianceCommunicationStatus(communication.FiberServiceComplianceCommunicationId, communicationStatus);
        }

        /// <summary>
        /// Check the notification fields.
        /// Except MonthlyFeePromotion
        /// </summary>
        /// <exception cref="Exception"></exception>
        private void CheckNotificationFields(ReadModel.FiberServiceComplianceCommunicationDetails notification)
        {
            var builder = new StringBuilder();

            if (notification.LineIdentificationCode == null)
            {
                builder.AppendLine("LineIdentificationCode is null");
            }

            if (notification.Login == null)
            {
                builder.AppendLine("Login is null");
            }

            if (notification.CustomerSurname == null)
            {
                builder.AppendLine("CustomerSurname is null");
            }

            if (notification.Email == null)
            {
                builder.AppendLine("Email is null");
            }

            if (notification.Service == null)
            {
                builder.AppendLine("Service is null");
            }

            if (notification.HasVoice == null)
            {
                builder.AppendLine("HasVoice is null");
            }

            if (notification.ContractRenewDate == null)
            {
                builder.AppendLine("ContractRenewDate is null");
            }

            if (notification.OrderId == null)
            {
                builder.AppendLine("OrderId is null");
            }

            if (notification.PeriodFeePriceList == null)
            {
                builder.AppendLine("PeriodFeePriceList is null");
            }

            if (notification.ActivationCost == null)
            {
                builder.AppendLine("ActivationCost is null");
            }

            if (notification.VatRate == null)
            {
                builder.AppendLine("VatRate is null");
            }

            if (notification.PaymentPeriod == null)
            {
                builder.AppendLine("PaymentPeriod is null");
            }

            if (builder.Length > 0)
            {
                throw new Exception($"Errore validazione campi:\n{builder}");
            }
        }

        private void SendMail(ReadModel.FiberServiceComplianceCommunicationDetails data, ReadModel.Enums.FiberServiceComplianceCommunicationTypes fiberServiceComplianceCommunicationTypes)
        {
            NTF.NotificationTypes notificationType = null;
            var notificationParameters = new List<NTF.Parameter>
                {
                    new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                    new NTF.Parameter("COGNOME", data.CustomerSurname),
                    new NTF.Parameter("LOGIN", data.Login),
                    new NTF.Parameter("NOME", data.CustomerName)
                };

            switch (fiberServiceComplianceCommunicationTypes)
            {
                case ReadModel.Enums.FiberServiceComplianceCommunicationTypes.EconomicAgreementCommunication:
                    var normalizedVatRate = (data.VatRate ?? 1.0M) / 100.0M + 1;
                    notificationType = NTF.NotificationTypes.RiepilogoCondizioniEconomiche;
                    notificationParameters.AddRange(new List<NTF.Parameter>
                    {
                        new NTF.Parameter("CANONE_LISTINO", FormatCurrency(data.PeriodFeePriceList.Value * normalizedVatRate)),
                        new NTF.Parameter("CANONE_PROMO", data.PeriodFeePromotion.HasValue ? FormatCurrency(data.PeriodFeePromotion.Value * normalizedVatRate) : "NESSUNA PROMOZIONE IN CORSO"),
                        new NTF.Parameter("CODICE_IDENTIFICATIVO_LINEA", data.LineIdentificationCode),
                        new NTF.Parameter("COSTO_ATTIVAZIONE", FormatCurrency(data.ActivationCost.Value * normalizedVatRate)),
                        new NTF.Parameter("COSTO_RECESSO", data.FiberServiceComplianceCommunicationServiceTypeId == ReadModel.Enums.FiberServiceComplianceCommunicationServiceTypes.ADSL ? "0€" : "20€"),
                        new NTF.Parameter("DATA_RINNOVO", FormatDate(data.ContractRenewDate)),
                        new NTF.Parameter("FONIA", data.HasVoice ?? false ? "SI" : "NO"),
                        new NTF.Parameter("IDORDINE", data.OrderId),
                        new NTF.Parameter("SERVIZIO", data.Service),
                        new NTF.Parameter("TARIFFAZIONE", FormatRecurrency(data.PaymentPeriod.Value))
                    });
                    break;

                case ReadModel.Enums.FiberServiceComplianceCommunicationTypes.AnnualContractCommunication:
                    notificationType = NTF.NotificationTypes.Delibera_Annuale;
                    break;
            }

            FiberCustomerNotification notificationData = new FiberCustomerNotification
            {
                Type = notificationType,
                Parameters = notificationParameters,
                SendOnce = true,
                ContextCode = $"EventId_{Guid.NewGuid()}"
            };

            var recipients = new List<NTF.Recipient>
            {
                new NTF.Recipient(data.Email, NTF.AddressTypes.Mail)
            };

            NotificationHelper.SendCustomerNotification(notificationData, recipients, data.ServiceId, data.OrderId, null);
        }

        #endregion

        private static string FormatDate(DateTime? dateTime) => dateTime != null ? dateTime.Value.ToString("dd/MM/yyyy") : string.Empty;

        private static string FormatCurrency(decimal value) => Math.Round(value, 2).ToString("C", CultureInfo.GetCultureInfo("it-IT"));

        private static string FormatRecurrency(int value) => value == 1 ? "1 mese" : $"{value} mesi";

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
