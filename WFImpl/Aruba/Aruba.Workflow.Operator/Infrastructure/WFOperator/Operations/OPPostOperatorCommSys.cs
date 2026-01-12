using Aruba.Interfaces.Infrastructure.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Transactions;
using DTO = Aruba.Business.Infrastructure.Model.DTO;

namespace Aruba.Workflow.Operator.Infrastructure.WFOperator.Operations
{
    public class OPPostOperatorCommSys : OperationBase<DTO.Operator.PostOperatorCommSysParameter, bool, NullWorkflowOperationValidator<DTO.Operator.PostOperatorCommSysParameter>>
    {
        #region Constructor

        public OPPostOperatorCommSys(DTO.Operator.PostOperatorCommSysParameter parameter) : base(parameter) { }

        #endregion

        #region Overrides

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        #endregion

        #region Run method

        public override void Run()
        {
            var commSysModel = new COMMSYS_ModelInterface(UserContext);

            using (var transaction = new TransactionScope())
            {
                commSysModel.AddUser(Parameter.UserId.GetValueOrDefault(), Parameter.Username, Parameter.SubjectId, Parameter.CreatedBy, Parameter.CreatedOnUtc);
                transaction.Complete();
            }

            Result = true;
        }

        #endregion

        #region Reverse method

        public override void Reverse()
        {

        }

        #endregion
    }
}