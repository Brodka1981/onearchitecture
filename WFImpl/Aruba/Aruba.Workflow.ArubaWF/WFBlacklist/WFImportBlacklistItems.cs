using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFBlacklist.Operations;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFBlacklist
{
    public class WFImportBlacklistItems : WorkflowBase<DTO.Blacklist.ImportGetBlacklistItemsInternal, bool, NullWorkflowOperationValidator<DTO.Blacklist.ImportGetBlacklistItemsInternal>>
    {
        #region Constructor

        public WFImportBlacklistItems(MessageBrokerRequest message) : base(message) { }

        #endregion

        #region Overrides

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPImportGetBlacklistItems(Parameter));
            steps.Add(new OPImportCreateBlacklistItems(new DTO.Blacklist.ImportCreateBlacklistItemsInternal()));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 1:
                    break;
                case 2:
                    var currOperation = (OPImportCreateBlacklistItems)operation;
                    var prevOperation = (OPImportGetBlacklistItems)previousOperation;

                    currOperation.Parameter.OperationID = Parameter.OperationID;
                    currOperation.Parameter.ServiceUser = Parameter.ServiceUser;
                    currOperation.Parameter.Items = prevOperation.Result;

                    break;
                default:
                    break;
            }
        }

        #endregion
    }
}