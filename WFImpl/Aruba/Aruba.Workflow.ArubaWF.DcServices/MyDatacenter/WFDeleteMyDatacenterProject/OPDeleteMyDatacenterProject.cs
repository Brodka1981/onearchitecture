using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPDeleteMyDatacenterProject : OperationBase<DTO.MyDatacenterDeleteProjectParameter, bool, NullWorkflowOperationValidator<DTO.MyDatacenterDeleteProjectParameter>>
    {
        TECHNO_SERV_ModelInterface _technoServModelInterface;

        public OPDeleteMyDatacenterProject(DTO.MyDatacenterDeleteProjectParameter parameter) : base(parameter)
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
                if (Parameter!= null && Parameter.MyDatacenterProjectID.HasValue)
                {
                    _technoServModelInterface.BeginTransaction();

                    var result = _technoServModelInterface.DeleteMyDatacenterProject(UserContext.IDLoginTechnorail.Value, Parameter.MyDatacenterProjectID.Value);

                    _technoServModelInterface.CommitTransaction();

                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_DELETEPROJECT_MISSINGID);
                }
            }
            else
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_IDLOGIN_MISSING);
            }
        }
    }
}
