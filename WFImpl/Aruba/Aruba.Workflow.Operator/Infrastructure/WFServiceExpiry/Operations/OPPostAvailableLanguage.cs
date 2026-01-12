using Aruba.Interfaces.Infrastructure.Model;
using System;
using DTO = Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using RM = Aruba.Business.Infrastructure.Model.ReadModel.ServiceExpiry;

namespace Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.Operations
{
    public class OPPostAvailableLanguage : OperationBase<DTO.PostAvailableLanguage, RM.WFPostAvailableLanguageResult, NullWorkflowOperationValidator<DTO.PostAvailableLanguage>>
    {
        #region Constructor
        public OPPostAvailableLanguage(DTO.PostAvailableLanguage parameter) : base(parameter)
        {
        }

        #endregion

        public override void Run()
        {
            var modelInterface = new SERVICEEXPIRY_ModelInterface(UserContext);
            modelInterface.PostAvailableLanguage(
                 Parameter.LanguageCode,
                 Parameter.LanguageName);

            Result = new RM.WFPostAvailableLanguageResult()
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
