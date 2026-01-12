using Aruba.Interfaces.Infrastructure.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.Infrastructure.WFOperator.Helpers;
using Aruba.Workflow.Operator.Infrastructure.WFOperator.Validators;
using System;
using DTO = Aruba.Business.Infrastructure.Model.DTO;

namespace Aruba.Workflow.Operator.Infrastructure.WFOperator.Operations
{
    public class OPPutOperatorStatus : OperationBase<DTO.Operator.PutOperatorStatusInternal, bool, PutOperatorStatusOperationValidator>
    {
        #region Constructor

        public OPPutOperatorStatus(DTO.Operator.PutOperatorStatusInternal parameter) : base(parameter) { }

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
                var registryModel = new REGISTRY_ModelInterface(UserContext);
                var commSysModel = new COMMSYS_ModelInterface(UserContext);

                var modifiedBy = UserContext.UserName;
                var status = (DTO.Operator.OperatorStatuses)Parameter.StatusId;
                var user = registryModel.GetUserById(Parameter.UserId);

                if(status == DTO.Operator.OperatorStatuses.Deleted)
                {
                    registryModel.DeleteUser(Parameter.UserId, modifiedBy, DateTime.UtcNow);
                    commSysModel.DeleteUser(Parameter.UserId, user.Username, modifiedBy, DateTime.UtcNow);
                    WFOperatorHelper.SetCerberoUserEnableStatus(ClientIP, user.Username, false);
                }
                else
                {
                    registryModel.EnableUser(Parameter.UserId, status == DTO.Operator.OperatorStatuses.Active, modifiedBy, DateTime.UtcNow);
                    commSysModel.EnableUser(Parameter.UserId, user.Username, status == DTO.Operator.OperatorStatuses.Active, modifiedBy, DateTime.UtcNow);
                    WFOperatorHelper.SetCerberoUserEnableStatus(ClientIP, user.Username, status == DTO.Operator.OperatorStatuses.Active);
                }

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