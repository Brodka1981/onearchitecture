using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFServiceNote
{
    public class OPInsertServiceNote : OperationBase<DTO.DeliveryServiceNote, ReadModel.DeliveryServiceInsertResult, InsertServiceNoteValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPInsertServiceNote(DTO.DeliveryServiceNote parametr) : base(parametr) { }

        public override void Run()
        {
            Result = new ReadModel.DeliveryServiceInsertResult();

            try
            {
                var deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

                deliveryModelInterface.InsertServiceNote(Parameter.ServiceId, Parameter.Content, Parameter.CreatedBy, Parameter.Priority);
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesDelivery.ERR_DELIVERY_SERVICENOTE_NOTES_INSERTIONEXCEPTION, e);
            }
        }

        public override void Reverse()
        {
        }
    }
}