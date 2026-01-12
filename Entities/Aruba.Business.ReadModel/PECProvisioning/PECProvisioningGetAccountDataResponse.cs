using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{

    /// <summary>
    /// Pec Provisioning Api GetAccountData response as reported in <see href="https://confluence.aruba.it/display/PEC/Provisioning+PEC+API#ProvisioningPECAPI-getAccountData">documentation</see>
    /// </summary>
    public class PECProvisioningGetAccountDataResponseData
    {

        public string pw_name { get; set; }

        public string pw_domain { get; set; }

        public string pw_passwd { get; set; }

        public string pw_uid { get; set; }

        public string pw_gid { get; set; }

        public string pw_gecos { get; set; }

        public string pw_dir { get; set; }

        /// <summary>
        /// Dimensione della casella Il formato è quello previsto da Dovecot(https://doc.dovecot.org/configuration_manual/quota/quota_maildir/)
        /// </summary>
        public string pw_shell { get; set; }
        public string pw_clear_passwd { get; set; }

        /// <summary>
        /// Titolare
        /// </summary>
        public string id { get; set; }

        /// <summary>
        /// Id owner filesystem
        /// </summary>
        public string uid { get; set; }

        /// <summary>
        /// Group id owner filesystem
        /// </summary>
        public string gid { get; set; }

        public string mail { get; set; }

        /// <summary>
        /// Stato  
        /// </summary>
        public string status { get; set; }


        /// <summary>
        /// Bitmask servizi attivi
        /// </summary>
        public string servizi { get; set; }

        /// <summary>
        /// Data creazione
        /// </summary>
        public string create_ts { get; set; }

        /// <summary>
        /// Data ultima modifica
        /// </summary>
        public string last_modify_ts { get; set; }

        /// <summary>
        /// Canale di vendita: SPA, Partner, Hosting
        /// </summary>
        public string salesChannel { get; set; }

        /// <summary>
        /// Valore che indica che l'utente può iniziare la conversione a PEC+ (fase 1) e quale strategia adottare (fase 2)	
        ///    Fase 1:
        ///    0 → Conversione non disponibile
        ///    1 → Conversione disponibile
        ///    Fase 2:
        ///    0 → Conversione non disponibile
        ///    1 → Conversione strategia B
        ///    2 → Conversione strategia C
        ///    3 → Conversione strategia E
        /// </summary>
        public string conversionStrategy { get; set; }


        /// <summary>
        /// Metodo di riconoscimento:
        /// SPID
        /// DVO
        /// Firma Digitale
        /// Firma Remota
        /// CNS
        /// CIE
        /// </summary>
        public string recognitionMethod { get; set; }

        /// <summary>
        /// Stato riconoscimento:
        /// OK
        /// NotIdentified
        /// IdentificationInProgress
        /// LegalValidationFailed
        /// DocumentsRequired
        /// </summary>
        public string recognitionStatus { get; set; }

        /// <summary>
        /// Data ultima modifica riconoscimento	 	
        /// </summary>
        public string lastRecognitionModifyDate { get; set; }

        /// <summary>
        /// Stato 2fa
        /// </summary>
        public string _2faStatus { get; set; }

        /// <summary>
        /// Data ultima modifica stato 2fa
        /// </summary>
        public string last2faModifyDate { get; set; }
        /// <summary>
        /// Tipologia casella pec: PEC, PECPLUS
        /// </summary>
        public string certificationType { get; set; }

        /// <summary>
        /// Tipologia casella pec a cui si collabora valorizzato solamente per i pec-multiutenti: PEC, PECPLUS
        /// </summary>
        public string collaboratorCertificationType { get; set; }

        /// <summary>
        /// Data ultima conversione  Data ultima conversione
        /// </summary>
        public string lastConversionDate { get; set; }

        public string id_status { get; set; } //not reported in documentation at 15/06/2022
        public string status2fa {get; set; } //not reported in documentation at 15/06/2022
    }

    public class PECProvisioningGetAccountDataResponseError
    {
        /// <summary>
        /// 0 for success, any for errors cases
        /// </summary>
        public string code { get; set; }
        public string message { get; set; }

        /// <summary>
        /// 0 for success or volatile errors, 1 for persistance errors (DB connection faults, etc.)
        /// </summary>
        public string errcodeblock { get; set; }
    }

    public class PECProvisioningGetAccountDataResponse
    {
        public PECProvisioningGetAccountDataResponseData data { get; set; }
        public PECProvisioningGetAccountDataResponseError error { get; set; }
    }

}
