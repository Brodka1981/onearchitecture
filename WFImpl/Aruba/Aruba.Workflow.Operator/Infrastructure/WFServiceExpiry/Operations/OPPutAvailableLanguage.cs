using Aruba.Interfaces.Infrastructure.Model;
using System;
using DTO = Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using RM = Aruba.Business.Infrastructure.Model.ReadModel.ServiceExpiry;

namespace Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.Operations
{
    public class OPPutAvailableLanguage : OperationBase<DTO.PutAvailableLanguage, RM.WFPutAvailableLanguageResult, NullWorkflowOperationValidator<DTO.PutAvailableLanguage>>
    {
        #region Constructor
        public OPPutAvailableLanguage(DTO.PutAvailableLanguage parameter) : base(parameter)
        {
        }

        #endregion

        public override void Run()
        {
            var modelInterface = new SERVICEEXPIRY_ModelInterface(UserContext);
            modelInterface.PutAvailableLanguage(
                 Parameter.LanguageCode,
                 Parameter.LanguageName);

            Result = new RM.WFPutAvailableLanguageResult()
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
