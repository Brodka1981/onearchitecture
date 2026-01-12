using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Workflow.WebApi.Controllers.ServiceContract
{
    public class PutServiceContractStatusAdminValidator : ApiControllerValidatorBase<DTO.ServiceContractStatus>
    {
        public PutServiceContractStatusAdminValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.ServiceContractStatus body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesServiceContract.VLD_SERVICECONTRACTSTATUS_SIGNATURE_DATA_REQUIRED);
            
             //to implement validation logics

            COMM_ReadModelInterface readModel = new COMM_ReadModelInterface(Controller.UserContext);
            var contract = readModel.GetServiceContractsAdmin(companyCode: body.CompanyCode, contractCode: body.ContractCode).ServiceContracts.FirstOrDefault();

            if (!((body.ContractStatusID == 3 && contract.ContractStatusID == 2 && contract.IsProcessing == false)
                || (body.ContractStatusID == 8 && contract.ContractStatusID == 2 && contract.IsProcessing == false)))
            {
                throw new WorkflowOperationException(MessageCodesServiceContract.VLD_SERVICECONTRACTSTATUS_INPUT_NOT_VALID);
            }
        }
    }
}