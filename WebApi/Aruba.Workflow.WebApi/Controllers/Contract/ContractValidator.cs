using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.WebApi.Controllers.Contract
{
    public class DeleteContractValidator : ApiControllerValidatorBase<DTO.LegalContractSignatureInternal>
    {
        public DeleteContractValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.LegalContractSignatureInternal body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesContract.VLD_CONTRACT_SIGNATURE_DATA_REQUIRED);
            if (String.IsNullOrEmpty(body.ContractCode))
                throw new WorkflowOperationException(MessageCodesContract.VLD_CONTRACT_CODE_REQUIRED);
            if (string.IsNullOrEmpty(body.SignatureName))
                throw new WorkflowOperationException(MessageCodesContract.VLD_CONTRACT_SIGNATURE_CONTENT_REQUIRED);
        }
    }

    public class DeleteMarketingConsensusValidator : ApiControllerValidatorBase<DTO.DeleteMarketingConsensusRequest>
    {
        public DeleteMarketingConsensusValidator(ApiControllerBase apiController)
            : base(apiController)
        {

        }

        public override void Validate(DTO.DeleteMarketingConsensusRequest body)
        {            
            var custReadModel = new TECHNO_CUST_ReadModelInterface(Controller.UserContext);

            var customer = custReadModel.GetCustomerByID(body.CustomerId);

            if (customer == null)
            {
                throw new WorkflowOperationException(MessageCodesContract
                    .ERR_CONTRACT_DELETE_MARKETING_CONSENSUS_CUSTOMER_NOT_FOUND
                    .AddPar(body.CustomerId));
            }

            var hashedEmail = HashProvider.GenerateMD5Hash(customer.Email);
            
            if (hashedEmail != body.CustomerEmailSha256)
            {
                throw new WorkflowOperationException(MessageCodesContract.ERR_CONTRACT_DELETE_MARKETING_CONSENSUS_INVALID_MAIL_HASH);
            }
        }
    }
}