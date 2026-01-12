using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.FastwebBulkProvisioning.CsvUtilities;
using Aruba.Workflow.Connectivity.FastwebBulkProvisioning.Helpers;
using Aruba.Workflow.Connectivity.FastwebBulkProvisioning.Models;
using CsvHelper;
using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.FastwebBulkProvisioning
{
    public class OPBulkProvisioningImportOrders : OperationBase<DTO.FWBulkProvisioningImportOrdersParameters, ReadModel.FWBulkProvisioningImportOrdersResult, NullWorkflowOperationValidator<DTO.FWBulkProvisioningImportOrdersParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private DateTime processingDateUtc;

        private ReadModel.FWBulkProvisioningImportOrdersDetail currentResultDetail;

        public OPBulkProvisioningImportOrders(DTO.FWBulkProvisioningImportOrdersParameters parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface.ReplaceDAL(deliveryModelInterface.GetDAL());
        }

        public override void Run()
        {
            processingDateUtc = DateTime.UtcNow;

            Result = new ReadModel.FWBulkProvisioningImportOrdersResult();
            Result.Details = new List<ReadModel.FWBulkProvisioningImportOrdersDetail>();

            try
            {
                var filesToProcess = deliveryReadModelInterface.GetFiberServiceFastwebBulkResponseFilesToProcess();

                foreach (var file in filesToProcess)
                {
                    currentResultDetail = new ReadModel.FWBulkProvisioningImportOrdersDetail();
                    Result.Details.Add(currentResultDetail);
                    Result.Picked++;

                    deliveryModelInterface.BeginTransaction();

                    try
                    {
                        currentResultDetail.FileId = file.FileId;
                        currentResultDetail.FileName = file.FileName;
                        currentResultDetail.FileNamePrefix = file.FileNamePrefix;
                        currentResultDetail.FileType = file.FileType;

                        ProcessFile(file);
                        deliveryModelInterface.CommitTransaction();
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
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_BULKPROVISIONING_FASTWEB_IMPORTORDER, ex);
            }
        }

        private void ProcessFile(ReadModel.FiberServiceFastwebBulkRequestFilesToProcess file)
        {
            var processingError = new List<string>();

            IEnumerable<OrderCsvRowBase> csvRows;
            switch (file.FileType)
            {
                case ReadModel.Enums.FiberServiceFastwebBulkFileTypes.OrderError:
                    csvRows = ReadCsv<OrderErrorCsvRow, OrderErrorMap>(file.FileName).OfType<OrderCsvRowBase>();
                    break;

                case ReadModel.Enums.FiberServiceFastwebBulkFileTypes.OrderSendError:
                    csvRows = ReadCsv<OrderSendErrorCsvRow, OrderSendErrorMap>(file.FileName).OfType<OrderCsvRowBase>();
                    break;

                case ReadModel.Enums.FiberServiceFastwebBulkFileTypes.OrderSendSuccess:
                    csvRows = ReadCsv<OrderSendSuccessCsvRow, OrderSendSuccessMap>(file.FileName).OfType<OrderCsvRowBase>();
                    break;

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_BULKPROVISIONING_FASTWEB_FILETYPE_NOTFOREGONE);
            }

            var isWholeFileProcessed = true;
            var orders = csvRows.GroupBy(r => r.OloRequestId);
            foreach (var order in orders)
            {
                var responsePayload = string.Join(Environment.NewLine, order.Select(record => JsonSerializer.ObjectToString(record)));

                //var tokens = order.Select(record => JToken.FromObject(record));
                //var allTokens = new JArray();
                //foreach (var token in tokens)
                //{
                //    allTokens.Add(token);
                //}
                //var responsePayload = allTokens.ToString();

                isWholeFileProcessed &= ProcessCurrentOloRequest(file, order.Key, responsePayload);
            }

            if (isWholeFileProcessed)
            {
                deliveryModelInterface.SetFiberServiceFastwebBulkResponseFileProcessed(file.FileId);
                Result.Processed++;
                currentResultDetail.IsProcessed = true;
            }
        }

        private bool ProcessCurrentOloRequest(ReadModel.FiberServiceFastwebBulkRequestFilesToProcess file, string oloRequestId, string responsePayload)
        {
            var bulkProvisioning = deliveryReadModelInterface.GetFiberServiceFastwebBulkProvisioning(oloRequestId: oloRequestId)
                .FirstOrDefault();

            if (bulkProvisioning == null)
            {
                return true;
            }

            var workOrder = deliveryReadModelInterface.GetFiberServiceWorkOrder(bulkProvisioning.WorkOrderId);
            try
            {
                if (workOrder.Status != ReadModel.Enums.FiberServiceWorkOrderStatus.FastwebBulkProvisioningOrderUploaded)
                {
                    deliveryModelInterface.AddFiberServiceOperation(workOrder.WorkOrderId, DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningResponseImportFailed,
                        Shared.CreateOperation(ParentWorkflow, false, $"WorkOrder status mismatch: {workOrder.Status} ({(int)workOrder.Status})", processingDateUtc));

                    return true;
                }

                var fiberService = deliveryReadModelInterface.GetFiberService(bulkProvisioning.ServiceId);
                deliveryModelInterface.SetFiberServiceFastwebBulkProvisioningResponseFile(bulkProvisioning.ServiceId, bulkProvisioning.OLORequestId, file.FileId);

                switch (file.FileType)
                {
                    case ReadModel.Enums.FiberServiceFastwebBulkFileTypes.OrderSendSuccess:
                        ProcessResponse(bulkProvisioning.ServiceId, workOrder.WorkOrderId, workOrder.OrderCodeOLO,
                             DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningResponseImportCompleted,
                             DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningResponseImportCompleted,
                             DTO.Enums.FiberServiceWorkOrderStatus.FastwebBulkProvisioningResponseImported,
                             Shared.CreateOperation(ParentWorkflow, true, responsePayload, processingDateUtc));
                        break;

                    case ReadModel.Enums.FiberServiceFastwebBulkFileTypes.OrderError:
                    case ReadModel.Enums.FiberServiceFastwebBulkFileTypes.OrderSendError:
                        ProcessResponse(bulkProvisioning.ServiceId, workOrder.WorkOrderId, workOrder.OrderCodeOLO,
                            DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningResponseImportCompleted,
                            DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningResponseImportFailed,
                            DTO.Enums.FiberServiceWorkOrderStatus.FastwebBulkProvisioningFailed,
                            Shared.CreateOperation(ParentWorkflow, false, responsePayload, processingDateUtc));
                        break;
                }
            }
            catch
            {
                ProcessResponse(bulkProvisioning.ServiceId, workOrder.WorkOrderId, workOrder.OrderCodeOLO,
                    DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningResponseImportFailed,
                    DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningResponseImportFailed,
                    DTO.Enums.FiberServiceWorkOrderStatus.FastwebBulkProvisioningFailed,
                    Shared.CreateOperation(ParentWorkflow, false, responsePayload, processingDateUtc));

                return false;
            }

            return true;
        }

        private void ProcessResponse(int serviceId, int workOrderId, string oloRequestId, DTO.Enums.FiberServiceEventType eventType, DTO.Enums.FiberServiceEventType eventTypeNotification, DTO.Enums.FiberServiceWorkOrderStatus status, DTO.FiberServiceOperation operation)
        {
            SendOperatorNotification(eventTypeNotification, serviceId, oloRequestId);
            deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId, status, processingDateUtc);
            deliveryModelInterface.AddFiberServiceOperation(workOrderId, eventType, operation);
        }

        private List<TModel> ReadCsv<TModel, TMap>(string fileName)
            where TModel : class
            where TMap : ClassMap<TModel>
        {
            var recordCsv = new List<TModel>();
            var path = Path.Combine(Shared.OrdersImportPath, fileName);
            var csvConfiguration = new CsvConfiguration(Shared.CsvParserCulture)
            {
                PrepareHeaderForMatch = args => args.Header.ToLower(),
                MissingFieldFound = null
            };

            using (var fileStream = File.OpenRead(path))
            using (var streamReader = new StreamReader(fileStream))
            using (var csvReader = new CsvReader(streamReader, csvConfiguration))
            {
                csvReader.Context.RegisterClassMap<TMap>();

                while (csvReader.Read())
                {
                    recordCsv.Add(csvReader.GetRecord<TModel>());
                }
            }

            return recordCsv;
        }

        private void SendOperatorNotification(DTO.Enums.FiberServiceEventType eventType, int serviceId, string oloRequestId)
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberBulkProvisioningEventToOperator", new DTO.FiberServiceBulkProvisioningEventOperatorNotification
            {
                ServiceId = serviceId,
                OLORequestId = oloRequestId,
                EventType = eventType,
                EventDate = processingDateUtc,
            });
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}