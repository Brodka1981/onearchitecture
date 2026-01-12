using Aruba.Interfaces.Infrastructure.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.Infrastructure.WFOperator.Validators;
using System;
using DTO = Aruba.Business.Infrastructure.Model.DTO;

namespace Aruba.Workflow.Operator.Infrastructure.WFOperator.Operations
{
    public class OPPutOperatorRoles : OperationBase<DTO.Operator.PutOperatorRolesInternal, bool, PutOperatorRolesOperationValidator>
    {
        #region Constructor

        public OPPutOperatorRoles(DTO.Operator.PutOperatorRolesInternal parameter) : base(parameter) { }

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

                model.UpdateUserRoles(Parameter.UserId, Parameter.RoleIds);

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