using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Configuration;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPRequestFiberStaticIpv6Deactivation : OperationBase<DTO.FiberStaticIpv6DeactivationRequest, ReadModel.FiberStaticIpRequestResult, NullWorkflowOperationValidator<DTO.FiberStaticIpv6DeactivationRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPRequestFiberStaticIpv6Deactivation(DTO.FiberStaticIpv6DeactivationRequest parameter) : base(parameter) { }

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
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_DEACTIVATION_REQUESTSAVEFAILURE.AddPar("IPv6"), ex);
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
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_STATICIP_DEACTIVATION_FIBERNOTACTIVE.AddPar("IPv6"));
            }

            if (service.StaticIpv6ServiceStatus == ReadModel.Enums.ServiceStatuses.ToBeDeactivated || service.StaticIpv6ServiceStatus == ReadModel.Enums.ServiceStatuses.Deactivating)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_STATICIP_DEACTIVATION_ALREADYREQUESTED.AddPar("IPv6"));
            }
            else if (service.StaticIpv6ServiceStatus != ReadModel.Enums.ServiceStatuses.Active)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_STATICIP_DEACTIVATION_ALREADYINACTIVE.AddPar("IPv6"));
            }
        }

        private void SaveRequest()
        {
            int additionalServiceId = service.StaticIpv6AdditionalServiceId.Value;

            try
            {
                deliveryModelInterface.BeginTransaction();

                int workOrderId = deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
                {
                    Type = DTO.Enums.FiberServiceWorkOrderType.StaticIpv6Deactivation,
                    FiberServiceId = serviceId,
                    OrderCodeOLO = $"IPv6_{additionalServiceId}D",
                    StartDateUtc = processingDateUtc,
                    Status = DTO.Enums.FiberServiceWorkOrderStatus.StaticIpv6DeactivationNotStarted
                });

                deliveryModelInterface.SetFiberServiceAdditionalServiceDeactivation(additionalServiceId, DTO.Enums.ServiceStatus.ToBeDeactivated, null, null, workOrderId);
                deliveryModelInterface.SetFiberServiceWorkOrderOFServiceId(workOrderId, service.OFServiceId);
                deliveryModelInterface.SetFiberServiceWorkOrderRadiusProcessed(workOrderId, false);

                deliveryModelInterface.AddFiberServiceOperation(workOrderId, DTO.Enums.FiberServiceEventType.StaticIpv6DeactivationRequested, new DTO.FiberServiceOperation
                {
                    RequestDateUtc = processingDateUtc,
                    RequestReasonMessage = string.Format(OperationReasonMessage, Parameter.Operator),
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

        public override void Reverse()
        {
            provisioningLock?.Release();
        }
    }
}