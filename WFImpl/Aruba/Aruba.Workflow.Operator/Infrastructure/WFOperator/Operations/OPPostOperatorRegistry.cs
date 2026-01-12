using Aruba.Business.Infrastructure.Model.DTO.Operator;
using Aruba.Interfaces.Infrastructure.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Transactions;
using DTO = Aruba.Business.Infrastructure.Model.DTO;

namespace Aruba.Workflow.Operator.Infrastructure.WFOperator.Operations
{
    public class OPPostOperatorRegistry : OperationBase<DTO.Operator.PostOperatorRegistryParameter, DTO.Operator.PostOperatorCommSysParameter, NullWorkflowOperationValidator<DTO.Operator.PostOperatorRegistryParameter>>
    {
        #region Constructor

        public OPPostOperatorRegistry(DTO.Operator.PostOperatorRegistryParameter parameter) : base(parameter) { }

        #endregion

        #region Overrides

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        #endregion

        #region Run method

        public override void Run()
        {
            var registryModel = new REGISTRY_ModelInterface(UserContext);

            using (var transaction = new TransactionScope())
            {
                Parameter.UserId = registryModel.AddUser(Parameter.Username, Parameter.SubjectId, Parameter.CreatedBy, Parameter.CreatedOnUtc);
                registryModel.UpdateUserRoles(Parameter.UserId.GetValueOrDefault(), Parameter.RoleIds);

                transaction.Complete();
            }

            Result = new PostOperatorCommSysParameter
            {
                UserId = Parameter.UserId,
                Username = Parameter.Username,
                SubjectId = Parameter.SubjectId,
                CreatedBy = Parameter.CreatedBy,
                CreatedOnUtc = Parameter.CreatedOnUtc,
                IsNew = Parameter.IsNew
            };
        }

        #endregion

        #region Reverse method

        public override void Reverse()
        {
            if (Result != null && Result.UserId.HasValue)
            {
                try
                {
                    var registryModel = new REGISTRY_ModelInterface(UserContext);
                    registryModel.DeleteUser(Result.UserId.GetValueOrDefault(), UserContext.UserName, DateTime.UtcNow);
                }
                catch { }
            }
        }

        #endregion
    }
}