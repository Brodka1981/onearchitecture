using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessFiberEInvoicingOrderQueue : OperationBase<DTO.ProcessFiberEInvoicingOrderQueueParameter, ReadModel.ProcessFiberEInvoicingOrderQueueResult, NullWorkflowOperationValidator<DTO.ProcessFiberEInvoicingOrderQueueParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessFiberEInvoicingOrderQueue(DTO.ProcessFiberEInvoicingOrderQueueParameter parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private INVOICE_ReadModelInterface invoiceReadModelInterface;
        private INVOICE_ModelInterface invoiceModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;

        private int eInvoicingCompanyId;
        private string eInvoicingCorrelationId;

        private int currentProcessingId;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            invoiceReadModelInterface = new INVOICE_ReadModelInterface(UserContext);
            invoiceModelInterface = new INVOICE_ModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            Result = new ReadModel.ProcessFiberEInvoicingOrderQueueResult
            {
                Details = new List<ReadModel.ProcessFiberEInvoicingOrderQueueProcessingResult>()
            };

            eInvoicingCompanyId = CompanyID ?? 1;
            eInvoicingCorrelationId = ParentWorkflow.Message?.SessionID;

            List<ReadModel.FiberServiceEInvoicingOrderQueueItemToProcess> queueItemsToProcess = null;
            List<ReadModel.FiberEInvoicingOrderQueueItem> technorailQueueItemsToImport = null;

            var processingResults = new List<ProcessingResult>();
            try
            {
                queueItemsToProcess = GetQueueItemsToProcess();
                technorailQueueItemsToImport = technoCommReadModelInterface.GetFiberEInvoicingOrderQueueItems();

                currentProcessingId = queueItemsToProcess.FirstOrDefault()?.ProcessingId ?? 0;

                foreach (ReadModel.FiberEInvoicingOrderQueueItem technorailQueueItem in technorailQueueItemsToImport)
                {
                    bool isAlreadyPending = queueItemsToProcess.Any(itemToProcess => itemToProcess.OrderId == technorailQueueItem.OrderId);

                    ProcessingResult processingResult = ProcessQueueItem(technorailQueueItem, isAlreadyPending);
                    processingResults.Add(processingResult);
                }

                foreach (ReadModel.FiberServiceEInvoicingOrderQueueItemToProcess queueItem in queueItemsToProcess)
                {
                    ProcessingResult processingResult = ProcessQueueItem(queueItem);
                    processingResults.Add(processingResult);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EINVOICING_BATCHFAILURE, ex);
            }
            finally
            {
                Result.Details = processingResults.OrderByDescending(result => result.IsFailed).ThenByDescending(result => result.IsPending).Select(result => result.ToWorkflowResult()).ToList();
                Result.ToProcess = (queueItemsToProcess?.Count ?? 0) + (technorailQueueItemsToImport?.Count ?? 0);
                Result.Completed = processingResults.Count(result => result.IsCompleted);
                Result.Pending = processingResults.Count(result => result.IsPending);
                Result.Failed = processingResults.Count(result => result.IsFailed);
            }

            if (processingResults.Any(result => result.IsFailed))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EINVOICING_BATCHINCOMPLETE);
            }
        }

        private List<ReadModel.FiberServiceEInvoicingOrderQueueItemToProcess> GetQueueItemsToProcess()
        {
            DateTime processingExpiresOnUtc = DateTime.UtcNow;

            TimeSpan lockPeriod;
            if (TimeSpan.TryParse(ConfigurationManager.AppSettings.Get("Fiber.EInvoicingOrderQueue.LockPeriod"), CultureInfo.InvariantCulture, out lockPeriod))
            {
                processingExpiresOnUtc = processingExpiresOnUtc.Add(lockPeriod);
            }

            return deliveryReadModelInterface.GetFiberServiceEInvoicingOrderQueueItemsToProcess(processingExpiresOnUtc);
        }

        private ProcessingResult ProcessQueueItem(ReadModel.FiberEInvoicingOrderQueueItem queueItem, bool isAlreadyPending)
        {
            ProcessingResult result = null;
            int? queueItemId = null;
            ReadModel.FiberOrderInfo orderInfo = null;
            try
            {
                if (!isAlreadyPending)
                {
                    orderInfo = technoServReadModelInterface.GetFiberOrderInfo(queueItem.OrderId);
                    if (orderInfo != null)
                    {
                        queueItemId = deliveryModelInterface.AddFiberServiceEInvoicingOrderQueueItem(orderInfo.OrderId, orderInfo.ServiceId, processingId: currentProcessingId);
                    }
                }

                technoCommModelInterface.DeleteFiberEInvoicingOrderQueueItem(queueItem.OrderId);
            }
            catch (Exception ex)
            {
                result = ProcessingResult.ImportError;
                result.AddDetails(MessageCodesConnectivity.ERR_CONNECTIVITY_EINVOICING_IMPORTFAILURE, ex);
            }

            if (result == null)
            {
                if (isAlreadyPending) result = ProcessingResult.AlreadyImported;
                else if (orderInfo == null) result = ProcessingResult.OrderNotExist;
            }

            if (result != null)
            {
                result.SetContext(queueItem.OrderId, queueItemId);
                return result;
            }

            return ProcessQueueItem(new ReadModel.FiberServiceEInvoicingOrderQueueItemToProcess
            {
                QueueItemId = queueItemId.Value,
                OrderId = orderInfo.OrderId,
                FiberServiceId = orderInfo.ServiceId,
                ProcessingId = currentProcessingId
            });
        }

        private ProcessingResult ProcessQueueItem(ReadModel.FiberServiceEInvoicingOrderQueueItemToProcess queueItemToProcess)
        {
            ProcessingResult result;
            try
            {
                result = ProcessOrderInvoicing(queueItemToProcess);
            }
            catch (WorkflowOperationException ex)
            {
                result = ProcessingResult.ProcessingError;
                result.AddDetails(ex);
            }
            catch (Exception ex)
            {
                result = ProcessingResult.ProcessingError;
                result.AddDetails(MessageCodesConnectivity.ERR_CONNECTIVITY_EINVOICING_PROCESSINGFAILURE, ex);
            }

            result.SetContext(queueItemToProcess.OrderId, queueItemToProcess.QueueItemId);

            if (result.IsCompleted)
            {
                try
                {
                    deliveryModelInterface.DeleteFiberServiceEInvoicingOrderQueueItem(queueItemToProcess.QueueItemId);
                }
                catch (Exception ex)
                {
                    result.AddDetails(MessageCodesConnectivity.ERR_CONNECTIVITY_EINVOICING_POSTPROCESSINGFAILURE, ex);
                }
            }

            if (result.IsFailed)
            {
                try
                {
                    deliveryModelInterface.UpdateFiberServiceEInvoicingOrderQueueItemProcessing(queueItemToProcess.QueueItemId, queueItemToProcess.ProcessingId, result.Details);
                }
                catch (Exception ex)
                {
                    result.AddDetails(MessageCodesConnectivity.ERR_CONNECTIVITY_EINVOICING_POSTPROCESSINGFAILURE, ex);
                }
            }

            return result;
        }

        private ProcessingResult ProcessOrderInvoicing(ReadModel.FiberServiceEInvoicingOrderQueueItemToProcess queueItemToProcess)
        {
            ReadModel.FiberOrderInfo orderInfo = technoServReadModelInterface.GetFiberOrderInfo(queueItemToProcess.OrderId);

            if (orderInfo == null) return ProcessingResult.OrderNotExist;
            if (orderInfo.IsCanceled) return ProcessingResult.OrderCanceled;
            if (IsOrderProcessingDelayed(orderInfo)) return ProcessingResult.PendingInitialProcessing;
            if (IsQueueItemRetryDelayed(queueItemToProcess)) return ProcessingResult.PendingRetry;

            bool isProcessingValid = deliveryModelInterface.UpdateFiberServiceEInvoicingOrderQueueItemProcessing(queueItemToProcess.QueueItemId, queueItemToProcess.ProcessingId);
            if (!isProcessingValid) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EINVOICING_PROCESSINGNOTVALID);

            DTO.SetInvoicingDataRequestInternal invoicingRequest;
            try
            {
                invoicingRequest = CreateInvoicingRequest(queueItemToProcess);
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EINVOICING_REQUESTNOTCREATED, ex);
            }

            try
            {
                invoiceModelInterface.SetInvoicingData(invoicingRequest);
            }
            catch (WorkflowOperationException ex) when (ex.MessageCode.Code == MessageCodesInvoice.ERR_SETINVOICEINGDATA.Code)
            {
                if (!IsOrderAlreadySent(queueItemToProcess.OrderId))
                {
                    throw;
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EINVOICING_SENDINGFAILURE, ex);
            }

            return ProcessingResult.Processed;
        }

        private DTO.SetInvoicingDataRequestInternal CreateInvoicingRequest(ReadModel.FiberServiceEInvoicingOrderQueueItemToProcess orderToProcess)
        {
            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(orderToProcess.FiberServiceId);

            bool isInitialOrder = service.FirstOrderId == orderToProcess.OrderId;
            int? eInvoicingServiceId = isInitialOrder ? null : (int?)orderToProcess.FiberServiceId;

            ReadModel.InvoiceData invoiceData = invoiceReadModelInterface.GetInvoicingData(login: service.Login, serviceId: eInvoicingServiceId, serviceType: ReadModel.enums.InvoiceServiceType.Fiber, companyId: eInvoicingCompanyId, correlationID: eInvoicingCorrelationId);
            if (invoiceData == null) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EINVOICING_NOINVOICEDATA);

            var request = new DTO.SetInvoicingDataRequestInternal
            {
                CorrelationID = eInvoicingCorrelationId,
                AppName = ParentWorkflow.Message.AppName,
                ClientIP = ClientIP,
                Operator = UserContext.UserName,

                InvoiceData = new DTO.InvoiceData
                {
                    IDCompany = eInvoicingCompanyId,
                    LoginType = 1,
                    Login = service.Login,

                    CustomerType = (DTO.Enums.InvoiceCustomerType)invoiceData.CustomerType,
                    InvoicePec = invoiceData.InvoicePEC,
                    SdiCode = invoiceData.SDICode,

                    Firstname = invoiceData.Firstname,
                    Surname = invoiceData.Surname,
                    BusinessName = invoiceData.BusinessName,

                    FiscalCode = invoiceData.FiscalCode,
                    VatCode = invoiceData.VATCode,

                    Address = invoiceData.Address,
                    City = invoiceData.City,
                    PostalCode = invoiceData.PostalCode,
                    Province = invoiceData.Province,
                    State = invoiceData.State,

                    Email = invoiceData.Email,
                    Phone = invoiceData.Phone,
                    Cell = invoiceData.Cell,
                    Fax = invoiceData.Fax
                },

                Orders = new List<int> { orderToProcess.OrderId },

                Services = new List<DTO.InvoiceDataService>
                {
                    new DTO.InvoiceDataService
                    {
                        IdService = service.ServiceID,
                        ServiceType = DTO.Enums.InvoiceServiceType.Fiber,
                        ServiceDescription = service.FiberServiceTypeCode
                    }
                }
            };

            if (orderToProcess.InvoiceCustomerType.HasValue)
            {
                request.InvoiceData.CustomerType = (DTO.Enums.InvoiceCustomerType)orderToProcess.InvoiceCustomerType.Value;
                request.InvoiceData.InvoicePec = orderToProcess.InvoicePec;
                request.InvoiceData.SdiCode = orderToProcess.SdiCode;
            }

            return request;
        }

        private bool IsOrderAlreadySent(int orderId)
        {
            try
            {
                var invoiceData = invoiceReadModelInterface.GetConsolidateInvoicingData(orderId, eInvoicingCompanyId, eInvoicingCorrelationId);
                return invoiceData != null;
            }
            catch
            {
                return false;
            }
        }

        private static bool IsQueueItemRetryDelayed(ReadModel.FiberServiceEInvoicingOrderQueueItemToProcess queueItem)
        {
            if (!queueItem.UpdatedOnUtc.HasValue) return false;

            DateTime nextProcessingFromUtc = queueItem.UpdatedOnUtc.Value;

            TimeSpan retryDelay;
            if (TimeSpan.TryParse(ConfigurationManager.AppSettings.Get("Fiber.EInvoicingOrderQueue.RetryDelay"), CultureInfo.InvariantCulture, out retryDelay))
            {
                nextProcessingFromUtc = nextProcessingFromUtc.Add(retryDelay);
            }

            return DateTime.UtcNow < nextProcessingFromUtc;
        }

        private static bool IsOrderProcessingDelayed(ReadModel.FiberOrderInfo orderInfo)
        {
            DateTime initialProcessingFromDate = orderInfo.OrderDate;

            TimeSpan initialProcessingDelay;
            if (TimeSpan.TryParse(ConfigurationManager.AppSettings.Get("Fiber.EInvoicingOrderQueue.InitialDelay"), CultureInfo.InvariantCulture, out initialProcessingDelay))
            {
                initialProcessingFromDate = initialProcessingFromDate.Add(initialProcessingDelay);
            }

            return DateTime.Now < initialProcessingFromDate;
        }

        public override void Reverse()
        {
        }

        private class ProcessingResult
        {
            public static ProcessingResult Processed => Completed(nameof(Processed));
            public static ProcessingResult ProcessingError => Failed(nameof(ProcessingError));

            public static ProcessingResult OrderNotExist => Completed(nameof(OrderNotExist));
            public static ProcessingResult OrderCanceled => Completed(nameof(OrderCanceled));

            public static ProcessingResult PendingInitialProcessing => Pending(nameof(PendingInitialProcessing));
            public static ProcessingResult PendingRetry => Pending(nameof(PendingRetry));

            public static ProcessingResult AlreadyImported => Completed(nameof(AlreadyImported));
            public static ProcessingResult ImportError => Failed(nameof(ImportError));


            private readonly List<string> processingDetails = new List<string>();

            private ProcessingResult() { }

            public string Description { get; private set; }
            public string Details => string.Join(" ", processingDetails);

            public bool IsCompleted { get; private set; }
            public bool IsPending { get; private set; }
            public bool IsFailed { get; private set; }

            public int OrderId { get; private set; }
            public int? QueueItemId { get; private set; }

            public void AddDetails(MessageCode code, Exception ex) => processingDetails.Add($"{code.Code}: {code.Message} Exception: {ex}");
            public void AddDetails(WorkflowOperationException ex) => processingDetails.Add(ex.GetJson());

            public void SetContext(int orderId, int? queueItemId = null)
            {
                OrderId = orderId;
                QueueItemId = queueItemId;
            }

            public ReadModel.ProcessFiberEInvoicingOrderQueueProcessingResult ToWorkflowResult() => new ReadModel.ProcessFiberEInvoicingOrderQueueProcessingResult
            {
                QueueItemId = QueueItemId,
                OrderId = OrderId,
                Result = Description,
                Details = processingDetails
            };

            private static ProcessingResult Completed(string description) => new ProcessingResult
            {
                Description = description,
                IsCompleted = true
            };

            private static ProcessingResult Pending(string description) => new ProcessingResult
            {
                Description = description,
                IsPending = true
            };

            private static ProcessingResult Failed(string description) => new ProcessingResult
            {
                Description = description,
                IsFailed = true
            };
        }
    }
}
