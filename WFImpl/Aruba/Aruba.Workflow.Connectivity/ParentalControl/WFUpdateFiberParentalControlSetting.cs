using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFUpdateFiberParentalControlSetting : WorkflowBase<DTO.UpdateFiberParentalControlSettingRequest, ReadModel.UpdateFiberParentalControlSettingResult, NullWorkflowOperationValidator<DTO.UpdateFiberParentalControlSettingRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFUpdateFiberParentalControlSetting(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.UpdateFiberParentalControlSettingRequest operationParameter = Parameter;

            steps.Add(new OPUpdateFiberParentalControlSetting(operationParameter));

            if (Parameter.ApplyImmediately)
            {
                steps.Add(new OPProcessFiberParentalControlSettings(new DTO.ProcessFiberParentalControlSettingsParameter
                {
                    ServiceId = Parameter.ServiceId
                }));
            }

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPProcessFiberParentalControlSettings)
            {
                ReadModel.UpdateFiberParentalControlSettingResult output = GetStepOperation<OPUpdateFiberParentalControlSetting>().Result;
                DTO.ProcessFiberParentalControlSettingsParameter input = ((OPProcessFiberParentalControlSettings)operation).Parameter;

                input.SettingId = output.ParentalControlSettingId;
            }
        }

        public override ReadModel.UpdateFiberParentalControlSettingResult GetResult() => GetStepOperation<OPUpdateFiberParentalControlSetting>()?.Result;
    }
}