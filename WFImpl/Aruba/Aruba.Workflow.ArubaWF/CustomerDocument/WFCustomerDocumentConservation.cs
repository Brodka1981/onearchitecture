using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.CustomerDocument
{
    public class WFCustomerDocumentConservation : WorkflowBase<DTO.ProcessDocumentConservationRequest, ReadModel.ProcessDocumentConservationResult, NullWorkflowOperationValidator<DTO.ProcessDocumentConservationRequest>>
    {
        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return true; } }

        public WFCustomerDocumentConservation(MessageBrokerRequest request) : base(request)
        {            
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPCustomerDocumentConservation(Parameter));            
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {            
        }        
    }
}