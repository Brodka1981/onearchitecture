using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using System.Collections.ObjectModel;
using System.Data.Entity;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class WFSetMyDatacenterProject : WorkflowBase<DTO.PostSetMyDatacenterProjectParameter, ReadModel.PostSetMyDatacenterProjectResult, NullWorkflowOperationValidator<DTO.PostSetMyDatacenterProjectParameter>>
    {
        private TECHNO_SERV_ModelInterface _technoServModelInterface;
        private TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;

        public WFSetMyDatacenterProject(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }


        public override ObservableCollection<IOperationBase> GetSteps()
        {
            ArubaTechnorailDAL dalTechnorail = new ArubaTechnorailDAL();
            DbContextTransaction technorailTransaction = dalTechnorail.ArubaTechnorailContext.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            _technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext, dalTechnorail);
            _technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext, dalTechnorail);

            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OpSetMyDatacenterProject(Parameter, _technoServModelInterface, _technoServReadModelInterface, technorailTransaction));

            steps.Add(new OpPrepareSetMyDatacenterAutoRenew(Parameter, _technoServModelInterface, _technoServReadModelInterface));
            steps.Add(new OPSetMyDatacenterAutoRenew(new DTO.SetMyDatacenterAutoRenewParameter(), _technoServModelInterface, _technoServReadModelInterface, technorailTransaction));

            return steps;

        }

        public override ReadModel.PostSetMyDatacenterProjectResult GetResult()
        {
            ReadModel.PostSetMyDatacenterProjectResult result = GetStepOperation<OpSetMyDatacenterProject>().Result;

            //If needed, in the future we can add the list of auto-renew enabled modules.

            return result;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPSetMyDatacenterAutoRenew)
            {
                DTO.SetMyDatacenterAutoRenewParameter preparationResult = GetStepOperation<OpPrepareSetMyDatacenterAutoRenew>().Result;
                var setAutoRenewOperation = operation as OPSetMyDatacenterAutoRenew;

                if(preparationResult != null)
                {
                    setAutoRenewOperation.Parameter.DeviceId = preparationResult.DeviceId;
                    setAutoRenewOperation.Parameter.DeviceType = preparationResult.DeviceType;
                    setAutoRenewOperation.Parameter.EnableAutoRenew = preparationResult.EnableAutoRenew;
                    setAutoRenewOperation.Parameter.Modules = preparationResult.Modules;
                }
            }
        }
    }
}
