using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Data.Entity;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OpSetMyDatacenterProject : OperationBase<DTO.PostSetMyDatacenterProjectParameter, ReadModel.PostSetMyDatacenterProjectResult, NullWorkflowOperationValidator<DTO.PostSetMyDatacenterProjectParameter>>
    {
        private readonly TECHNO_SERV_ModelInterface _technoServModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;
        private DbContextTransaction _currentTransaction;

        public OpSetMyDatacenterProject(DTO.PostSetMyDatacenterProjectParameter parameter, TECHNO_SERV_ModelInterface technoServModelInterface, 
                                        TECHNO_SERV_ReadModelInterface technoServReadModelInterface, DbContextTransaction currentTransaction) : base(parameter)
        {
            _technoServModelInterface = technoServModelInterface;
            _technoServReadModelInterface = technoServReadModelInterface;

            _currentTransaction = currentTransaction;

        }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override void Reverse()
        {
            if (_currentTransaction != null)
            {
                _currentTransaction.Rollback();
                _currentTransaction.Dispose();
            }
        }

        public override void Run()
        {
            if (UserContext.IDLoginTechnorail.HasValue)
            {
                //if data is submitted...
                if(Parameter != null)
                {

                    if (Parameter.ProjectId.HasValue)
                    {
                        //If projectID specified, it's an update
                        _technoServModelInterface.UpdateMyDatacenterProject(UserContext.IDLoginTechnorail.Value, Parameter.ProjectId.Value, Parameter.ProjectName, Parameter.ModuleList);
                    }
                    else
                    {
                        //otherwise it's a new Project
                        _technoServModelInterface.InsertNewMyDatacenterProject(UserContext.IDLoginTechnorail.Value, Parameter.ProjectName, Parameter.BundleCode, Parameter.ModuleList);
                    }

                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_MISSING_DATA);
                }

            }
            else
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_IDLOGIN_MISSING);
            }
        }
    }
}
