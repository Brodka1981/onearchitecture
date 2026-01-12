using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class QuadraturaOffice365
    {
        public QuadraturaOffice365() { }

        public QuadraturaOffice365(QuadraturaEstrazioneDatiOffice365 estrazioneMS365, QuadraturaEstrazioneDatiAruba arubaEstrazione)
        {
            if (estrazioneMS365 == null) { nonpresente365 = true; estrazioneMS365 = new QuadraturaEstrazioneDatiOffice365(); }
            if (arubaEstrazione == null) { nonpresenteAruba = true; arubaEstrazione = new QuadraturaEstrazioneDatiAruba(); }
            int numeroOreDiscrepanzaDateQuadratura;
            int.TryParse(ConfigurationManager.AppSettings["numeroOreDiscrepanzaDateQuadratura"], out numeroOreDiscrepanzaDateQuadratura);
            if (numeroOreDiscrepanzaDateQuadratura == 0)
                numeroOreDiscrepanzaDateQuadratura = 8; //Default 8

            //Dati controllo
            ignoraDiscrepanze = arubaEstrazione.IgnoraDiscrepanze;

            //Eccezzione in fase di estrazione
            exception365 = estrazioneMS365.exception;
            exceptionAruba = arubaEstrazione.exception;

            // Dati Utente
            IdAnagrafica.Value = arubaEstrazione.IdAnagrafica;
            UsernameAruba.Value = arubaEstrazione.UsernameAruba;
            Nome.Value = arubaEstrazione.Nome;
            Cognome.Value = arubaEstrazione.Cognome;
            RagioneSociale.Value = arubaEstrazione.RagioneSociale;
            NomeClienteMS365.Value = estrazioneMS365.NomeCliente;
            NomeClienteAruba.Value = String.IsNullOrWhiteSpace(arubaEstrazione.CognomeRS) ? string.Format("{0} {1}", arubaEstrazione.Nome, arubaEstrazione.CognomeRS).ToUpper() : arubaEstrazione.CognomeRS;
            NomeClienteAruba.Value = string.IsNullOrEmpty(NomeClienteAruba.Value) || NomeClienteAruba.Value.Length <= 64 ? NomeClienteAruba.Value : $"{NomeClienteAruba.Value.Substring(0, 61)}..";

            // Dati di controllo
            IdTenantAruba.Value = arubaEstrazione.TenantId;
            IdTenantMS365.Value = estrazioneMS365.TenantId;
            SubscriptionIdAruba.Value = arubaEstrazione.IdSottoscrizione;
            SubscriptionIdMS365.Value = estrazioneMS365.IdSottoscrizione;
            IdUtenteAmministratoreAruba.Value = "-"; //arubaEstrazione.IdUtenteAmministratore;
            IdUtenteAmministratore365.Value = "-"; //estrazioneMS365.IdAmministratore;

            //Dati relativi al pacchetto acquistato (sottoscrizione)
            StatoServizioAruba.Value = arubaEstrazione.StatoSottoscrizione;
            StatoServizioMS365.Value = estrazioneMS365.StatoSottoscrizione;
            PacchettoAcquistatoAruba.Value = arubaEstrazione.PacchettoAcquistato;
            PacchettoAcquistatoMS365.Value = estrazioneMS365.PacchettoAcquistato;
            NumeroLicenzeAruba.Value = arubaEstrazione.NumeroLicenzeAcquistate;
            NumeroLicenzeMS365.Value = estrazioneMS365.NumeroLicenzeAcquistate;
            DataAttivazioneAruba.Value = arubaEstrazione.DataAttivazione;
            DataAttivazioneMS365.Value = estrazioneMS365.DataAttivazione;
            DataScadenzaAruba.Value = arubaEstrazione.DataScadenza;
            DataScadenzaMS365.Value = estrazioneMS365.DataScadenza;
            DominioPrimarioAruba.Value = arubaEstrazione.DominioPrimario;
            DominioPrimarioMS365.Value = estrazioneMS365.DominioPrimario;
            DominioClienteAruba.Value = arubaEstrazione.DominioCliente;
            DominioClienteMS365.Value = estrazioneMS365.DominioCliente;
            RinnovoAutomaticoAruba.Value = arubaEstrazione.RinnovoAutomatico;
            RinnovoAutomaticoMS365.Value = estrazioneMS365.RinnovoAutomatico;
            DurataRinnovoAutomaticoAruba.Value = arubaEstrazione.DurataRinnovoAutomatico;
            DurataTermineMS365.Value = estrazioneMS365.DurataTermine;
            FrequenzaFatturazioneMS365.Value = estrazioneMS365.FrequenzaFatturazione;

            //Discrepanze
            if (arubaEstrazione.IgnoraDiscrepanze == false)
            {
                RagioneSociale.HasDiscrepanza = String.IsNullOrEmpty(arubaEstrazione.RagioneSociale) ? false : !String.Equals(arubaEstrazione.CognomeRS?.Trim()?.ToLower(), estrazioneMS365.NomeCliente?.Trim()?.ToLower());
                NomeClienteMS365.HasDiscrepanza = !String.Equals(NomeClienteAruba.Value?.Trim()?.ToLower(), NomeClienteMS365.Value?.Trim()?.ToLower());
                NomeClienteAruba.HasDiscrepanza = !String.Equals(NomeClienteAruba.Value?.Trim()?.ToLower(), NomeClienteMS365.Value?.Trim()?.ToLower());
                IdTenantAruba.HasDiscrepanza = !String.Equals(arubaEstrazione.TenantId?.Trim()?.ToLower(), estrazioneMS365.TenantId?.Trim()?.ToLower());
                IdTenantMS365.HasDiscrepanza = !String.Equals(arubaEstrazione.TenantId?.Trim()?.ToLower(), estrazioneMS365.TenantId?.Trim()?.ToLower());
                SubscriptionIdAruba.HasDiscrepanza = !String.Equals(arubaEstrazione.IdSottoscrizione?.Trim()?.ToLower(), estrazioneMS365.IdSottoscrizione?.Trim()?.ToLower());
                SubscriptionIdMS365.HasDiscrepanza = !String.Equals(arubaEstrazione.IdSottoscrizione?.Trim()?.ToLower(), estrazioneMS365.IdSottoscrizione?.Trim()?.ToLower());
                IdUtenteAmministratoreAruba.HasDiscrepanza = false; //!String.Equals(arubaEstrazione.IdUtenteAmministratore, estrazioneMS365.IdAmministratore);
                IdUtenteAmministratore365.HasDiscrepanza = false; //!String.Equals(arubaEstrazione.IdUtenteAmministratore, estrazioneMS365.IdAmministratore);
                StatoServizioAruba.HasDiscrepanza = !String.Equals(arubaEstrazione.StatoSottoscrizione?.Trim()?.ToLower(), estrazioneMS365.StatoSottoscrizione?.Trim()?.ToLower());
                StatoServizioMS365.HasDiscrepanza = !String.Equals(arubaEstrazione.StatoSottoscrizione?.Trim()?.ToLower(), estrazioneMS365.StatoSottoscrizione?.Trim()?.ToLower());
                PacchettoAcquistatoAruba.HasDiscrepanza = !String.Equals(arubaEstrazione.PacchettoAcquistato?.Replace(" ", "")?.ToLower(), estrazioneMS365.PacchettoAcquistato?.Trim()?.ToLower());
                PacchettoAcquistatoMS365.HasDiscrepanza = !String.Equals(arubaEstrazione.PacchettoAcquistato?.Replace(" ", "")?.ToLower(), estrazioneMS365.PacchettoAcquistato?.Trim()?.ToLower());
                NumeroLicenzeAruba.HasDiscrepanza = arubaEstrazione.NumeroLicenzeAcquistate != estrazioneMS365.NumeroLicenzeAcquistate;
                NumeroLicenzeMS365.HasDiscrepanza = arubaEstrazione.NumeroLicenzeAcquistate != estrazioneMS365.NumeroLicenzeAcquistate;
                //DataAttivazioneAruba.HasDiscrepanza = !arubaEstrazione.DataAttivazione.HasValue || !estrazioneMS365.DataAttivazione.HasValue || System.Math.Abs((arubaEstrazione.DataAttivazione.Value - estrazioneMS365.DataAttivazione.Value).TotalHours) > numeroOreDiscrepanzaDateQuadratura;
                //DataAttivazioneMS365.HasDiscrepanza = !arubaEstrazione.DataAttivazione.HasValue || !estrazioneMS365.DataAttivazione.HasValue || System.Math.Abs((arubaEstrazione.DataAttivazione.Value - estrazioneMS365.DataAttivazione.Value).TotalHours) > numeroOreDiscrepanzaDateQuadratura;
                DominioPrimarioAruba.HasDiscrepanza = !String.Equals(arubaEstrazione.DominioPrimario?.Trim()?.ToLower(), estrazioneMS365.DominioPrimario?.Trim()?.ToLower());
                DominioPrimarioMS365.HasDiscrepanza = !String.Equals(arubaEstrazione.DominioPrimario?.Trim()?.ToLower(), estrazioneMS365.DominioPrimario?.Trim()?.ToLower());
                //DominioClienteAruba.HasDiscrepanza = arubaEstrazione.StatoSottoscrizione == "Active" && !String.Equals(arubaEstrazione.DominioCliente?.Trim()?.ToLower(), estrazioneMS365.DominioCliente?.Trim()?.ToLower());
                //DominioClienteMS365.HasDiscrepanza = arubaEstrazione.StatoSottoscrizione == "Active" && !String.Equals(arubaEstrazione.DominioCliente?.Trim()?.ToLower(), estrazioneMS365.DominioCliente?.Trim()?.ToLower());
                //RinnovoAutomaticoAruba.HasDiscrepanza = !String.Equals(arubaEstrazione.RinnovoAutomatico, estrazioneMS365.RinnovoAutomatico);
                
            }
        }
        public bool HasDiscrepanze
        {
            get
            {
                var properties = this.GetType().GetProperties();

                foreach (var property in properties)
                {
                    if (property.PropertyType.GetProperties().Any(p => p.Name == "HasDiscrepanza"))
                    {
                        var hasDiscrepanzaValue = property.GetValue(this) as dynamic;

                        if (hasDiscrepanzaValue?.HasDiscrepanza == true)
                        {
                            return true;
                        }
                    }
                }

                return false;
            }
        }

        public int NumDiscreapanze
        {
            get
            {
                int numDiscrepanze = 0;
                var properties = this.GetType().GetProperties();

                foreach (var property in properties)
                {
                    if (property.PropertyType.GetProperties().Any(p => p.Name == "HasDiscrepanza"))
                    {
                        var hasDiscrepanzaValue = property.GetValue(this) as dynamic;

                        if (hasDiscrepanzaValue?.HasDiscrepanza == true)
                        {
                            numDiscrepanze++;
                        }
                    }
                }

                return numDiscrepanze;
            }
        }

        //Dati Controllo
        public bool nonpresente365 { get; set; } = false;
        public bool nonpresenteAruba { get; set; } = false;
        public bool ignoraDiscrepanze { get; set; } = false;

        //Dati Utente
        public Exception exception365 { get; set; } = null;
        public Exception exceptionAruba { get; set; } = null;
        public Quadratura<string> IdAnagrafica { get; set; } = new Quadratura<string>();
        public Quadratura<string> UsernameAruba { get; set; } = new Quadratura<string>();
        public Quadratura<string> Nome { get; set; } = new Quadratura<string>();
        public Quadratura<string> Cognome { get; set; } = new Quadratura<string>();
        public Quadratura<string> RagioneSociale { get; set; } = new Quadratura<string>();

        //Dati Discrepanze
        public Quadratura<string> IdTenantAruba { get; set; } = new Quadratura<string>();
        public Quadratura<string> IdTenantMS365 { get; set; } = new Quadratura<string>();
        public Quadratura<string> SubscriptionIdAruba { get; set; } = new Quadratura<string>();
        public Quadratura<string> SubscriptionIdMS365 { get; set; } = new Quadratura<string>();
        public Quadratura<string> IdUtenteAmministratoreAruba { get; set; } = new Quadratura<string>();
        public Quadratura<string> IdUtenteAmministratore365 { get; set; } = new Quadratura<string>();
        public Quadratura<string> StatoServizioAruba { get; set; } = new Quadratura<string>();
        public Quadratura<string> StatoServizioMS365 { get; set; } = new Quadratura<string>();
        public Quadratura<string> PacchettoAcquistatoAruba { get; set; } = new Quadratura<string>();
        public Quadratura<string> PacchettoAcquistatoMS365 { get; set; } = new Quadratura<string>();
        public Quadratura<int?> NumeroLicenzeAruba { get; set; } = new Quadratura<int?>();
        public Quadratura<int?> NumeroLicenzeMS365 { get; set; } = new Quadratura<int?>();
        public Quadratura<DateTime?> DataAttivazioneAruba { get; set; } = new Quadratura<DateTime?>();
        public Quadratura<DateTime?> DataAttivazioneMS365 { get; set; } = new Quadratura<DateTime?>();
        public Quadratura<DateTime?> DataScadenzaAruba { get; set; } = new Quadratura<DateTime?>();
        public Quadratura<DateTime?> DataScadenzaMS365 { get; set; } = new Quadratura<DateTime?>();
        public Quadratura<string> DominioPrimarioAruba { get; set; } = new Quadratura<string>();
        public Quadratura<string> DominioPrimarioMS365 { get; set; } = new Quadratura<string>(); //.onmicrosoft.com
        public Quadratura<string> DominioClienteAruba { get; set; } = new Quadratura<string>(); //(es.nomeazienda.MS365aruba.it)
        public Quadratura<string> DominioClienteMS365 { get; set; } = new Quadratura<string>(); //(es.nomeazienda.MS365aruba.it)
        public Quadratura<string> NomeClienteAruba { get; set; } = new Quadratura<string>();
        public Quadratura<string> NomeClienteMS365 { get; set; } = new Quadratura<string>();     //(inteso come nome/cognome/ragione sociale)
        //--- news
        public Quadratura<bool?> RinnovoAutomaticoMS365 { get; set; } = new Quadratura<bool?>();     //Rinnovo Automatico Sottoscrizione
        public Quadratura<bool?> RinnovoAutomaticoAruba { get; set; } = new Quadratura<bool?>();     //Rinnovo Automatico Sottoscrizione
        public Quadratura<string> DurataTermineMS365 { get; set; } = new Quadratura<string>();     //termDuration in sottoscrizione 
        public Quadratura<int?> DurataRinnovoAutomaticoAruba { get; set; } = new Quadratura<int?>();     //
        public Quadratura<string> FrequenzaFatturazioneMS365 { get; set; } = new Quadratura<string>(); //billingCycle
    }
    public class Quadratura<T>
    {
        public T Value { get; set; }
        public bool HasDiscrepanza { get; set; } = false;
    }
    public class QuadraturaEstrazioneDatiOffice365
    {
        public string customerID { get; set; }
        public Exception exception { get; set; } = null;
        public string TenantId { get; set; }
        public string DominioPrimario { get; set; }
        public string NomeCliente { get; set; }
        public string IdAmministratore { get; set; }
        public string DominioCliente { get; set; }
        public string IdSottoscrizione { get; set; }
        public string StatoSottoscrizione { get; set; }
        public string PacchettoAcquistato { get; set; }
        public int? NumeroLicenzeAcquistate { get; set; }
        public DateTime? DataAttivazione { get; set; }
        public DateTime? DataScadenza { get; set; }
        public bool? RinnovoAutomatico { get; set; }
        public string DurataTermine { get; set; }
        public string FrequenzaFatturazione { get; set; }
    }

    public class QuadraturaEstrazioneDatiAruba
    {
        public Exception exception { get; set; } = null;
        public string CognomeRS { get; set; }
        public string IdAnagrafica { get; set; }
        public string UsernameAruba { get; set; }
        public string Nome { get; set; }
        public string Cognome { get; set; }
        public string RagioneSociale { get; set; }
        public string TenantId { get; set; }
        public string DominioPrimario { get; set; }
        public string IdUtenteAmministratore { get; set; }
        public string DominioCliente { get; set; }
        public string IdSottoscrizione { get; set; }
        public string StatoSottoscrizione { get; set; }
        public string PacchettoAcquistato { get; set; }
        public int? NumeroLicenzeAcquistate { get; set; }
        public DateTime? DataAttivazione { get; set; }
        public DateTime? DataScadenza { get; set; }
        public Office365Statuses? ServiceStatusID { get; set; }
        public bool? RinnovoAutomatico { get; set; }
        public int? DurataRinnovoAutomatico { get; set; }
        public bool IgnoraDiscrepanze
        {
            get
            {
                if (this.ServiceStatusID == null)
                    return false;
                else
                    return
                    this.ServiceStatusID == Office365Statuses.Activating ||
                    this.ServiceStatusID == Office365Statuses.Created ||
                    this.ServiceStatusID == Office365Statuses.ToBeActivated ||
                    this.ServiceStatusID == Office365Statuses.ActivatingError;
            }
        }
    }
}