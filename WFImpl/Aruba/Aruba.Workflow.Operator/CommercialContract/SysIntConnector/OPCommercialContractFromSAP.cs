using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPCommercialContractFromSAP : OperationBase<DTO.CommercialContractFromSAP_Request,ReadModel.CommercialContractFromSAP,NullWorkflowOperationValidator<DTO.CommercialContractFromSAP_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }
        public OPCommercialContractFromSAP(DTO.CommercialContractFromSAP_Request parameter):base(parameter){}
        private readonly SAPHelpers SAPHelpers = new SAPHelpers();
        public override void Run()
        {
            DTO.CommercialContractFromSAP_Request richiesta = Parameter;
            var modelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            var readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var validationResult = new List<ReadModel.CommercialContractSAPValidationResult>();

            try
            {
                string ParametriRichiesta = JsonSerializer.ObjectToString<DTO.CommercialContractFromSAP_Request>(richiesta);
                CommercialContractFromSAPModalita metodoSAP = SAPHelpers.GetModalitaSAP(richiesta.modalita, ParametriRichiesta);
                int metodo = (int)metodoSAP;
                
                var operazioni = readModelInterface.GetCommercialContractSAPOperazioni(codiceOperazione: (int)metodo);
                //if (operazioni.Count > 0)
                //{
                    metodo= operazioni.FirstOrDefault().IDOperazione;
                //}
                //else
                //{   
                //   throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_OPERAZIONE_NOT_EXIST);
                //}
               
                richiesta.modalita = metodo;
                /* recupero il numero di versione quando possibile */
                int? idVersione = null;
                var iDRichiesta = modelInterface.InsertCommContractsSAPRichieste(richiesta, ParametriRichiesta, idVersione);
                Result = new ReadModel.CommercialContractFromSAP
                {
                    xCorrelationId=Parameter.xCorrelationId,
                    idRichiesta = iDRichiesta,
                    validationResult = validationResult
                };
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            { 
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_INSERTCOMMCONTRACTSAPRICHIESTE_FAILED, e))
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {

        }
    }
}
