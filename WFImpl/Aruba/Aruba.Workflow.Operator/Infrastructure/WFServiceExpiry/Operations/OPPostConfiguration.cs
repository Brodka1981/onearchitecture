using Aruba.Interfaces.Infrastructure.Model;
using System;
using DTO = Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using RM = Aruba.Business.Infrastructure.Model.ReadModel.ServiceExpiry;

namespace Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.Operations
{
    public class OPPostConfiguration : OperationBase<DTO.PostConfigurationInternal, RM.WFPostConfigurationResult, NullWorkflowOperationValidator<DTO.PostConfigurationInternal>>
    {
        #region Constructor
        public OPPostConfiguration(DTO.PostConfigurationInternal parameter) : base(parameter)
        {
        }

        #endregion

        public override void Run()
        {
            var modelInterface = new SERVICEEXPIRY_ModelInterface(UserContext);
            modelInterface.PostConfiguration(
                 Parameter.ProductCode,
                 Parameter.ProductName,
                 Parameter.ProductType,
                 Parameter.UserDataSourceType,
                 Parameter.UserDataSourceIdentifier,
                 Parameter.ServiceDataSourceType,
                 Parameter.ServiceDataSourceIdentifier,
                 Parameter.DefaultLanguageCode);

            Result = new RM.WFPostConfigurationResult()
            {
                Success = true,
            };


        }

        #region Overrides
        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
