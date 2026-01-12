using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFBlacklist.Operations
{
    public class OPEnqueueBlacklistImportOperation : OperationBase<DTO.Blacklist.EnqueueBlacklistImportOperationInternal, bool, NullWorkflowOperationValidator<DTO.Blacklist.EnqueueBlacklistImportOperationInternal>>
    {
        #region Constructor

        public OPEnqueueBlacklistImportOperation(DTO.Blacklist.EnqueueBlacklistImportOperationInternal parameter) : base(parameter) { }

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
            var model = new CUST_ModelInterface(UserContext);

            try
            {
                if (Parameter == null)
                    throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_PARAMETER);
                if (string.IsNullOrWhiteSpace(Parameter.ServiceUrl))
                    throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_SERVICE_URL);
                if (string.IsNullOrWhiteSpace(Parameter.ServiceUser))
                    throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_SERVICE_USER_NOT_SPECIFIED);

                if (model.BlackListImportOperationIsRunning(Parameter.ServiceUrl))
                    throw new WorkflowOperationException(MessageCodesBlacklist.ERR_BLACKLIST_OPERATION_ALREADY_RUNNING.AddPar(Parameter.ServiceUrl, Parameter.ServiceUser));

                var operationID = model.EnqueueBlackListImportOperation(Parameter.ServiceUrl, Parameter.ServiceUser);

                var workflowParameter = new DTO.Blacklist.ImportGetBlacklistItemsInternal { OperationID = operationID, ServiceUrl = Parameter.ServiceUrl, ServiceUser = Parameter.ServiceUser };

                ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFBlacklist.WFImportBlacklistItems", workflowParameter);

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