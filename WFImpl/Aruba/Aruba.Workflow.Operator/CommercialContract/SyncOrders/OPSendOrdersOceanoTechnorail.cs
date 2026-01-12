using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Workflow.Operator.CommercialContract;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Transactions;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Oceano = Aruba.ServiceReferences.OceanoTechnorailDocumentiOfferteCommercialiService;

namespace Aruba.Workflow.Operator
{
    public class OPSendOrdersOceanoTechnorail : OperationBase<DTO.WFSendOrdersOceanoTechnorail_Request, ReadModel.WFSendOrdersOceanoTechnorail_Response, NullWorkflowOperationValidator<DTO.WFSendOrdersOceanoTechnorail_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPSendOrdersOceanoTechnorail(DTO.WFSendOrdersOceanoTechnorail_Request parameter) : base(parameter)
        {
        }

        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private CUST_ReadModelInterface custReadModelInterface;
        private INVOICE_ReadModelInterface invoiceReadModelInterface;
        private ServiceManager serviceManager;
        private int customerDoesNotExistResultCode;

        private const int ArubaCompanyId = 1;

        public override void Run()
        {
            int maxOrdersToProcess = Parameter.MaxOrdersToProcess;
            DateTime minEvasionDateToProcess = Parameter.MinDateToProcess;
            DateTime? maxEvasionDateToProcess = Parameter.ProcessingLatencyDays > 0 ? (DateTime?)DateTime.Today.AddDays(-Parameter.ProcessingLatencyDays) : null;
            Result = new ReadModel.WFSendOrdersOceanoTechnorail_Response();

            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            invoiceReadModelInterface = new INVOICE_ReadModelInterface(UserContext);
            serviceManager = new ServiceManager();

            MessageCode processingResult;
            try
            {
                List<ReadModel.CommercialContractOceanoUnaccountedData> ordersToProcess = GetOrdersToProcess(maxOrdersToProcess, minEvasionDateToProcess, maxEvasionDateToProcess);
                processingResult = ProcessOrders(ordersToProcess, maxOrdersToProcess);
            }
            catch (Exception ex)
            {
                processingResult = ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_SENDORDERSOCEANOTECHNORAIL_EXCEPTION, ex);
            }

