using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class WFBlackListFps : WorkflowBase<DTO.BlacklistFps, RM.BlacklistFpsResult, WFBlackListFpsValidator>
    {
        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return true; } }

        public WFBlackListFps(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var ops = new ObservableCollection<IOperationBase>();

            switch (Parameter.BlacklistKind)
            {
                case "BLACKLIST_LOGIN_CLOUD":
                    ops.Add(new OPBlackListFps(Parameter));
                    break;

                case "BLACKLIST_CLOUD_INT":
                    ops.Add(new OPBlackListCommSysFps(Parameter));
                    break;

                case "BLACKLIST_LOGIN_CLOUD_ABUSE":
                    ops.Add(new OPBlackListFpsAbuse(Parameter));
                    break;
            }

            return ops;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
