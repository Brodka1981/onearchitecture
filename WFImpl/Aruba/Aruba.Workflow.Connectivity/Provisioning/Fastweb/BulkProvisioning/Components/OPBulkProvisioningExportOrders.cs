using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.FastwebBulkProvisioning.Helpers;
using Aruba.Workflow.Connectivity.FastwebBulkProvisioning.Models;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.FastwebBulkProvisioning
{
    public class OPBulkProvisioningExportOrders : OperationBase<DTO.FWBulkProvisioningExportOrdersParameters, ReadModel.FWBulkProvisioningExportOrdersResult, NullWorkflowOperationValidator<DTO.FWBulkProvisioningExportOrdersParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly ServiceOperationHelper serviceOperationHelper;

        private DateTime processingDateUtc;
        private List<Action> transactionalNotifications;

        private string fileNamePrefix;
        private string fileName;
        private string filePath;

        private Dictionary<int, string> exportFailedServiceId;

        public OPBulkProvisioningExportOrders(DTO.FWBulkProvisioningExportOrdersParameters parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            serviceOperationHelper = new ServiceOperationHelper(deliveryModelInterface);
        }

        public override void Run()
        {
            processingDateUtc = DateTime.UtcNow;

            Result = new ReadModel.FWBulkProvisioningExportOrdersResult();
            Result.Details = new List<ReadModel.FWBulkProvisioningExportOrdersDetail>();

            exportFailedServiceId = new Dictionary<int, string>();

            fileNamePrefix = $"ARU{Shared.GetUnixTimestamp(DateTime.UtcNow)}";
            fileName = $"{fileNamePrefix}.xlsx";
            filePath = Path.Combine(Shared.OrdersExportPath, fileName);

            deliveryModelInterface.BeginTransaction();
            transactionalNotifications = new List<Action>();

            var ordersToExport = new List<ReadModel.FiberServiceFastwebBulkOrders>();
            try
            {
                ordersToExport = deliveryReadModelInterface.GetFiberServiceFastwebBulkOrdersToExport();
                Result.OrdersToExport = ordersToExport.Count;

                if (!ordersToExport.Any())
                {
                    return;
                }

                Result.ActivationOrderFilePrefix = fileNamePrefix;
                Result.ActivationOrderFileName = fileName;

                var excelRows = GenerateExcelRows(ordersToExport);

                SetOrdersExported(ordersToExport, excelRows, true);
                ExportFile(excelRows);

                deliveryModelInterface.CommitTransaction();
                CommitNotifications();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                deliveryModelInterface.BeginTransaction();
                transactionalNotifications = new List<Action>();

                SetOrdersExported(ordersToExport, null, false, ex.ToString());

                deliveryModelInterface.CommitTransaction();
                CommitNotifications();

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONFAILURE, ex);
            }
        }

        private List<ActivationOrder> GenerateExcelRows(List<ReadModel.FiberServiceFastwebBulkOrders> orders)
        {
            var rows = new List<ActivationOrder>();

            foreach (var order in orders)
            {
                int serviceId = order.ServiceId;

                try
                {
                    ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(serviceId);
                    ReadModel.FiberServiceTechnicalInfo serviceTechnicalInfo = deliveryReadModelInterface.GetFiberServiceTechnicalInfo(serviceId);
                    ProvisioningOrderParameters orderParameters = ProvisioningOrderParameters.Get(service.FiberServiceOrderCustomerTypeId);

                    var row = new ActivationOrder
                    {
                        OLORequestId = order.OLORequestId,
                        ServiceName = "Ethernet2Connect - access line",
                        IdEgonNumber = service.ActivationEgonAddressNumberId.ToString(),
                        CustomerCode = "LA00173117",
                        Interface = serviceTechnicalInfo.ProviderDeviceCode ?? serviceTechnicalInfo.ProviderInterfaceCode,
                        Duration = "3 Mesi",
                        KitId = service.Kit,
                        Cos1 = "Y",
                        ActivationType = "New line",
                        Vlan = service.Cvlan.ToString(),
                        Vlan2 = service.Svlan.ToString(),
                        EndCustomerContactName = service.ContactFirstName,
                        EndCustomerContactLastName = service.ContactLastName,
                        EndCustomerContactMobilePhoneNo = service.ContactPhoneNumber.Number,
                        EndCustomerContactEmail = orderParameters.EndCustomerContactEmail,
                        EndCustomerContactTitle = "C.A.",
                        EndCustomerTechPersonName = service.ContactFirstName,
                        EndCustomerTechPersonLastName = service.ContactLastName,
                        EndCustomerTechPersonEmail = orderParameters.EndCustomerTechPersonEmail,
                        EndCustomerTechPersonMobilePhoneNo = service.ContactPhoneNumber.Number,
                        EndCustomerTechPersonTitle = "C.A.",
                        EndCustomerAddressName = $"{service.ContactFirstName} {service.ContactLastName}",
                        BillingCenterCode = "LA01705731",
                        ModemInstallation = string.Empty,
                        ConnectionType = serviceTechnicalInfo.ProviderConnectionTypeCode,
                        BandWidth = serviceTechnicalInfo.ProviderBandwidthCode
                    };

                    rows.Add(row);
                }
                catch (Exception ex)
                {
                    Result.Details.Add(new ReadModel.FWBulkProvisioningExportOrdersDetail
                    {
                        ServiceId = serviceId,
                        Stage = nameof(GenerateExcelRows),
                        ExceptionContent = ex.ToString()
                    });

                    exportFailedServiceId.Add(serviceId, ex.ToString());
                }
            }

            return rows;
        }

        private void SetOrdersExported(List<ReadModel.FiberServiceFastwebBulkOrders> ordersToExport, List<ActivationOrder> excelRows, bool result, string exceptionError = null)
        {
            int fileId = -1;
            if (result)
            {
                fileId = deliveryModelInterface.CreateFiberServiceFastwebBulkRequestFile(fileName, fileNamePrefix);
            }

            Result.RequestFileId = fileId;

            foreach (var order in ordersToExport)
            {
                var workOrder = deliveryReadModelInterface.GetFiberServiceWorkOrder(order.WorkOrderId);

                if (!exportFailedServiceId.ContainsKey(order.ServiceId) && result)
                {
                    deliveryModelInterface.SetFiberServiceFastwebBulkProvisioningRequestFile(order.ServiceId, order.OLORequestId, fileId);

                    deliveryModelInterface.UpdateFiberServiceWorkOrder(order.WorkOrderId,
                        DTO.Enums.FiberServiceWorkOrderStatus.FastwebBulkProvisioningOrderExported,
                        DateTime.UtcNow);

                    Shared.CreateOperation(serviceOperationHelper, ParentWorkflow, workOrder.WorkOrderId,
                        DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningOrderExportCompleted, true,
                        JsonSerializer.ObjectToString(excelRows.FirstOrDefault(r => r.OLORequestId == order.OLORequestId)), processingDateUtc);

                    Result.OrdersExported++;
                }
                else
                {
                    deliveryModelInterface.UpdateFiberServiceWorkOrder(order.WorkOrderId,
                        DTO.Enums.FiberServiceWorkOrderStatus.FastwebBulkProvisioningFailed,
                        DateTime.UtcNow);

                    var message = exportFailedServiceId.ContainsKey(order.ServiceId)
                        ? exportFailedServiceId[order.ServiceId]
                        : $"Errore durante l'esportazione.{Environment.NewLine}{exceptionError}";

                    Shared.CreateOperation(serviceOperationHelper, ParentWorkflow, workOrder.WorkOrderId,
                        DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningOrderExportFailed, false,
                        message, processingDateUtc);

                    transactionalNotifications.Add(() => SendOperatorNotification(DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningOrderExportFailed,
                        order.ServiceId, order.OLORequestId,
                        fileName, message));

                    Result.OrdersExportFailed++;
                }
            }
        }

        private void CommitNotifications()
        {
            if (transactionalNotifications == null)
            {
                return;
            }

            foreach (var action in transactionalNotifications)
            {
                action();
            }
        }

        private void ExportFile(List<ActivationOrder> rows)
        {
            using (var excelHelper = new FastwebExcelHelper())
            {
                excelHelper.WriteOrders(rows);
                excelHelper.Save(filePath);
            }
        }

        private void SendOperatorNotification(DTO.Enums.FiberServiceEventType eventType, int serviceId, string oloRequestId, string fileName = null, string message = null)
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberBulkProvisioningEventToOperator", new DTO.FiberServiceBulkProvisioningEventOperatorNotification
            {
                ServiceId = serviceId,
                OLORequestId = oloRequestId,
                EventType = eventType,
                EventDate = processingDateUtc,
                FileName = fileName,
                Error = message,
            });
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public class ProvisioningOrderParameters
        {
            public string EndCustomerTechPersonEmail { get; set; }
            public string EndCustomerContactEmail { get; set; }

            public static ProvisioningOrderParameters Get(ReadModel.Enums.FiberServiceOrderCustomerType orderCustomerType)
            {
                switch (orderCustomerType)
                {
                    case ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra:
                        return GetByTenantKey("PianetaFibra");

                    default:
                        return GetByTenantKey(null);
                }
            }

            private static ProvisioningOrderParameters GetByTenantKey(string tenantKey)
            {
                return new ProvisioningOrderParameters
                {
                    EndCustomerTechPersonEmail = GetConfigEntry(tenantKey, "FastwebBulk.ActivationOrder.EndCustomerTechPersonEmail"),
                    EndCustomerContactEmail = GetConfigEntry(tenantKey, "FastwebBulk.ActivationOrder.EndCustomerContactEmail")
                };
            }

            private static string GetConfigEntry(string tenantKey, string entryKey)
            {
                if (!string.IsNullOrWhiteSpace(tenantKey))
                {
                    entryKey = $"{entryKey}.{tenantKey}";
                }

                return ConfigurationManager.AppSettings.Get(entryKey);
            }
        }
    }
}