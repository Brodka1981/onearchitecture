using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Model
{
    public class TECHNO_PLESK_ModelInterface : ModelInterfaceBase
    {
        ArubaTechnorailDAL dal = new ArubaTechnorailDAL();
        private System.Data.Entity.DbContextTransaction _technorailTransaction;

        public TECHNO_PLESK_ModelInterface(UserContext userContext) : base(userContext)
        {
        }

        public void BeginTransaction()
        {
            _technorailTransaction = dal.ArubaTechnorailContext.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
        }

        public void RollbackTransaction()
        {
            if (_technorailTransaction != null)
            {
                _technorailTransaction.Rollback();
                _technorailTransaction.Dispose();
                _technorailTransaction = null;
            }
        }

        public void CommitTransaction()
        {
            if (_technorailTransaction != null)
            {
                _technorailTransaction.Commit();
                _technorailTransaction.Dispose();
                _technorailTransaction = null;
            }
        }

        public void AddMsg(string msg)
        {
            dal.ArubaTechnorailContext.USP_PleskLicenses_Temp_Insert_Msg(msg);
        }

        public int AddProcessPlesk(CreaProcessoPlesk creaProcessoPlesk)
        {
            var idCreatePleskLicense = new ObjectParameter("IdCreatePleskLicense", typeof(int));
            var ret = new ObjectParameter("Return", typeof(int));
            var err = new ObjectParameter("DescErrore", typeof(string));

            dal.ArubaTechnorailContext.USP_PleskLicenses_CreaProcessoPlesk(
                creaProcessoPlesk.IdMetodoPlesk,
                creaProcessoPlesk.ServizioChiamante,
                creaProcessoPlesk.ProcessBrokerRequest,
                creaProcessoPlesk.IdLicenzaPlesk,
                idCreatePleskLicense,
                ret,
                err
                );

            return (int)idCreatePleskLicense.Value;
        }
       
        public TransationResult AddPleskPhase(PleskPhaseProces pleskPhaseProces)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_PleskLicenses_InsertFase(pleskPhaseProces.IDPleskLicense, pleskPhaseProces.NumeroFase, pleskPhaseProces.ModelBrokerRequest, returnValue, descErrore);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }
        
       
        public void UpdateProcessoLicenzePlesk(int idPleskLicense, int idStatoProcesso, int idLicenza)
        {
            dal.ArubaTechnorailContext.USP_PleskLicenses_UpdateProcessoLicenzePlesk(idPleskLicense, idLicenza, idStatoProcesso);
        }
       
        public TransationResult InserisciLicenze(int? iDTipoLicenza, string codiceLicenza, DateTime? dataInizioLicenza, DateTime? dataScadenzaLicenza, int? iDLicenzaMadre, string codiceAttivazione)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_PleskLicenses_Licenze_InserisciLicenze(iDTipoLicenza, codiceLicenza, dataInizioLicenza, dataScadenzaLicenza, iDLicenzaMadre, codiceAttivazione,  descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }
        public TransationResult AggiornaLicenza(int? iDLicenza, int? iDTipoLicenza, string codiceLicenza, DateTime? dataInizioLicenza, DateTime? dataScadenzaLicenza, int? iDLicenzaMadre, string codiceAttivazione)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_PleskLicenses_Licenze_AggiornaLicenza(iDLicenza, iDTipoLicenza, codiceLicenza, dataInizioLicenza, dataScadenzaLicenza, iDLicenzaMadre, codiceAttivazione, descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }
        public TransationResult InserisciStoricoOperazioniLicenza(int? iDLicenza,string descrizioneOperazione,string operatore,string esitoOperazione, string descrizioneErrore)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_Licenze_InserisciStoricoOperazioniLicenza(iDLicenza, descrizioneOperazione, operatore, esitoOperazione, descrizioneErrore, descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult AggiornaDataCessazioneLicenza(int? iDLicenza, DateTime? dataCessazioneLicenza=null)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_PleskLicenses_Licenze_AggiornaDataCessazioneLicenza(iDLicenza, dataCessazioneLicenza, descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }
        public TransationResult RevocaLicenza(int? idLicenza, string operatore,  string nameTabService, int? serviceID=null,DateTime? DataRevoca = null)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_PleskLicenses_Licenze_RevocaLicenza(idLicenza, nameTabService,serviceID,DataRevoca, operatore, descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }
        public TransationResult RemoveFromServerScheda(int idServer)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_PleskLicenses_Licenze_RemoveFromServerScheda(idServer, descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult UpdatePhasePleskLicense(int idPleskLicense, int phaseNumeber, string modelBrokerRequest, int done, int numberOperations, string processingMessage)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_PleskLicenses_UpdateFase(idPleskLicense, phaseNumeber, modelBrokerRequest, done, numberOperations, processingMessage, descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult AssignLicense(int idLicenza, int serviceID, string nameTabService, string assignmentOperator, string assignedTo, string ipServer)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_Licenze_AssegnaLicenza_Multiazienda(idLicenza, serviceID, nameTabService, assignmentOperator, assignedTo, null, null, ipServer, descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult SetAttemptsStepsLicense(int idPleskLicense, int phaseNumeber, string processingMessage)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_PleskLicenses_SetTentativiStepsLicenze(idPleskLicense, phaseNumeber, processingMessage, returnValue, descErrore);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }
        public int InsertServerDedicatiRichieste(int? iDServizio, string tabServizio,int? iDPleskLicense, int? iDOrdine, bool? invioEMail, string emailCliente)
        {

            var result = new ObjectParameter("iDRichiesta", typeof(int));
            var resource = dal.ArubaTechnorailContext.USP_PleskLicenses_InsertServerDedicatiRichieste(iDServizio, tabServizio, iDPleskLicense, iDOrdine, invioEMail, emailCliente, result);

            return (int)result.Value;

        }
        public void UpdateServerDedicatiRichieste(int? iDRichiesta=null, int? iDServizio = null, string tabServizio=null, int? iDPleskLicense = null, int? iDOrdine = null, bool? invioEMail = null, string emailCliente = null, bool? statoRichiesta = null, string erroreRichiesta = null, bool? statoInvioEmail = null, string erroreInvioEmail = null)
        {
            
            dal.ArubaTechnorailContext.USP_PleskLicenses_UpdateServerDedicatiRichieste(iDRichiesta, iDServizio, tabServizio, iDPleskLicense, iDOrdine, invioEMail, emailCliente, statoRichiesta, erroreRichiesta, statoInvioEmail, erroreInvioEmail);
        }
        public int InsertComunicazioniLicenze(int? iDServizio=null, string tabServizio = null, int? iDLicenza = null, int? iDOrdine=null, string emailCliente=null, string languageISOCode=null, string serviceTypeCode=null, string notificationTypeCode=null, string oggetto=null, string contenuto=null, DateTime? dataInvioOnUtc=null, string uniqueContextCode=null)
        {

            var result = new ObjectParameter("iDComunicazione", typeof(int));
            var resource = dal.ArubaTechnorailContext.USP_PleskLicenses_InsertComunicazioniLicenze(iDServizio, tabServizio, iDLicenza, iDOrdine, emailCliente, languageISOCode, serviceTypeCode, notificationTypeCode, oggetto, contenuto, dataInvioOnUtc, uniqueContextCode, result);
            
            return (int)result.Value;

        }
        public void UpdateComunicazioniLicenze(int? iDComunicazione = null, int? iDServizio = null, string tabServizio = null, int? iDLicenza = null, int? iDOrdine = null, string emailCliente = null, string languageISOCode = null, string serviceTypeCode = null, string notificationTypeCode = null, string oggetto = null, string contenuto = null, DateTime? dataInvioOnUtc = null, bool? statoInvio=null, string erroreInvio=null, string uniqueContextCode=null)
        {
            dal.ArubaTechnorailContext.USP_PleskLicenses_UpdateComunicazioniLicenze(iDComunicazione, iDServizio, tabServizio, iDLicenza, iDOrdine, emailCliente, languageISOCode, serviceTypeCode, notificationTypeCode, oggetto, contenuto, dataInvioOnUtc, statoInvio, erroreInvio, uniqueContextCode);

        }
    }
}
