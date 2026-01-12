using System;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
//using Aruba.Workflow.Operator.CommercialContract.SysIntConnector;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Collections.Generic;
using Aruba.Business.ReadModel;
using System.Configuration;
using System.Transactions;

namespace Aruba.Workflow.Operator
{
    public class OPCommercialContractFromSAPDeleteRequest : OperationBase<DTO.CommercialContractFromSAPDeleteRequest,bool, CommercialContract.SysIntConnector.CommercialContractFromSAPDeleteRequestValidator>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPCommercialContractFromSAPDeleteRequest(DTO.CommercialContractFromSAPDeleteRequest parameter) : base(parameter) { }

        private TECHNO_COMM_ReadModelInterface readModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        public override void Run()
        {
            bool result = false;
            int transactionTimeout = ConfigurationManager.AppSettings["CommercialContractFromSAPTransactionTimeoutSec"].ToInt(60);
            int IDRichiesta = Parameter.IDRichiesta;
            readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface (UserContext);

            try
            {
                using (var transaction = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(transactionTimeout)))
                {

                    List<ReadModel.CommContractSAPRichiesteData> richieste = readModelInterface.GetCommercialContractSAPRichieste(idRichiesta: IDRichiesta);

                    if (richieste == null || richieste.Count <= 0)
                    {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SETRETRYEXECUTION_REQUESTNOTEXIST);
                    }

                    ReadModel.CommContractSAPRichiesteData richiesta = richieste[0];
                    if (richiesta.IDSequenza.GetValueOrDefault(-1) < 0)
                    {
                        //sequenza inesistente
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_SEQUENZAESECUZIONE);
                    }
                    
                    result = DeleteRichiestaById(richiesta);
                    if (!result)
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_DELETE_REQUESTSAP_EXCEPTION);

                    transaction.Complete();
                }  
                    Result = result;
                
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_SETRETRYEXECUTION_EXCEPTION, e))
                {
                    SystemException = e
                };
            }
      
        }
        private bool DeleteRichiestaById(ReadModel.CommContractSAPRichiesteData richiesta)
        {
            bool result;
            int idSequenza = richiesta.IDSequenza.GetValueOrDefault(0);
            
            try
            {            
                technoCommModelInterface.DeleteRichiestaSAP(richiesta.IDRichiesta);
                result = true;
            }
            catch (WorkflowOperationException)
            {
                result = false;
                throw;
            }
            catch (Exception e)
            {
                result = false;
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_SETRETRYEXECUTION_EXCEPTION, e))
                {
                    SystemException = e
                };
            }
            
            return result;
        }
     
        public override void Reverse()
        {

        }
    }
}
