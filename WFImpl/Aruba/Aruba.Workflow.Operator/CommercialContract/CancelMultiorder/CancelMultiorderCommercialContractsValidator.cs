using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class CancelMultiorderCommercialContractsValidator : WorkflowOperationValidatorBase<DTO.MultiorderCommercialContracts>
    {
        public override void Validate(DTO.MultiorderCommercialContracts multiOrderCommercialContracts)
        {
            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            var isCancellable = technoCommReadModelInterface.IsCommercialContractMultiOrderCancellable(multiOrderCommercialContracts.MultiorderId);
            if (!isCancellable)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_CONTRACTS_MULTIORDER_IS_NOT_CANCELLABLE);
            }

            //Take Info
            var multiorderInfo = technoCommReadModelInterface.GetCommercialContractMultiorderDetail(multiOrderCommercialContracts.MultiorderId);
            var contractDetail = technoCommReadModelInterface.GetCommercialContractDetail(multiorderInfo.ContractCode, multiorderInfo.VersionId);

            //Is the last version
            if (contractDetail.LastCommContractsVersionID != multiorderInfo.VersionId)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTCANCELMULTIORDER_NOTLASTVERSION.AddPar(multiOrderCommercialContracts.MultiorderId, multiorderInfo.VersionId));
            }

            //Is not evaded
            if (contractDetail.IsEvadedConfiguration)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTCANCELMULTIORDER_EVADEDVERSION.AddPar(multiOrderCommercialContracts.MultiorderId, multiorderInfo.VersionId));
            }

            //Only FirstPurchase and Upgrade Order can be cancelled
            if (multiorderInfo.RequestSavingType != ReadModel.Enums.CommContractsRequestSavingType.FirstOrder && multiorderInfo.RequestSavingType != ReadModel.Enums.CommContractsRequestSavingType.Upgrade)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTCANCELMULTIORDER_NOTFIRSTORUPGRADE.AddPar(multiOrderCommercialContracts.MultiorderId, multiorderInfo.VersionId));
            }

        }
    }
}
