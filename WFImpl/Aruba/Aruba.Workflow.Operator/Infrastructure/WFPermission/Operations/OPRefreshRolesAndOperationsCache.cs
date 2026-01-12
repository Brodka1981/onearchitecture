using Aruba.Interfaces.Infrastructure.Model;
using System;


namespace Aruba.Workflow.Operator.Infrastructure.WFPermission.Operations
{
    public class OPRefreshRolesAndOperationsCache : OperationBase<Object, bool, NullWorkflowOperationValidator<Object>>
    {
        #region Constructor

        public OPRefreshRolesAndOperationsCache() : base(null) { }

        #endregion

        #region Overrides

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public override void Reverse()
        {
        }

        #endregion

        #region Run method

        public override void Run()
        {
            var model = new CONFIG_ModelInterface(UserContext);
            model.RefreshCache_Sys_RolesAndOperations();
            Result = true;
        }

        #endregion
    }
}
