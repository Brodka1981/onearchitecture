using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.EmptyIntervention.Operations
{
    public class OPUpdatePin : OperationBase<DTO.FiberServiceEmptyInterventionUpdatePinRequest, ReadModel.FiberServiceEmptyInterventionUpdatePinResponse, NullWorkflowOperationValidator<DTO.FiberServiceEmptyInterventionUpdatePinRequest>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly IavHelper iavHelper;

        public OPUpdatePin(DTO.FiberServiceEmptyInterventionUpdatePinRequest parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            iavHelper = new IavHelper(deliveryReadModelInterface, deliveryModelInterface);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceEmptyInterventionUpdatePinResponse();

            var iavPin = deliveryReadModelInterface.FiberServiceEmptyInterventionGetPins(fiberServiceEmptyInterventionId: Parameter.Id)
                .First();

            if (Parameter.Status == DTO.Enums.FiberServiceEmptyInterventionPinStatuses.Disputed &&
                !string.IsNullOrEmpty(iavPin.OrderId.ToString()))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EMPTYINTERVENTION_ORDERPRESENT);
            }

            if (iavPin.FiberServiceEmptyInterventionStatusId == ReadModel.Enums.FiberServiceEmptyInterventionPinStatuses.NotBillable)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EMPTYINTERVENTION_NOTBILLABLE_UNCHANGEABLE);
            }

            deliveryModelInterface.BeginTransaction();
            
            try
            {
                var noteText = $"Stato pin {iavPin.Pin} cambiato da \"{iavHelper.MapStatus(iavPin.FiberServiceEmptyInterventionStatusId)}\" a \"{iavHelper.MapStatus(Parameter.Status)}\" con motivazione: {Parameter.OperatorReason}";

                deliveryModelInterface.FiberServiceEmptyInterventionUpdateStatus(iavPin.FiberServiceEmptyInterventionId, Parameter.Status);
                deliveryModelInterface.InsertServiceNote(iavPin.ServiceId, noteText, Parameter.OperatorName);
                
                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EMPTYINTERVENTION_UPDATEPIN, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}