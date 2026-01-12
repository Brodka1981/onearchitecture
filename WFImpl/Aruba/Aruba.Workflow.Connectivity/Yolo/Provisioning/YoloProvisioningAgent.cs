using Aruba.Interfaces.Model;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Connectivity.Yolo
{
    public class YoloProvisioningAgent
    {
        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        public YoloProvisioningAgent(DELIVERY_ModelInterface deliveryModelInterface)
        {
            this.deliveryModelInterface = deliveryModelInterface;
        }

        public int StartCyberSecurityActivation(int fiberServiceId, int additionalServiceId, DateTime startDate, DateTime? requestedOnUtc = null)
        {
            int workOrderId = deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
            {
                Type = DTO.Enums.FiberServiceWorkOrderType.YoloCyberSecurityActivation,
                FiberServiceId = fiberServiceId,
                OrderCodeOLO = $"YoloCs_{additionalServiceId}A",
                StartDateUtc = startDate.Date,
                UpdateDateUtc = requestedOnUtc ?? DateTime.UtcNow,
                Status = DTO.Enums.FiberServiceWorkOrderStatus.YoloServiceActivationNotStarted
            });

            deliveryModelInterface.SetFiberServiceAdditionalServiceActivation(additionalServiceId, DTO.Enums.ServiceStatus.ToBeActivated, activatedOnUtc: null);
            deliveryModelInterface.SetFiberServiceAdditionalServiceActivationWorkOrder(additionalServiceId, workOrderId);

            deliveryModelInterface.SetFiberServiceAdditionalServiceAlwaysBillFrom(additionalServiceId, alwaysBillFromDate: startDate.Date);

            return workOrderId;
        }

        public int StartHomeAssistanceActivation(int fiberServiceId, int additionalServiceId, DateTime startDate, DateTime? requestedOnUtc = null)
        {
            int workOrderId = deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
            {
                Type = DTO.Enums.FiberServiceWorkOrderType.YoloHomeAssistanceActivation,
                FiberServiceId = fiberServiceId,
                OrderCodeOLO = $"YoloHa_{additionalServiceId}A",
                StartDateUtc = startDate.Date,
                UpdateDateUtc = requestedOnUtc ?? DateTime.UtcNow,
                Status = DTO.Enums.FiberServiceWorkOrderStatus.YoloServiceActivationNotStarted
            });

            deliveryModelInterface.SetFiberServiceAdditionalServiceActivation(additionalServiceId, DTO.Enums.ServiceStatus.ToBeActivated, activatedOnUtc: null);
            deliveryModelInterface.SetFiberServiceAdditionalServiceActivationWorkOrder(additionalServiceId, workOrderId);

            deliveryModelInterface.SetFiberServiceAdditionalServiceAlwaysBillFrom(additionalServiceId, alwaysBillFromDate: startDate.Date);

            return workOrderId;
        }

        public int StartCyberSecurityDeactivation(int fiberServiceId, int additionalServiceId, DateTime startDate, DateTime? requestedOnUtc = null)
        {
            int workOrderId = deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
            {
                Type = DTO.Enums.FiberServiceWorkOrderType.YoloCyberSecurityDeactivation,
                FiberServiceId = fiberServiceId,
                OrderCodeOLO = $"YoloCs_{additionalServiceId}D",
                StartDateUtc = startDate.Date,
                UpdateDateUtc = requestedOnUtc ?? DateTime.UtcNow,
                Status = DTO.Enums.FiberServiceWorkOrderStatus.YoloServiceDeactivationNotStarted
            });

            deliveryModelInterface.SetFiberServiceAdditionalServiceDeactivation(additionalServiceId, DTO.Enums.ServiceStatus.ToBeDeactivated, deactivatedOnUtc: null, deactivationScheduledOnUtc: startDate.Date);
            deliveryModelInterface.SetFiberServiceAdditionalServiceDectivationWorkOrder(additionalServiceId, workOrderId);

            deliveryModelInterface.SetFiberServiceAdditionalServiceAlwaysBillTo(additionalServiceId, alwaysBillToDate: startDate.Date);

            return workOrderId;
        }

        public int StartHomeAssistanceDeactivation(int fiberServiceId, int additionalServiceId, DateTime startDate, DateTime? requestedOnUtc = null)
        {
            int workOrderId = deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
            {
                Type = DTO.Enums.FiberServiceWorkOrderType.YoloHomeAssistanceDeactivation,
                FiberServiceId = fiberServiceId,
                OrderCodeOLO = $"YoloHa_{additionalServiceId}D",
                StartDateUtc = startDate.Date,
                UpdateDateUtc = requestedOnUtc ?? DateTime.UtcNow,
                Status = DTO.Enums.FiberServiceWorkOrderStatus.YoloServiceDeactivationNotStarted
            });

            deliveryModelInterface.SetFiberServiceAdditionalServiceDeactivation(additionalServiceId, DTO.Enums.ServiceStatus.ToBeDeactivated, deactivatedOnUtc: null, deactivationScheduledOnUtc: startDate.Date);
            deliveryModelInterface.SetFiberServiceAdditionalServiceDectivationWorkOrder(additionalServiceId, workOrderId);

            deliveryModelInterface.SetFiberServiceAdditionalServiceAlwaysBillTo(additionalServiceId, alwaysBillToDate: startDate.Date);

            return workOrderId;
        }
    }
}
