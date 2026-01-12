using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPRequestFiberStaticIpv4Deactivation : OperationBase<DTO.FiberStaticIpv4DeactivationRequest, ReadModel.FiberStaticIpRequestResult, NullWorkflowOperationValidator<DTO.FiberStaticIpv4DeactivationRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPRequestFiberStaticIpv4Deactivation(DTO.FiberStaticIpv4DeactivationRequest parameter) : base(parameter) { }

        private static readonly string OperationReasonMessage = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.StaticIP.Deactivation.ReasonMessage") ?? "Requested by {0}";

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private ServiceProvisioningLock provisioningLock;

        private DateTime processingDateUtc;
        private int serviceId;
        private ReadModel.FiberService service;

        public override void Run()
        {
            Result = new ReadModel.FiberStaticIpRequestResult();

            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;
            serviceId = Parameter.ServiceId;

            try
            {
                provisioningLock.Set(serviceId);
                service = deliveryReadModelInterface.GetFiberService(serviceId);

                EnsureRequestAllowed();
                SaveRequest();
                NotifyCustomer();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_DEACTIVATION_REQUESTSAVEFAILURE.AddPar("IPv4"), ex);
            }
            finally
            {
                provisioningLock.Release();
            }
        }

        private void EnsureRequestAllowed()
        {
            if (service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Active)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_STATICIP_DEACTIVATION_FIBERNOTACTIVE.AddPar("IPv4"));
            }

            if (service.StaticIpv4ServiceStatus == ReadModel.Enums.ServiceStatuses.ToBeDeactivated || service.StaticIpv4ServiceStatus == ReadModel.Enums.ServiceStatuses.Deactivating)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_STATICIP_DEACTIVATION_ALREADYREQUESTED.AddPar("IPv4"));
            }
            else if (service.StaticIpv4ServiceStatus != ReadModel.Enums.ServiceStatuses.Active)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_STATICIP_DEACTIVATION_ALREADYINACTIVE.AddPar("IPv4"));
            }
        }

        private void SaveRequest()
        {
            int additionalServiceId = service.StaticIpv4AdditionalServiceId.Value;
            DateTime? deactivationDay = GetScheduledDeactivationDay();

            try
            {
                deliveryModelInterface.BeginTransaction();

                int workOrderId = deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
                {
                    Type = DTO.Enums.FiberServiceWorkOrderType.StaticIpv4Deactivation,
                    FiberServiceId = serviceId,
                    OrderCodeOLO = $"IPv4_{additionalServiceId}D",
                    StartDateUtc = processingDateUtc,
                    Status = DTO.Enums.FiberServiceWorkOrderStatus.StaticIpv4DeactivationNotStarted
                });

                deliveryModelInterface.SetFiberServiceAdditionalServiceDeactivation(additionalServiceId, DTO.Enums.ServiceStatus.ToBeDeactivated, null, deactivationDay, workOrderId);
                deliveryModelInterface.SetFiberServiceWorkOrderOFServiceId(workOrderId, service.OFServiceId);
                deliveryModelInterface.SetFiberServiceWorkOrderRadiusProcessed(workOrderId, false);

                deliveryModelInterface.AddFiberServiceOperation(workOrderId, DTO.Enums.FiberServiceEventType.StaticIpv4DeactivationRequested, new DTO.FiberServiceOperation
                {
                    RequestDateUtc = processingDateUtc,
                    RequestReasonMessage = string.Format(OperationReasonMessage, Parameter.IsCustomerRequest ? UserContext.UserName : Parameter.Operator),
                    ProcessingSessionId = ParentWorkflow.Message.SessionID,
                    ProcessingMessageId = ParentWorkflow.Message.MessageId,
                    ProcessingAttempt = 1,
                    ProcessingManualExecution = true,
                    ProcessingSuccess = true
                });

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }
        }

        private DateTime? GetScheduledDeactivationDay()
        {
            if (service.IsStaticIpv4Included || service.FiberServiceOrderCustomerTypeId != ReadModel.Enums.FiberServiceOrderCustomerType.Customer) return null;

            ReadModel.FiberServiceAdditionalService staticIpService = deliveryReadModelInterface.GetFiberServiceAdditionalServices(serviceId)
                .Single(srv => srv.AdditionalServiceId == service.StaticIpv4AdditionalServiceId.Value);

            DateTime nextBillingCycleDate = service.GetNextBillingCycleDate().Date;
            DateTime initialRenewDate = staticIpService.FirstBilledOnUtc.Value.ToLocalTime().Date;

            return nextBillingCycleDate < initialRenewDate ? initialRenewDate : nextBillingCycleDate;
        }

        private void NotifyCustomer()
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberStaticIpEventToCustomer", new DTO.FiberStaticIpEventCustomerNotification
            {
                ServiceId = serviceId,
                StaticIpAdditionalServiceId = service.StaticIpv4AdditionalServiceId.Value,
                EventType = DTO.Enums.FiberServiceEventType.StaticIpv4DeactivationRequested,
                IsOnDemandRequest = true
            });
        }

        public override void Reverse()
        {
            provisioningLock?.Release();
        }
    }
}