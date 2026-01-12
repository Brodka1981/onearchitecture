using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Cloud.Controllers.SchedaProduct
{
    public class SchedaProductValidators : ApiControllerValidatorBase
    {
        public SchedaProductValidators(ApiControllerBase controller) : base(controller)
        {
        }

        public void Validate(SchedaProductOperationType type, DTO.SchedaProduct schedaProduct)
        {
            switch (type)
            {
                case SchedaProductOperationType.Get:
                    break;
                case SchedaProductOperationType.Insert:
                    ValidateSchedaProduct(schedaProduct);
                    break;
                case SchedaProductOperationType.Update:
                    ValidateSchedaProduct(schedaProduct);
                    ValidateSchedaProductExist(schedaProduct.SchedaProductId);
                    break;
                case SchedaProductOperationType.Delete:
                    ValidateSchedaProductExist(schedaProduct.SchedaProductId);
                    break;
            }
        }

        private void ValidateSchedaProduct(DTO.SchedaProduct sp)
        {
            if(string.IsNullOrWhiteSpace(sp.Description))
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_VALIDATION_SCHEDA_PRODUCTS_MANDATORY_DESCRIPTION);
            }
            if (string.IsNullOrWhiteSpace(sp.CodeC4C))
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_VALIDATION_SCHEDA_PRODUCTS_MANDATORY_CODE_C4C);
            }
            if (string.IsNullOrWhiteSpace(sp.EnCodeC4C))
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_VALIDATION_SCHEDA_PRODUCTS_MANDATORY_END_CODE_C4C);
            }
        }

        private void ValidateSchedaProductExist(int id)
        {
            var readModel = new TECHNO_CLOUD_ReadModelInterface(Controller.UserContext);
            if (!readModel.SchedaProductExist(id))
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_VALIDATION_SCHEDA_PRODUCTS_RECORD_DOESNT_EXIST.AddPar(id));
            }
        }
    }

    public enum SchedaProductOperationType
    {
        Get,
        Insert,
        Update,
        Delete
    }
}