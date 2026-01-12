using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.EmptyIntervention.Operations
{
    public class OPCreatePin : OperationBase<DTO.FiberServiceEmptyInterventionCreatePinRequest, ReadModel.FiberServiceEmptyInterventionCreatePinResponse, NullWorkflowOperationValidator<DTO.FiberServiceEmptyInterventionCreatePinRequest>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly IavHelper iavHelper;

        public OPCreatePin(DTO.FiberServiceEmptyInterventionCreatePinRequest parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            iavHelper = new IavHelper(deliveryReadModelInterface, deliveryModelInterface);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceEmptyInterventionCreatePinResponse();

            try
            {
                var activationWorkOrder = deliveryReadModelInterface.GetFiberServiceActiveWorkOrder(Parameter.ServiceId, DTO.Enums.FiberServiceWorkOrderType.Activation);

                var pin = IavHelper.RefusedPin;
                var pinStatus = DTO.Enums.FiberServiceEmptyInterventionPinStatuses.ToBeVerified;

                if (Parameter.IsAuthorized)
                {
                    pin = iavHelper.GenerateUniquePin(activationWorkOrder.OrderCodeOLO);
                    pinStatus = DTO.Enums.FiberServiceEmptyInterventionPinStatuses.WaitingNotification;
                }

                Result.Id = deliveryModelInterface.FiberServiceEmptyInterventionInsertPin(activationWorkOrder.WorkOrderId, pin,
                    Parameter.OperatorReason, pinStatus, DateTime.UtcNow, Parameter.OperatorName);

                Result.Pin = Parameter.IsAuthorized ? pin : null;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EMPTYINTERVENTION_CREATIONPIN, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}