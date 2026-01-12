using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessFiberParentalControlSettings : WorkflowBase<DTO.ProcessFiberParentalControlSettingsParameter, ReadModel.ProcessFiberParentalControlSettingsResult, NullWorkflowOperationValidator<DTO.ProcessFiberParentalControlSettingsParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessFiberParentalControlSettings(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.ProcessFiberParentalControlSettingsParameter operationParameter = Parameter;

            steps.Add(new OPProcessFiberParentalControlSettings(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}