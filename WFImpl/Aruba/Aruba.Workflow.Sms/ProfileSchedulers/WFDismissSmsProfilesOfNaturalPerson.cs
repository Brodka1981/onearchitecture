using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Sms
{
    public class WFDismissSmsProfilesOfNaturalPerson : WorkflowBase<DTO.DismissSmsProfilesOfNaturalPerson, ReadModel.DismissSmsProfilesOfNaturalPersonResult, NullWorkflowOperationValidator<DTO.DismissSmsProfilesOfNaturalPerson>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFDismissSmsProfilesOfNaturalPerson(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPDismissSmsProfilesOfNaturalPerson(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}