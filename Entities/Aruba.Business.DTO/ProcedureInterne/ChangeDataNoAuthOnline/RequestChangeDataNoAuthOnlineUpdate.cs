using Aruba.Business.DTO.ProcedureInterne.ChangeDataNoAuthOnline.TransactionsOperation;
using System;

namespace Aruba.Business.DTO
{

    public class RequestChangeDataNoAuthOnlineUpdate
    {
        public string DossierGuid { get; set; }
        public bool SubmitDossier { get; set; }
        public string NewEmail { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? NewEmailValidationUtcDate { get; set; }
        public string NewMobilePhone { get; set; } = string.Empty;
        public DateTime? NewMobilePhoneValidationUtcDate { get; set; }
        public string NewOtpSerialNumber { get; set; } = string.Empty;
        public DateTime? NewOtpValidationUtcDate { get; set; }
    }
    /// <summary>
    /// classe response per passare i dati di ChangeDataNoAuthOnlineUpdate
    /// sia in caso di submit che in caso di un semplice update
    /// </summary>
    public class ResponsseChangeDataNoAuthOnlineUpdate
    {
        /// <summary>
        /// se l'update e' andato a buon fine
        /// </summary>
        public bool StatusUpdate { get; set; }
        /// <summary>
        /// il messaggio di errore della transaction
        /// </summary>
        public string TransactionRespMessage { get; set; }
    }
}