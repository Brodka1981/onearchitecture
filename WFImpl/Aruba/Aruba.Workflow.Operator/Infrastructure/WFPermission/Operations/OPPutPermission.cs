using Aruba.Interfaces.Infrastructure.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.Infrastructure.Model.DTO;

namespace Aruba.Workflow.Operator.Infrastructure.WFPermission.Operations
{
    public class OPPutPermission : OperationBase<DTO.Permission.PutPermissionInternal, bool, NullWorkflowOperationValidator<DTO.Permission.PutPermissionInternal>>
    {
        #region Constructor

        public OPPutPermission(DTO.Permission.PutPermissionInternal parameter) : base(parameter) { }

        #endregion

        #region Overrides

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override void Reverse()
        {
        }

        #endregion

        #region Run method

        public override void Run()
        {
            try
            {
                var model = new REGISTRY_ModelInterface(UserContext);

                model.UpdatePermission(Parameter.PermissionID, Parameter.Description, string.Join("|", Parameter.OperationIds));   

                Result = true;
            }
            catch (WorkflowOperationException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion
    }
}