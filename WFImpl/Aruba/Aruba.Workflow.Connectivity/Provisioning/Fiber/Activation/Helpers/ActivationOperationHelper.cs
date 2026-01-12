using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Activation.Helpers
{
    public class ActivationOperationHelper
    {
        private readonly ServiceManager serviceManager = new ServiceManager();

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public ActivationOperationHelper(DELIVERY_ReadModelInterface deliveryReadModelInterface)
        {
            this.deliveryReadModelInterface = deliveryReadModelInterface;
        }

        public ReadModel.FiberServiceWorkOrder GetCurrentWorkOrder(int serviceId, ReadModel.Enums.FiberServiceWorkOrderStatus[] allowedStatuses, bool onlyInProgress = true)
        {
            ReadModel.FiberServiceWorkOrder workOrder = deliveryReadModelInterface.GetFiberServiceActiveWorkOrder(serviceId, DTO.Enums.FiberServiceWorkOrderType.Activation);

            ValidateWorkOrder(workOrder, allowedStatuses, onlyInProgress);

            return workOrder;
        }

        public void ValidateWorkOrder(ReadModel.FiberServiceWorkOrder workOrder, ReadModel.Enums.FiberServiceWorkOrderStatus[] allowedStatuses, bool onlyInProgress)
        {
            if (workOrder == null || onlyInProgress && workOrder.IsClosed)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_ACTIVATIONNOTINPROGRESS);
            }

            if (!allowedStatuses.Contains(workOrder.Status))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_OPERATIONNOTALLOWED.AddPar(workOrder.Status));
            }
        }

        public TResponse SendProvisioningRequest<TResponse>(Func<ServiceManager, TResponse> requestSendingDelegate)
        {
            TResponse response;
            try
            {
                response = requestSendingDelegate(serviceManager);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPENFIBERREQUESTFAILURE, ex);
            }

            return response;
        }
    }
}