using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using Aruba.ServiceReferences;
using CloudComputing = Aruba.ServiceReferences.CloudComputing;
using System.Linq;

namespace Aruba.WebApi.Operator.Controllers.CommercialContract.Validators
{
    public class PutCommercialContractValidator : ApiControllerValidatorBase<DTO.CommercialContractUpdate>
    {
        private TECHNO_COMM_ReadModelInterface readModelInterface;       
        private ApiControllerBase myController;
        public PutCommercialContractValidator(ApiControllerBase controller) : base(controller)
        {
            myController = controller;
            readModelInterface = new TECHNO_COMM_ReadModelInterface(myController.UserContext);           
        }


        public override void Validate(DTO.CommercialContractUpdate entity)
        {
            if (entity == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_GENERIC_INVALIDREQUEST);
            }
            else
            {

                if (!entity.IsFlexible)
                {
                    //cotrollo flexible
                    readModelInterface.IsCommercialContractCloudFlexibleValid(entity.LoginId, entity.ContractServices, myController.UserContext);

                }

            }
        }
    }
}