using Aruba.Interfaces.Infrastructure.Model;
using System;
using DTO = Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using RM = Aruba.Business.Infrastructure.Model.ReadModel.ServiceExpiry;

namespace Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.Operations
{
    public class OPDeleteAvailableLanguage : OperationBase<DTO.DeleteAvailableLanguageInternal, RM.WFDeleteAvailableLanguageResult, NullWorkflowOperationValidator<DTO.DeleteAvailableLanguageInternal>>
    {
        #region Constructor
        public OPDeleteAvailableLanguage(DTO.DeleteAvailableLanguageInternal parameter) : base(parameter)
        {
        }

        #endregion

        public override void Run()
        {
            var modelInterface = new SERVICEEXPIRY_ModelInterface(UserContext);

            modelInterface.DeleteAvailableLanguage(Parameter.LanguageCode);

            Result = new RM.WFDeleteAvailableLanguageResult()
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
