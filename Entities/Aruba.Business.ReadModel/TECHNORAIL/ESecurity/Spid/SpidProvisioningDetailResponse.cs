using System;

namespace Aruba.Business.ReadModel
{
    public class SpidProvisioningDetailResponse
    {
        public SpidProvisioningDetailResponse()
        {

        }

        public int idCredenziale { get; set; }
        public Tipolivellospid tipoLivelloSpid { get; set; }
        public Tipocredenziale tipoCredenziale { get; set; }
        public Tipostatocredenziale tipoStatoCredenziale { get; set; }
        public Tipocausastatocredenziale tipoCausaStatoCredenziale { get; set; }
        public DateTime tsScadenzaCredenziale { get; set; }
        public bool flagNotificaEmail { get; set; }
        public bool flagNotificaSms { get; set; }
        public DateTime? tsUltimoUtilizzo { get; set; }
        public Dettagliocredenzialespid2 dettaglioCredenzialeSpid2 { get; set; }
        public Dettagliocredenzialespid3 dettaglioCredenzialeSpid3 { get; set; }
    }

    public class Tipolivellospid
    {
        public int id { get; set; }
        public string codice { get; set; }
        public string descrizione { get; set; }
        public string typeCode { get; set; }

    }

    public class Tipocredenziale
    {
        public int id { get; set; }
        public string codice { get; set; }
        public string descrizione { get; set; }
        public bool alwaysEnabled { get; set; }
        public string typeCode { get; set; }
    }

    public class Tipostatocredenziale
    {
        public int id { get; set; }
        public string codice { get; set; }
        public string descrizione { get; set; }
        public string typeCode { get; set; }
    }

    public class Tipocausastatocredenziale
    {
        public int id { get; set; }
        public object codice { get; set; }
        public object descrizione { get; set; }
        public string typeCode { get; set; }
    }

    public class Dettagliocredenzialespid2
    {
        public Tokentype tokenType { get; set; }
        public string seriale { get; set; }
        public DateTime tsScadenzaSupporto { get; set; }
        public string aidUsername { get; set; }
        public string aidDomain { get; set; }
        public string codiceAttivazione { get; set; }
    }

    public class Tokentype
    {
        public int id { get; set; }
        public string codice { get; set; }
        public string descrizione { get; set; }
        public string label { get; set; }
        public bool totp { get; set; }
        public string typeCode { get; set; }
    }

    public class Dettagliocredenzialespid3
    {
        public DateTime? tsScadenzaCertificato { get; set; }
        public Tipocertificato tipoCertificato { get; set; }
        public string serialeSmartcard { get; set; }
    }

    public class Tipocertificato
    {
        public int id { get; set; }
        public string codice { get; set; }
        public string descrizione { get; set; }
        public string typeCode { get; set; }
    }
}

