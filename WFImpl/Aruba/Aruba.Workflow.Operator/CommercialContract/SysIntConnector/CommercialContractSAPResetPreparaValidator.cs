using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator.CommercialContract.SysIntConnector
{
    public class CommercialContractSAPResetPreparaValidator : WorkflowOperationValidatorBase<DTO.CommercialContractSAPResetPreparaRequest>
    {
        public override void Validate(CommercialContractSAPResetPreparaRequest request)
        {
            var readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            List<ReadModel.CommContractsSAPExportContractsData> dataToProcess = readModelInterface.GetCommContractSAPExportContracts(idExport: request.IDExport);
            if (dataToProcess == null || dataToProcess.Count <= 0)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_RESETPREPARE_DATANOTEXIST);
            }
            ReadModel.CommContractsSAPExportContractsData contractToReset = dataToProcess[0];
            SAPHelpers SAPHelpers = new SAPHelpers();
            CommercialContractSAPStatiRichieste azioneAperta = SAPHelpers.GetStatoRichiestaAperta();
            CommercialContractSAPStatiRichieste azioneChiusa = SAPHelpers.GetStatoRichiestaChiusa();
            
            if (contractToReset.prep_IDDetail.GetValueOrDefault(-1) < 0 || contractToReset.IDStatoPreparazione.GetValueOrDefault(azioneAperta.IDStatoRichiesta) == azioneChiusa.IDStatoRichiesta)
            {
                //preparazione inesistente o chiusa con successo
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_RESETPREPARE_RESETNOTADMITTED);
            }


        }
    }
}
