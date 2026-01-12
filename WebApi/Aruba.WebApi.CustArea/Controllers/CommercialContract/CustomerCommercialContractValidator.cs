using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Configuration;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.CustArea.Controllers
{
    public class PostContractRenewValidator : ApiControllerValidatorBase<DTO.ContractRenewPar>
    {
        public PostContractRenewValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.ContractRenewPar body)
        {
            var technoReadModel = new TECHNO_COMM_ReadModelInterface(Controller.UserContext);
            var technoCommReadModel = new TECHNO_CUST_COMM_ReadModelInterface(Controller.UserContext);
            var nextRenewCloudInDays = Convert.ToInt32(ConfigurationManager.AppSettings["CommContracts.AllowedNextRenewDays"]);

            if (!technoReadModel.CheckCommercialContractOwner(body.ContractCode, Controller.UserContext.IDAnagraficaTechnorail))
                throw new WorkflowOperationException(MessageCodesCustomerCommercialContract.VLD_CONTRACTS_POST_RENEW_CHECK_OWNER);
                
            
            int contractId = technoReadModel.GetCommercialContractId(body.ContractCode).Value;
            var commercialContract = technoCommReadModel.GetCustomerCommercialContract(contractId, nextRenewCloudInDays, Controller.IsCustomer ? Controller.UserContext.IDLoginTechnorail : null);
            if (commercialContract == null || commercialContract.RenewalFromCustomerArea == false)
                throw new WorkflowOperationException(MessageCodesCustomerCommercialContract.VLD_CONTRACTS_POST_RENEW_NOT_ALLOWED);


        }
    }
}