using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator.CommercialContract.SysIntConnector
{
    public class CommercialContractFromSAPDeleteRequestValidator : WorkflowOperationValidatorBase<DTO.CommercialContractFromSAPDeleteRequest>
    {
        public override void Validate(DTO.CommercialContractFromSAPDeleteRequest request)
        {
            var readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            List<ReadModel.CommContractSAPRichiesteData> richieste = readModelInterface.GetCommercialContractSAPRichieste(idRichiesta: request.IDRichiesta);
            if (richieste == null || richieste.Count <= 0)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SETRETRYEXECUTION_REQUESTNOTEXIST);
            }
            ReadModel.CommContractSAPRichiesteData richiesta = richieste[0];
            SAPHelpers SAPHelpers = new SAPHelpers();
            CommercialContractSAPStatiRichieste richiestaFallita = SAPHelpers.GetStatoRichiestaFallita();

            if (richiesta.NumeroTentativiRestanti<1 && richiesta.IDStatoRichiesta!=richiestaFallita.IDStatoRichiesta)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SETRETRYEXECUTION_RETRYNOTADMITTED);
            }
           
           
        }
    }
}
