using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class WFInactiveUserManagement : WorkflowBase<DTO.InactiveUserManagement, RM.InactiveUserManagementResult, NullWorkflowOperationValidator<DTO.InactiveUserManagement>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFInactiveUserManagement(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            switch (Parameter.FlowType)
            {
                case DTO.InactiveUserManagement.FlowType_ExtraCredit:
                    steps.Add(new OPExtraCredit());
                    break;

                case DTO.InactiveUserManagement.FlowType_UserInactivity:
                    steps.Add(new OPUserInactivity());
                    break;

                case DTO.InactiveUserManagement.FlowType_FirstAccessUser:
                    steps.Add(new OPFirstAccessUser());
                    break;

                case DTO.InactiveUserManagement.FlowType_UserSuspended:
                    steps.Add(new OPUserSuspended());
                    break;
                case DTO.InactiveUserManagement.FlowType_Autorecharge:
                    steps.Add(new OPUsersWithoutAutorecharge());
                    break;
            }


            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
