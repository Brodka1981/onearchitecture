using Aruba.Interfaces.Model;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Common
{
    class ServiceOperationHelper
    {
        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        public ServiceOperationHelper(DELIVERY_ModelInterface deliveryModelInterface)
        {
            this.deliveryModelInterface = deliveryModelInterface;
        }

        public int AddOrMergeOperation(int workOrderId, DTO.Enums.FiberServiceEventType eventType, DTO.FiberServiceOperation newOperation, ReadModel.FiberServiceOperation existingOperation)
        {
            int operationId = 0;
            bool isMerged = false;

            if (existingOperation != null && (int)existingOperation.EventType == (int)eventType)
            {
                newOperation.ProcessingAttempt = existingOperation.ProcessingAttempt + 1;

                deliveryModelInterface.UpdateFiberServiceOperation(existingOperation.OperationId, newOperation);

                operationId = existingOperation.OperationId;
                isMerged = true;
            }

            if (!isMerged)
            {
                operationId = deliveryModelInterface.AddFiberServiceOperation(workOrderId, eventType, newOperation);
            }

            return operationId;
        }

        public int StoreOperation(int? operationId, int workOrderId, DTO.Enums.FiberServiceEventType eventType, DTO.FiberServiceOperation newOperation, ReadModel.FiberServiceOperation existingOperation = null)
        {
            int newOperationId;

            if (operationId.HasValue)
            {
                deliveryModelInterface.UpdateFiberServiceOperation(operationId.Value, newOperation);
                newOperationId = operationId.Value;
            }
            else
            {
                newOperationId = AddOrMergeOperation(workOrderId, eventType, newOperation, existingOperation);
            }

            return newOperationId;
        }
    }
}