using Newtonsoft.Json;
using System.Collections.Generic;
using System;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNCreateUserResult
    {
        [JsonProperty("note")]
        public string Note { get; set; }

        [JsonProperty("privacy_log_voip")]
        public int PrivacyLogVoip { get; set; }

        [JsonProperty("soglia")]
        public string Soglia { get; set; }

        [JsonProperty("prepagato")]
        public int Prepagato { get; set; }

        [JsonProperty("dati_fatturazione")]
        public DatiFatturazione DatiFatturazione { get; set; }

        [JsonProperty("rivenditore")]
        public string Rivenditore { get; set; }

        [JsonProperty("documents")]
        public Documents Documents { get; set; }

        [JsonProperty("balance")]
        public Balance Balance { get; set; }

        [JsonProperty("dati_anagrafici")]
        public DatiAnagrafici DatiAnagrafici { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("credito")]
        public string Credito { get; set; }

        [JsonProperty("attivo")]
        public string Attivo { get; set; }

        [JsonProperty("uri")]
        public List<object> Uri { get; set; }

        [JsonProperty("post")]
        public string Post { get; set; }

        [JsonProperty("userid")]
        public string UserId { get; set; }
    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Balance
    {
        [JsonProperty("userid")]
        public string UserId { get; set; }

        [JsonProperty("balance")]
        public double BalanceValue { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("timestamp")]
        public DateTime Timestamp { get; set; }

        [JsonProperty("html")]
        public string Html { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; }
    }

    public class DatiAnagrafici
    {
        [JsonProperty("sesso")]
        public object Sesso { get; set; }

        [JsonProperty("azienda")]
        public string Azienda { get; set; }

        [JsonProperty("localita")]
        public string Localita { get; set; }

        [JsonProperty("indirizzo")]
        public string Indirizzo { get; set; }

        [JsonProperty("mail_client")]
        public object MailClient { get; set; }

        [JsonProperty("nome")]
        public string Nome { get; set; }

        [JsonProperty("cap")]
        public string Cap { get; set; }

        [JsonProperty("provincia")]
        public string Provincia { get; set; }

        [JsonProperty("professione")]
        public object Professione { get; set; }

        [JsonProperty("data_nascita")]
        public object DataNascita { get; set; }

        [JsonProperty("nazionalita")]
        public string Nazionalita { get; set; }

        [JsonProperty("sistema_operativo")]
        public object SistemaOperativo { get; set; }

        [JsonProperty("provenienza")]
        public object Provenienza { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("commento")]
        public object Commento { get; set; }

        [JsonProperty("telefono")]
        public string Telefono { get; set; }

        [JsonProperty("cognome")]
        public string Cognome { get; set; }
    }

    public class DatiFatturazione
    {
        [JsonProperty("localita")]
        public object Localita { get; set; }

        [JsonProperty("provincia")]
        public object Provincia { get; set; }

        [JsonProperty("indirizzo")]
        public object Indirizzo { get; set; }

        [JsonProperty("partita_iva")]
        public object PartitaIva { get; set; }

        [JsonProperty("cap")]
        public object Cap { get; set; }

        [JsonProperty("ragione_sociale")]
        public object RagioneSociale { get; set; }
    }

    public class Documents
    {
    }

    
}
