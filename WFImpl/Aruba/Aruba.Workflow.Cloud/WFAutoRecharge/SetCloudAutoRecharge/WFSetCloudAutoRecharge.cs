using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFPayment;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class WFSetCloudAutoRecharge : WorkflowBase<DTO.SetCloudAutoRechargeParameter, ReadModel.SetCloudAutoRechargeResult, NullWorkflowOperationValidator<DTO.SetCloudAutoRechargeParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFSetCloudAutoRecharge(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            var _technoCloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
            _technoCloudModelInterface.BeginTransaction();
            var operationPar = Parameter;
            steps.Add(new OPSetCloudAutoRecharge(operationPar, _technoCloudModelInterface));            
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }        

    }
}
