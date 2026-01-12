using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.DELIVERY.Office365;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace Aruba.Workflow.Office365
{
    public class QuadraureOffice365ArubaService
    {
        DELIVERY_ReadModelInterface deliveryReadModel;
        CUST_ReadModelInterface custReadModelInterface;
        TECHNO_CUST_ReadModelInterface technoCustRM;
        public QuadraureOffice365ArubaService(DELIVERY_ReadModelInterface deliveryReadModel, TECHNO_CUST_ReadModelInterface technoCustRM, CUST_ReadModelInterface custReadModelInterface)
        {
            this.deliveryReadModel = deliveryReadModel;
            this.technoCustRM = technoCustRM;
            this.custReadModelInterface = custReadModelInterface;
        }
        public List<QuadraturaEstrazioneDatiAruba> ExtractArubaOffice365(out List<Exception> exceptions)
        {
            exceptions = new List<Exception>();
            List<Exception> exceptionsLocal = new List<Exception>();  
            List<QuadraturaEstrazioneDatiAruba> estrazioni = new List<QuadraturaEstrazioneDatiAruba>();
            Exception ex;

            //Prendo le quadrature e se ho exception ritorno una lista vuota
            var estrazioniOffice = deliveryReadModel.GetOffice365ForQuadratura( ex : out ex);
            if (ex != null) 
            {
                exceptionsLocal.Add(ex);
                return new List<QuadraturaEstrazioneDatiAruba>();
            }

            //Prendo tutte le estrazioni in modo parallelo
            Task.Run(() => Parallel.ForEach(estrazioniOffice, new ParallelOptions { MaxDegreeOfParallelism = 20 } , s =>
            {
                Exception exception = new Exception();
                var estrazione = GetOffice365ForQuadratura(s, exception: out exception);
                exceptionsLocal.Add(exception);
                estrazioni.Add(estrazione);
            })).Wait();

            //Prendo le eccezzioni locali e le porto al parametro di out
            exceptions = exceptionsLocal;

            return estrazioni;
        }
        private QuadraturaEstrazioneDatiAruba GetOffice365ForQuadratura(GetOffice365ForQuadratura estrazioneOfficeSQL, out Exception exception)
        {
            exception = new Exception();
            QuadraturaEstrazioneDatiAruba estrazione = new QuadraturaEstrazioneDatiAruba();
            try
            {
                estrazione.TenantId = estrazioneOfficeSQL.TenantId;
                estrazione.IdSottoscrizione = estrazioneOfficeSQL.IdSottoscrizione;
                estrazione.PacchettoAcquistato = estrazioneOfficeSQL.PacchettoAcquistato;
                estrazione.DataAttivazione = estrazioneOfficeSQL.DataAttivazione;
                estrazione.DataScadenza = estrazioneOfficeSQL.DataScadenza;
                estrazione.DominioPrimario = estrazioneOfficeSQL.DominioPrimario;
                estrazione.IdUtenteAmministratore = estrazioneOfficeSQL.IdUtenteAmministratore;
                estrazione.NumeroLicenzeAcquistate = estrazioneOfficeSQL.NumeroLicenzeAcquistate;
                estrazione.StatoSottoscrizione = estrazioneOfficeSQL.StatoSottoscrizione;
                estrazione.UsernameAruba = estrazioneOfficeSQL.UsernameAruba;
                int loginId = estrazioneOfficeSQL.LoginID;
                int? idAnagrafica = technoCustRM.GetAnagraficaIDByLoginId(loginId);
                var anagraphicData = custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(Convert.ToInt32(idAnagrafica));
                estrazione.IdAnagrafica = idAnagrafica.ToString();
                if (anagraphicData != null)
                {
                    estrazione.Nome = anagraphicData.Anagrafica.Nome;
                    estrazione.Cognome = anagraphicData.DatiAggiuntivi.Cognome;
                    estrazione.CognomeRS = anagraphicData.Anagrafica.CognomeRs;
                    estrazione.DominioMnemonico = null;
                    estrazione.RagioneSociale = anagraphicData.Anagrafica.CognomeRs;
                }

            }
            catch (Exception ex)
            {
                estrazione.exception = ex;
                exception = new Exception($"Errore in estrazione dati Aruba TenantId: {estrazione.TenantId}", ex);
            }
            return estrazione;
        }
    }
}
