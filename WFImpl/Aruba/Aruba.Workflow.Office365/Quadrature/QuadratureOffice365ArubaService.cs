using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.DELIVERY.Office365;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace Aruba.Workflow.Office365
{
    public class QuadratureOffice365ArubaService
    {
        DELIVERY_ReadModelInterface deliveryReadModel;
        CUST_ReadModelInterface custReadModelInterface;
        TECHNO_CUST_ReadModelInterface technoCustRM;
        public QuadratureOffice365ArubaService(DELIVERY_ReadModelInterface deliveryReadModel, TECHNO_CUST_ReadModelInterface technoCustRM, CUST_ReadModelInterface custReadModelInterface)
        {
            this.deliveryReadModel = deliveryReadModel;
            this.technoCustRM = technoCustRM;
            this.custReadModelInterface = custReadModelInterface;
        }
        public ConcurrentBag<QuadraturaEstrazioneDatiAruba> ExtractArubaOffice365(out ConcurrentBag<Exception> exceptions)
        {
            exceptions = new ConcurrentBag<Exception>();
            ConcurrentBag<Exception> exceptionsLocal = new ConcurrentBag<Exception>();
            ConcurrentBag<QuadraturaEstrazioneDatiAruba> estrazioni = new ConcurrentBag<QuadraturaEstrazioneDatiAruba>();
            Exception ex;

            //Prendo le quadrature e se ho exception ritorno una lista vuota
            var estrazioniOffice = deliveryReadModel.GetOffice365ForQuadratura(ex: out ex);
            if (ex != null)
            {
                exceptionsLocal.Add(ex);
                return new ConcurrentBag<QuadraturaEstrazioneDatiAruba>();
            }

            //Prendo tutte le estrazioni in modo parallelo
            foreach (var item in estrazioniOffice)
            {
                Exception exception = null;
                var estrazione = GetOffice365ForQuadratura(item, exception: out exception);
                if (exception != null)
                    exceptionsLocal.Add(exception);
                estrazioni.Add(estrazione);
            }


            //Prendo le eccezzioni locali e le porto al parametro di out
            exceptions = exceptionsLocal;

            return estrazioni;
        }
        private QuadraturaEstrazioneDatiAruba GetOffice365ForQuadratura(GetOffice365ForQuadratura estrazioneOfficeSQL, out Exception exception)
        {
            exception = null;
            QuadraturaEstrazioneDatiAruba estrazione = new QuadraturaEstrazioneDatiAruba();
            try
            {
                estrazione.TenantId = estrazioneOfficeSQL.TenantId?.Replace(" ", "").ToLower()?.Trim();
                estrazione.IdSottoscrizione = estrazioneOfficeSQL.IdSottoscrizione?.Replace(" ", "").ToLower()?.Trim();
                estrazione.PacchettoAcquistato = estrazioneOfficeSQL.PacchettoAcquistato?.Replace(" ", "").Replace("_", "").ToLower()?.Trim();
                estrazione.DataAttivazione = estrazioneOfficeSQL.DataAttivazione;
                estrazione.DataScadenza = estrazioneOfficeSQL.DataScadenza;
                estrazione.DominioPrimario = estrazioneOfficeSQL.DominioPrimario?.Trim();
                estrazione.IdUtenteAmministratore = estrazioneOfficeSQL.IdUtenteAmministratore?.Replace(" ", "").ToLower().Trim();
                estrazione.NumeroLicenzeAcquistate = estrazioneOfficeSQL.NumeroLicenzeAcquistate;
                estrazione.StatoSottoscrizione = estrazioneOfficeSQL.StatoSottoscrizione?.Trim(); ;
                estrazione.UsernameAruba = estrazioneOfficeSQL.UsernameAruba?.Trim();;
                estrazione.ServiceStatusID = estrazioneOfficeSQL.ServiceStatusID;
                estrazione.DominioCliente = estrazioneOfficeSQL.DominioCliente; //TODO REPLACE WITH Office365Services.PrimaryDomainName
                estrazione.RinnovoAutomatico = estrazioneOfficeSQL.RinnovoAutomatico;
                estrazione.DurataRinnovoAutomatico = estrazioneOfficeSQL.DurataRinnovoAutomatico;

                if (estrazioneOfficeSQL.LoginID == null)
                    throw new Exception($"Non presente loginId");
                int loginId = Convert.ToInt32(estrazioneOfficeSQL.LoginID);
                int? idAnagrafica = technoCustRM.GetAnagraficaIDByLoginId(loginId);
                if (idAnagrafica == null)
                    throw new Exception($"Non presente un IdAnagrafica con LoginId {loginId}");
                var anagraphicData = custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(Convert.ToInt32(idAnagrafica));
                estrazione.IdAnagrafica = idAnagrafica.ToString();
                if (anagraphicData != null)
                {
                    bool doesntHasRagioneSociale = anagraphicData.Anagrafica.IDTipoUtenteAnagrafica == (int)Aruba.Business.DTO.Enums.SubjectLegalType.Individual || anagraphicData.Anagrafica.IDTipoUtenteAnagrafica == (int)Aruba.Business.DTO.Enums.SubjectLegalType.Freelance;
                    estrazione.Nome = anagraphicData.Anagrafica.Nome;
                    estrazione.RagioneSociale = doesntHasRagioneSociale && anagraphicData.Anagrafica.IDTipoUtenteAnagrafica != null ? "" : anagraphicData.Anagrafica.CognomeRs;
                    estrazione.CognomeRS = anagraphicData.Anagrafica.CognomeRs?.Trim();
                    if (anagraphicData.DatiAggiuntivi != null && anagraphicData.DatiAggiuntivi.Cognome != null)
                        estrazione.Cognome = anagraphicData.DatiAggiuntivi.Cognome?.Trim();
                    if (doesntHasRagioneSociale)
                        estrazione.Cognome = anagraphicData.Anagrafica.CognomeRs?.Trim();
                }
                else
                    throw new Exception($"Non presente un Anagrafica con Id {idAnagrafica}");

            }
            catch (Exception ex)
            {
                estrazione.exception = ex;
                exception = new Exception($"Errore in estrazione dati Aruba TenantId: {estrazione.TenantId} IdSottoscrizione: {estrazione.IdSottoscrizione} UsernameAruba: {estrazione.UsernameAruba} ", ex);
            }
            return estrazione;
        }
    }
}
