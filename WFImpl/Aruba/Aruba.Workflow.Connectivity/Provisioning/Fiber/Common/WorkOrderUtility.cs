using Aruba.MessageBrokerSystem.Entities;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Common
{
    public static class WorkOrderUtility
    {
        public static int GetServiceId(this ReadModel.FiberServiceWorkOrder workOrder)
        {
            if (!workOrder.ServiceId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_WORKORDERS_SERVICENOTRELATED.AddPar(workOrder.OrderCodeOLO));
            }

            return workOrder.ServiceId.Value;
        }
    }
}