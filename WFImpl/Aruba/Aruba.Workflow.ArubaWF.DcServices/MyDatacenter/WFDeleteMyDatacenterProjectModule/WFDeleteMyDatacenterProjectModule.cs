using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class WFDeleteMyDatacenterProjectModule : WorkflowBase<DTO.MyDatacenterDeleteProjectModuleParameter, bool, NullWorkflowOperationValidator<DTO.MyDatacenterDeleteProjectModuleParameter>>
    {
        private TECHNO_COMM_ModelInterface _technoCommModelInterface;


        public WFDeleteMyDatacenterProjectModule(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }


        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPDeleteMyDatacenterProjectModule(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