            if (processingResult != null)
            {
                try
                {
                    SendFailureNotification(processingResult);
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_SENDORDERSOCEANOTECHNORAIL_EXCEPTION, ex))
                    {
                        SystemException = ex
                    };
                }

                throw new WorkflowOperationException(processingResult);
            }
        }

        private MessageCode ProcessOrders(List<ReadModel.CommercialContractOceanoUnaccountedData> unaccountedData, int maxOrdersToProcess)
        {
            customerDoesNotExistResultCode = Convert.ToInt32(ConfigurationManager.AppSettings.Get("CommercialContractOrderSending_OceanoTechnorailResponseResultCode_CustomerDoesNotExist")).ToInt(-200);

            foreach (ReadModel.CommercialContractOceanoUnaccountedData data in unaccountedData)
            {
                var orderProcessingResult = new ReadModel.WFSendOrdersOceanoTechnorail_Response_OrderProcessed
                {
                    ContractCode = data.ContractCode,
                    OrderId = data.OrderId,
                    ItemsId = data.Items.Select(item => item.ItemId).ToList(),
                    Success = true
                };

                try
                {
                    ReadModel.InvoiceData invoiceData = GetInvoiceData(data);
                    Oceano.DtoOrdineOC orderData = GetOrderData(data, invoiceData);

                    bool isSuccess = TrySendOrderData(orderData);
                    if (!isSuccess)
                    {
                        Oceano.Anagrafica customerData = GetCustomerData(data, invoiceData);
                        SendCustomerData(customerData);

                        ResendOrderData(orderData);
                    }

                    SetAccounted(data);
                }
                catch (Exception ex)
                {
                    orderProcessingResult.Success = false;
                    orderProcessingResult.Error = ex.Message;
                }

                Result.OrdersProcessed.Add(orderProcessingResult);
            }

            if (Result.OrdersProcessed.Count == maxOrdersToProcess && Result.OrdersProcessed.All(order => !order.Success))
            {
                return MessageCodesCommercialContracts.ERR_COMMCONTRACTS_SENDORDERSOCEANOTECHNORAIL_BLOCKING;
            }

            if (Result.OrdersProcessed.Any(order => !order.Success))
            {
                return MessageCodesCommercialContracts.ERR_COMMCONTRACTS_SENDORDERSOCEANOTECHNORAIL_INCOMPLETE;
            }

            return null;
        }

        private List<ReadModel.CommercialContractOceanoUnaccountedData> GetOrdersToProcess(int maxOrdersToProcess, DateTime minEvasionDateToProcess, DateTime? maxEvasionDateToProcess)
        {
            var ordersToProcess = new List<ReadModel.CommercialContractOceanoUnaccountedData>();

            List<ReadModel.CommercialContractOceanoUnaccountedData> unaccountedData = technoCommReadModelInterface.GetCommercialContractOceanoUnaccountedData(maxOrdersToProcess, minEvasionDateToProcess, maxEvasionDateToProcess);
            foreach (ReadModel.CommercialContractOceanoUnaccountedData data in unaccountedData)
            {
                IEnumerable<IGrouping<DateTime, ReadModel.CommercialContractOceanoUnaccountedItem>> itemBillingGroups = data.Items.GroupBy(item => GetBillingDate(item));

                if (itemBillingGroups.Count() > 1)
                {
                    foreach (IGrouping<DateTime, ReadModel.CommercialContractOceanoUnaccountedItem> items in itemBillingGroups)
                    {
                        ordersToProcess.Add(new ReadModel.CommercialContractOceanoUnaccountedData
                        {
                            AccountingCode = data.AccountingCode,
                            BillingNote = data.BillingNote,
                            ContractCode = data.ContractCode,
                            CurrencyCode = data.CurrencyCode,
                            CustomerId = data.CustomerId,
                            IsBillingBody = data.IsBillingBody,
                            Login = data.Login,
                            OrderDate = data.OrderDate,
                            OrderId = data.OrderId,
                            PaymentDate = data.PaymentDate,
                            PaymentId = data.PaymentId,
                            PaymentTypeId = data.PaymentTypeId,
                            ServiceDescription = data.ServiceDescription,
                            ServiceId = data.ServiceId,
                            ServiceTypeId = data.ServiceTypeId,
                            VatCode = data.VatCode,
                            Items = items.ToList()
                        });
                    }
                }
                else
                {
                    ordersToProcess.Add(data);
                }
            }

            return ordersToProcess.Take(maxOrdersToProcess).ToList();
        }

        private Oceano.Anagrafica GetCustomerData(ReadModel.CommercialContractOceanoUnaccountedData data, ReadModel.InvoiceData invoiceData)
        {
            string commLanguage = null;
            try
            {
                commLanguage = custReadModelInterface.GetCustomerLanguage(data.CustomerId.ToString());
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(string.Format("Error while getting customer data: {0}", ExceptionHelper.GetMessage(ex)));
            }

            return new Oceano.Anagrafica
            {
                Cap = NormalizeEmptyValue(invoiceData.PostalCode),
                CfPivaDaPassare = null,
                CodiceDestinatario = NormalizeEmptyValue(invoiceData.SDICode),
                CodiceFiscale = NormalizeEmptyValue(invoiceData.FiscalCode),
                CodiceLingua = !string.IsNullOrWhiteSpace(commLanguage) ? commLanguage : "it",
                Cognome = NormalizeEmptyValue(invoiceData.Surname),
                Nome = NormalizeEmptyValue(invoiceData.Firstname),
                RagioneSociale = NormalizeEmptyValue(invoiceData.BusinessName),
                Comune = NormalizeEmptyValue(invoiceData.City),
                Email = NormalizeEmptyValue(invoiceData.Email),
                Fax = NormalizeEmptyValue(invoiceData.Fax),
                FlagAzPr = IsCompanyCustomer(invoiceData.CustomerType) ? 1 : 0,
                IdAnagraficaIntranet = data.CustomerId,
                Indirizzo = NormalizeEmptyValue(invoiceData.Address),
                PartitaIva = NormalizeEmptyValue(invoiceData.VATCode),
                Pr = NormalizeEmptyValue(invoiceData.Province),
                Stato = NormalizeEmptyValue(invoiceData.State),
                Tel = NormalizeEmptyValue(invoiceData.Phone)
            };
        }

        private ReadModel.InvoiceData GetInvoiceData(ReadModel.CommercialContractOceanoUnaccountedData data)
        {
            ReadModel.InvoiceData invoiceData = null;

            try
            {
                invoiceData = invoiceReadModelInterface.GetConsolidateInvoicingData(data.OrderId, ArubaCompanyId, null, data.CustomerId);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(string.Format("Error while getting invoice data: {0}", ExceptionHelper.GetMessage(ex)));
            }

            if (invoiceData == null)
            {
                throw new InvalidOperationException("Error while getting invoice data: GetConsolidateInvoicingData returned empty result");
            }

            return invoiceData;
        }

        private bool TrySendOrderData(Oceano.DtoOrdineOC data)
        {
            DataSendResult result = SendOrderData(data);
            bool isMissingCustomer = result.ErrorCode == customerDoesNotExistResultCode;

            if (!result.Success && !isMissingCustomer)
            {
                throw new InvalidOperationException(string.Format("Error while processing order data in Oceano: ({0}) {1}", result.ErrorCode, result.ErrorDescription));
            }

            return !isMissingCustomer;
        }

        private void ResendOrderData(Oceano.DtoOrdineOC data)
        {
            DataSendResult result = SendOrderData(data);
            if (!result.Success)
            {
                throw new InvalidOperationException(string.Format("Error while processing resent order data in Oceano: ({0}) {1}", result.ErrorCode, result.ErrorDescription));
            }
        }

        private DataSendResult SendOrderData(Oceano.DtoOrdineOC data)
        {
            Oceano.DocumentiOfferteCommercialiClient service = serviceManager.GetOceanoTechnorailDocumentiOfferteCommercialiService();

            Oceano.ValoreRitorno serviceResult;
            try
            {
                serviceResult = service.InserimentoOrdine(data);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(string.Format("Error while sending order data to Oceano: {0}", ExceptionHelper.GetMessage(ex)));
            }

            return new DataSendResult
            {
                Success = serviceResult.NumeroErrore == 0,
                ErrorCode = serviceResult.NumeroErrore,
                ErrorDescription = serviceResult.DescrizioneErrore
            };
        }

        private void SendCustomerData(Oceano.Anagrafica data)
        {
            Oceano.DocumentiOfferteCommercialiClient service = serviceManager.GetOceanoTechnorailDocumentiOfferteCommercialiService();

            Oceano.ValoreRitorno serviceResult;
            try
            {
                serviceResult = service.InserimentoAnagrafica(data);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(string.Format("Error while sending customer data to Oceano: {0}", ExceptionHelper.GetMessage(ex)));
            }

            if (serviceResult.NumeroErrore != 0)
            {
                throw new InvalidOperationException(string.Format("Error while processing customer data in Oceano: ({0}) {1}", serviceResult.NumeroErrore, serviceResult.DescrizioneErrore));
            }
        }

        private void SetAccounted(ReadModel.CommercialContractOceanoUnaccountedData data)
        {
            try
            {
                using (var transaction = new TransactionScope())
                {
                    foreach (ReadModel.CommercialContractOceanoUnaccountedItem item in data.Items)
                    {
                        technoCommModelInterface.SetCommercialContractItemInvoicingClosed(item.ItemId);
                    }

                    transaction.Complete();
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(string.Format("Error while setting items as accounted: {0}", ExceptionHelper.GetMessage(ex)));
            }
        }

        private Oceano.DtoOrdineOC GetOrderData(ReadModel.CommercialContractOceanoUnaccountedData data, ReadModel.InvoiceData invoiceData)
        {
            string serviceDescription = data.ServiceDescription.Trim();
            if (serviceDescription.Length > 50)
            {
                serviceDescription = serviceDescription.Substring(0, 50);
            }

            return new Oceano.DtoOrdineOC
            {
                CodiceContratto = data.ContractCode,
                CodiceCommessa = NormalizeEmptyValue(data.AccountingCode),
                CodiceDestinatario = NormalizeEmptyValue(invoiceData.SDICode),
                CodiceFiscale = invoiceData.FiscalCode,
                CodiceIVA = data.VatCode,
                CodiceValuta = data.CurrencyCode,
                DataOrdine = data.OrderDate,
                DataPagamento = data.PaymentDate,
                DataFatturazione = GetBillingDate(data.Items.First()),
                DescrizioneServizio = serviceDescription,
                FattureACorpo = data.IsBillingBody,
                IdAnagraficaIntranet = data.CustomerId,
                IdOrdine = data.OrderId,
                IdPagamento = data.PaymentId,
                IdServizio = data.ServiceId,
                IdTipoPagamentoIntranet = data.PaymentTypeId,
                IdTipoServizio = data.ServiceTypeId,
                Nazione = invoiceData.State,
                Note = data.BillingNote,
                PartitaIVA = invoiceData.VATCode,
                Items = data.Items.Select(item => new Oceano.DtoItemsOC
                {
                    CostoTotale = item.Cost,
                    CostoUnaTantum = item.IsOneTimeCost,
                    DataFineCompetenza = item.EndDate,
                    DataInizioCompetenza = item.StartDate,
                    DescrizioneArticolo = !item.IsDiscountArticle || !item.IsOneTimeCost ? item.ArticleDescription : "Sconto unatantum",
                    IdArticolo = item.ArticleId,
                    IdItems = item.ItemId,
                    Qta = item.Quantity
                }).ToArray()
            };
        }

        private static string NormalizeEmptyValue(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value;
        }

        private static DateTime GetBillingDate(ReadModel.CommercialContractOceanoUnaccountedItem item)
        {
            DateTime billingDateBase = item.IsBillingPostponed ? item.EndDate : item.StartDate;
            return new DateTime(billingDateBase.Year, billingDateBase.Month, 1);
        }

        private static bool IsCompanyCustomer(ReadModel.Enums.InvoiceCustomerType customerType)
        {
            return customerType == ReadModel.Enums.InvoiceCustomerType.Freelance
                || customerType == ReadModel.Enums.InvoiceCustomerType.Company_Business
                || customerType == ReadModel.Enums.InvoiceCustomerType.IndividualBusiness
                || customerType == ReadModel.Enums.InvoiceCustomerType.PublicAdministration;
        }

        private void SendFailureNotification(MessageCode failureMessageCode)
        {
            var notificationEvent = new DTO.PostNotificationEvent
            {
                CompanyCode = "ARUBA",
                BrandCode = "Aruba",
                NotificationTypeID = (int)DTO.Enums.NotificationType.CommercialContractOceanoTechnorailOrdersSendingFailure,
                Username = UserContext.UserName,
                DeliveryData = GetFailureNotificationDeliveryData(),
                NotificationEventParameters = GetFailureNotificationParameters(failureMessageCode)
            };

            ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent", notificationEvent);
        }

        private IEnumerable<DTO.PostDeliveryData> GetFailureNotificationDeliveryData()
        {
            var deliveryData = new List<DTO.PostDeliveryData>();

            string recipientList = ConfigurationManager.AppSettings.Get("CommercialContractOrderSending_FailureNotification_RecipientList");

            if (!string.IsNullOrWhiteSpace(recipientList))
            {
                foreach (string recipient in recipientList.Split(';'))
                {
                    deliveryData.Add(new DTO.PostDeliveryData
                    {
                        ChannelID = (int)DTO.Enums.DeliveryChannel.Mail,
                        ID = Guid.NewGuid(),
                        Recipient = recipient
                    });
                }
            }

            return deliveryData;
        }

        private IEnumerable<DTO.PostNotificationEventParameter> GetFailureNotificationParameters(MessageCode failureMessageCode)
        {
            var failedOrders = Result.OrdersProcessed.Where(order => !order.Success).ToList();

            var errorDetailsBuilder = new StringBuilder();
            foreach (var order in failedOrders)
            {
                errorDetailsBuilder.AppendFormat("Order {0} ({1}): {2} <br/>", order.OrderId, order.ContractCode, order.Error);
            }

            return new[]
            {
                new DTO.PostNotificationEventParameter
                {
                    Name = "ERROR_CODE",
                    Value = failureMessageCode.Code
                },
                new DTO.PostNotificationEventParameter
                {
                    Name = "ERROR_MESSAGE",
                    Value = failureMessageCode.Message
                },
                new DTO.PostNotificationEventParameter
                {
                    Name = "ERROR_COUNT",
                    Value = failedOrders.Count.ToString()
                },
                new DTO.PostNotificationEventParameter
                {
                    Name = "TOTAL_COUNT",
                    Value = Result.OrdersProcessed.Count.ToString()
                },
                new DTO.PostNotificationEventParameter
                {
                    Name = "ERROR_DETAILS",
                    Value = errorDetailsBuilder.ToString()
                }
            };
        }

        public override void Reverse()
        {
        }

        class DataSendResult
        {
            public bool Success { get; set; }
            public int ErrorCode { get; set; }
            public string ErrorDescription { get; set; }
        }
    }
}