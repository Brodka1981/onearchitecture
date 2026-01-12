using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Activation.Helpers;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPPrepareFWManualActivationSuccessNoticeProcessing : OperationBase<DTO.FWManualActivationSuccessNotice, ReadModel.FWManualActivationSuccessNoticeProcessingData, NullWorkflowOperationValidator<DTO.FWManualActivationSuccessNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPPrepareFWManualActivationSuccessNoticeProcessing(DTO.FWManualActivationSuccessNotice parameter) : base(parameter) { }

        private static readonly ReadModel.Enums.FiberServiceWorkOrderStatus[] AllowedWorkOrderStatuses = {
            ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAccepted
        };

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private ActivationOperationHelper activationOperationHelper;

        private int serviceId;

        private ReadModel.FiberService service;
        private ReadModel.FiberServiceWorkOrder workOrder;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            activationOperationHelper = new ActivationOperationHelper(deliveryReadModelInterface);

            serviceId = Parameter.ServiceId;

            try
            {
                SetProvisioningContext();

                Result = new ReadModel.FWManualActivationSuccessNoticeProcessingData
                {
                    OrderId = service.FirstOrderId.Value,
                    WorkOrderCode = workOrder.OrderCodeOLO,
                    RouterOFDeviceType = service.RouterOFDeviceType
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
            workOrder = activationOperationHelper.GetCurrentWorkOrder(serviceId, AllowedWorkOrderStatuses, false);
            service = deliveryReadModelInterface.GetFiberService(serviceId);

            if (service.Provider != ReadModel.Enums.FiberServiceProvider.Fastweb)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVIDERNOTSUPPORTED.AddPar(ReadModel.Enums.FiberServiceProvider.Fastweb));
            }
        }

        public override void Reverse()
        {
        }
    }
}