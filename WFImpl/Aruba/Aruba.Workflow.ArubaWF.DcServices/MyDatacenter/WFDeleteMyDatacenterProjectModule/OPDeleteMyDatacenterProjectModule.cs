using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPDeleteMyDatacenterProjectModule : OperationBase<DTO.MyDatacenterDeleteProjectModuleParameter, bool, NullWorkflowOperationValidator<DTO.MyDatacenterDeleteProjectModuleParameter>>
    {
        TECHNO_SERV_ModelInterface _technoServModelInterface;

        public OPDeleteMyDatacenterProjectModule(DTO.MyDatacenterDeleteProjectModuleParameter parameter) : base(parameter)
        {
            _technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
        }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override void Reverse()
        {
            _technoServModelInterface.RollbackTransaction();
        }

        public override void Run()
        {
            if (UserContext.IDLoginTechnorail.HasValue)
            {
                if (Parameter!= null && Parameter.ProjectID.HasValue && Parameter.ModuleID.HasValue && Parameter.ModuleType.HasValue)
                {
                    _technoServModelInterface.BeginTransaction();

                    var result = _technoServModelInterface.DeleteMyDatacenterProjectModule(UserContext.IDLoginTechnorail.Value, Parameter.ProjectID.Value, Parameter.ModuleID.Value, (int)Parameter.ModuleType.Value);

                    _technoServModelInterface.CommitTransaction();

                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_DELETEPROJECTMODULE_MISSINGID);
                }
            }
            else
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_IDLOGIN_MISSING);
            }
        }
    }
}
