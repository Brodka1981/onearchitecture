using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;
using CC = Aruba.Workflow.Operator.CommercialContract;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPCommercialContractInsertServiceItemToEvadeSAP : OperationBase<DTO.CommercialContractInsertServiceItemToEvadeSAPRequest, bool, NullWorkflowOperationValidator<DTO.CommercialContractInsertServiceItemToEvadeSAPRequest>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPCommercialContractInsertServiceItemToEvadeSAP(DTO.CommercialContractInsertServiceItemToEvadeSAPRequest parameter) : base(parameter) { }
        private static CC.SAPHelpers SAPHelpers = new CC.SAPHelpers();
        private TECHNO_COMM_ReadModelInterface readModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        public override void Reverse()
        {
        }
        public override void Run()
        {
            try
            {

                technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                /*
                 * leggo il contratto attuale 
                 * suddivido i serviceItem per tipo attività
                 * per ogni ServiceItem modificato o inserito 
                 * inserisco il valore nella tabella per l'evasione successiva
                 * 
                 */

                int modalita = Parameter.modalita;
                int contractId = Parameter.ContractId;
                int versionId = Parameter.ContractVersionId.GetValueOrDefault(0);
                string contractCode = Parameter.ContractCode;
                bool isActionDone = false;
                bool isPreviousActionDone = false;
                using (var transaction = new TransactionScope())
                {
                    ReadModel.CommercialContract contract = readModelInterface.GetCommercialContract(contractId);
                    DTO.ServicesActivity servicesActivity = SAPHelpers.SetServicesActivity(Parameter.modalita, Parameter.serviziContratto);

                    if (servicesActivity.serviceToInsert.Count > 0)
                    {
                        isActionDone = saveServiceItemToEvade(contract, servicesActivity.serviceToInsert);
                    }
                    else
                    {
                        isActionDone = true;
                    }
                    isPreviousActionDone = isActionDone;
                    
                    if (servicesActivity.serviceToUpdate.Count > 0 && isPreviousActionDone)
                    {
                        isActionDone = saveServiceItemToEvade(contract, servicesActivity.serviceToUpdate);

                    }
                    else
                    {
                        isActionDone = true;
                    }
                    isPreviousActionDone = isActionDone;


                    if (servicesActivity.serviceToDowngrade.Count > 0 && isPreviousActionDone) { 
                        isActionDone = saveServiceItemToEvade(contract, servicesActivity.serviceToDowngrade,true);
                    }
                    else
                    {
                        isActionDone = true;
                    }
                    isPreviousActionDone = isActionDone;
                    
                    transaction.Complete();
                }
                Result = true;
            }
            catch (Exception e)
            {
                Result = false;

                throw new WorkflowOperationException(CC.ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_DELETE_SUBENTRIPOSIZIONISAP_EXCEPTION, e))
                {
                    SystemException = e
                };
            }
        }

        private bool saveServiceItemToEvade(ReadModel.CommercialContract contract, List<DTO.ServizioContrattoDettaglio> serviceData, bool? isDowngrade=false)
        {

            bool result = false;
            try
            {
                int contractId = contract.ContractId;
                int versionId = contract.ContractVersionId.GetValueOrDefault(0);
                int previousVersion = versionId > 1 ? versionId - 1 : 1;
                List<ReadModel.CommercialContractService> servicesToInsert = new List<ReadModel.CommercialContractService>();

                if (isDowngrade.GetValueOrDefault(false))
                {
                    servicesToInsert = readModelInterface.GetCommercialContractServices(contractId, previousVersion);
                }
                else
                {
                    servicesToInsert = contract.ContractServices;
                }
                foreach (var service in serviceData)
                {
                    var contractService = servicesToInsert.FirstOrDefault(ser => ser.IdPosizioneSAP == service.posizioneSAP) ?? new ReadModel.CommercialContractService();
                    int serviceID = contractService.ServiceId;

                    foreach (var item in service.items)
                    {
                        int idPosizioneSAP = item.posizioneSAP;
                        int serviceItemID = (contractService.Items.FirstOrDefault(x => x.IdPosizioneSAP == item.posizioneSAP) ?? new ReadModel.CommercialContractServiceItem()).ServiceItemId;

                        technoCommModelInterface.InsertCommContractsSAPServiceItemToEvade(idContratto: contractId, idVersione: versionId, serviceID: serviceID, serviceItemID: serviceItemID, idPosizioneSAP: idPosizioneSAP);

                    }

                }
                result = true;
            }
            catch
            {

            }
            return result;
            
        }
    }
}
