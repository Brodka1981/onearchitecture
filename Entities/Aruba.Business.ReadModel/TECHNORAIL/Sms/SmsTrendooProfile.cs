using System;

namespace Aruba.Business.ReadModel
{
    public class SmsTrendooProfile
    {
        public int IDSmsMobyt { get; set; }
        public string ProfileName { get; set; }
        public SecureString Password { get; set; }
        public DateTime? LastUseDate { get; set; }
        public bool? FlagAlertSendingDeadline { get; set; }
        public string Email { get; set; }
        public int? IDLogin { get; set; }
        public int? IDAnagrafica { get; set; }
        public string ActivationCode { get; set; }
        public int? IDOrdine { get; set; }
        public DateTime? DataOrdine { get; set; }
        public DateTime? DataPagamento { get; set; }
        public DateTime? DataUltimoReminderActivationCode { get; set; }
        public decimal? CreditoResiduo { get; set; }
        public bool FlagRivenditore { get; set; }
        public int? IDSubAccount { get; set; }
        public string MailDiRegistrazione { get; set; }
        public bool IsPwdCerbero { get; set; }
        public bool IsTokenCerbero { get; set; }
    } 
}
