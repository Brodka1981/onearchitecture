using System;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator.CommercialContract.EditContract
{
    public class UpdateCommercialContractStatusValidator : WorkflowOperationValidatorBase<DTO.ChangeContractStatusRequest>
    {
        public override void Validate(DTO.ChangeContractStatusRequest request)
        {
            var readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            ReadModel.CommercialContractBasicInfo contractInfo = readModelInterface.GetCommercialContractBasicInfo(request.ContractId);
          //  ReadModel.CommercialContract contract = readModelInterface.GetCommercialContract(request.ContractId);
            if (contractInfo == null)// || contract==null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTNOTEXIST);
            }

            if (contractInfo.IsDisabled)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTDISABLED);
            }

            if (contractInfo.HasPendingMigration)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTMIGRATIONPENDING);
            }
           /* if (request.ChangeStatusDate.HasValue)
            {
                DateTime contractActivationDate = new DateTime();
                DateTime contractExpirationDate = new DateTime();
                if(request.ChangeStatusDate<contractActivationDate ||request.ChangeStatusDate>contractExpirationDate)
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTMIGRATIONPENDING);



            }*/

        }
    }
}