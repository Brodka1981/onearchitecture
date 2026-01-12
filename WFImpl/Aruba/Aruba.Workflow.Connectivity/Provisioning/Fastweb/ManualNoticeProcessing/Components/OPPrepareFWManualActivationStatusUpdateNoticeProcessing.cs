using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Activation.Helpers;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPPrepareFWManualActivationStatusUpdateNoticeProcessing : OperationBase<DTO.FWManualActivationStatusUpdateNotice, ReadModel.FWManualActivationStatusUpdateNoticeProcessingData, NullWorkflowOperationValidator<DTO.FWManualActivationStatusUpdateNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPPrepareFWManualActivationStatusUpdateNoticeProcessing(DTO.FWManualActivationStatusUpdateNotice parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private ActivationOperationHelper activationOperationHelper;

        private int serviceId;
        private FiberServiceEventType eventType;

        private ReadModel.FiberService service;
        private ReadModel.FiberServiceWorkOrder workOrder;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            activationOperationHelper = new ActivationOperationHelper(deliveryReadModelInterface);

            serviceId = Parameter.ServiceId;
            eventType = Parameter.EventType;

            try
            {
                SetProvisioningContext();

                DateTime? activationAppointmentDate = GetActivationAppointmentDate();
                Result = new ReadModel.FWManualActivationStatusUpdateNoticeProcessingData
                {
                    ActivationAppointmentDay = activationAppointmentDate?.Date,
                    ActivationAppointmentTime = activationAppointmentDate,
                    IsResume = eventType == FiberServiceEventType.ActivationResumed,
                    OrderId = service.FirstOrderId.Value,
                    ServiceId = GenerateServiceId(),
                    Status = GetNewStatus(),
                    StatusReasonCode = GetStatusReasonCode(),
                    StatusReasonMessage = GetStatusReasonMessage(),
                    WorkOrderCode = workOrder.OrderCodeOLO
                };
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONFAILURE, ex);
            }
        }

        private void SetProvisioningContext()
        {
            workOrder = activationOperationHelper.GetCurrentWorkOrder(serviceId, GetAllowedWorkOrderStatuses(), false);
            service = deliveryReadModelInterface.GetFiberService(serviceId);

            if (service.Provider != ReadModel.Enums.FiberServiceProvider.Fastweb)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVIDERNOTSUPPORTED.AddPar(ReadModel.Enums.FiberServiceProvider.Fastweb));
            }
        }

        private ReadModel.Enums.FiberServiceWorkOrderStatus[] GetAllowedWorkOrderStatuses()
        {
            switch (Parameter.EventType)
            {
                case FiberServiceEventType.ActivationAcceptFailed:
                    return new[] { ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcquired };

                case FiberServiceEventType.ActivationAccepted:
                    return new[] { ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcquired };

                case FiberServiceEventType.ActivationSuspended:
                    return new[] { ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAccepted };

                case FiberServiceEventType.ActivationResumed:
                    return new[] { ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcceptSuspended };

                case FiberServiceEventType.ActivationCancelled:
                    return new[] { 
                        ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationNotStarted,
                        ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationStarted,
                        ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcquired,
                        ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcceptFailed,
                        ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAccepted,
                        ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcceptSuspended
                    };

                case FiberServiceEventType.DacConfirmed:
                    return new[] { ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAccepted, ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcceptSuspended };

                case FiberServiceEventType.LineActivationFailed:
                    return new[] { ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAccepted, ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcceptSuspended };

                default:
                    return new ReadModel.Enums.FiberServiceWorkOrderStatus[0];
            }
        }

        private string GenerateServiceId()
        {
            if (eventType != FiberServiceEventType.ActivationAccepted) return null;

            ReadModel.FiberServiceKitPop kitDetails = deliveryReadModelInterface.GetFiberServiceKitPops(service.Pop).Single(kitData => kitData.Kit == service.Kit);

            return $"{kitDetails.ProvisioningPort}.{service.Svlan}.{service.Cvlan}";
        }

        private DateTime? GetActivationAppointmentDate()
        {
            if (eventType != FiberServiceEventType.DacConfirmed) return null;

            return Parameter.ActivationAppointmentDate;
        }

        private ReadModel.OFGenericStatusUpdateNoticeStatus GetNewStatus()
        {
            switch (eventType)
            {
                case FiberServiceEventType.ActivationAcceptFailed:
                    return ReadModel.OFGenericStatusUpdateNoticeStatus.AcceptationKO;

                case FiberServiceEventType.ActivationAccepted:
                    return ReadModel.OFGenericStatusUpdateNoticeStatus.Accepted;

                case FiberServiceEventType.ActivationSuspended:
                    return ReadModel.OFGenericStatusUpdateNoticeStatus.Suspended;

                case FiberServiceEventType.ActivationResumed:
                    return ReadModel.OFGenericStatusUpdateNoticeStatus.Accepted;

                case FiberServiceEventType.ActivationCancelled:
                    return ReadModel.OFGenericStatusUpdateNoticeStatus.Cancelled;

                default:
                    return ReadModel.OFGenericStatusUpdateNoticeStatus.Unknown;
            }
        }

        private string GetStatusReasonCode()
        {
            switch (eventType)
            {
                case FiberServiceEventType.ActivationAcceptFailed:
                    return "C14";

                case FiberServiceEventType.ActivationSuspended:
                    return "C11";

                case FiberServiceEventType.ActivationCancelled:
                    return "D12";

                default:
                    return null;
            }
        }

        private string GetStatusReasonMessage()
        {
            switch (eventType)
            {
                case FiberServiceEventType.ActivationAcceptFailed:
                    return "Accettato KO";

                case FiberServiceEventType.ActivationSuspended:
                    return "Blocco Generico";

                case FiberServiceEventType.ActivationCancelled:
                    return "Annullamento su richiesta OLO";

                default:
                    return null;
            }
        }

        public override void Reverse()
        {
        }
    }
}