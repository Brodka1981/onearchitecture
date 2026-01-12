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
    public class PutServiceContractElementStatusAdminValidator : ApiControllerValidatorBase<DTO.ServiceContractElementStatus>
    {
        public PutServiceContractElementStatusAdminValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.ServiceContractElementStatus body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesServiceContract.VLD_SERVICECONTRACTELEMENTSTATUS_SIGNATURE_DATA_REQUIRED);

            //to implement validation logics

            COMM_ReadModelInterface readModel = new COMM_ReadModelInterface(Controller.UserContext);

            var contractElement = readModel.GetServiceContractElement(body.ContractElementID);

            if (contractElement.IsManuallyProvisioned==false)
                throw new WorkflowOperationException(MessageCodesServiceContract.VLD_SERVICECONTRACTELEMENT_NOT_MANUALLY_PROVISIONED);

            if (!((contractElement.ContractElementStatusID == 1 && contractElement.IsProcessing==true && body.ContractElementStatusID == 2)
                || (contractElement.ContractElementStatusID == 1 && contractElement.IsProcessing == true && body.ContractElementStatusID == 1)
                || (contractElement.ContractElementStatusID == 3 && contractElement.IsProcessing == true && body.ContractElementStatusID == 4)
                || (contractElement.ContractElementStatusID == 3 && contractElement.IsProcessing == true && body.ContractElementStatusID == 3)
                || (contractElement.ContractElementStatusID == 8 && contractElement.IsProcessing == true && body.ContractElementStatusID == 9)
                || (contractElement.ContractElementStatusID == 8 && contractElement.IsProcessing == true && body.ContractElementStatusID == 8)))
            {
                throw new WorkflowOperationException(MessageCodesServiceContract.VLD_SERVICECONTRACTELEMENT_STATUS_NOT_MANAGED);
            }
        }
    }
}