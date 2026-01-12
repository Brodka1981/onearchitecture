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
    public class OPCommercialContractFromSAPSetRetryExecution : OperationBase<DTO.CommercialContractFromSAPSetRetryExecutionRequest,bool, CommercialContract.SysIntConnector.CommercialContractFromSAPSetRetryExecutionValidator>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPCommercialContractFromSAPSetRetryExecution(DTO.CommercialContractFromSAPSetRetryExecutionRequest parameter) : base(parameter) { }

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
                    SAPHelpers SAPHelpers = new SAPHelpers();
                    CommercialContractSAPStatiRichieste richiestaFallita = SAPHelpers.GetStatoRichiestaFallita();
                    CommercialContractSAPStatiRichieste richiestaAperta = SAPHelpers.GetStatoRichiestaAperta();

                    bool isResetOK = false;
                    isResetOK = AzzeraTentativiUltimaEsecuzione(richiesta);
                    if (!isResetOK)
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_SETRETRYEXECUTION_EXCEPTION);

                    result = SetStatoRichiestaAperta(richiesta, richiestaAperta);

                    if (Parameter.IsReset)
                    {
                        result = ResetLastExecutionStatus(richiesta);
                    }

                    if (!result)
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_SETRETRYEXECUTION_EXCEPTION);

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
        private bool AzzeraTentativiUltimaEsecuzione(ReadModel.CommContractSAPRichiesteData richiesta)
        {
            bool result = false;
            int idSequenza = richiesta.IDSequenza.GetValueOrDefault(0);
            int eseguita = 0;
            int numeroTentativi = 0;
            try
            {            
                technoCommModelInterface.UpdateCommContractsSAPSequenzaEsecuzione(richiesta.IDRichiesta, idSequenza, eseguita, numeroTentativi);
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

        private bool ResetLastExecutionStatus(ReadModel.CommContractSAPRichiesteData richiesta)
        {
            bool result = false;
            try
            {
                technoCommModelInterface.ResetExecutionStatus(richiesta.IDRichiesta);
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

        private bool SetStatoRichiestaAperta(ReadModel.CommContractSAPRichiesteData richiesta, CommercialContractSAPStatiRichieste richiestaAperta)
        {
            bool result = false;
            try
            {
                technoCommModelInterface.UpdateCommContractsSAPRichieste(idRichiesta: richiesta.IDRichiesta, idStatoRichiesta: richiestaAperta.IDStatoRichiesta);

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
