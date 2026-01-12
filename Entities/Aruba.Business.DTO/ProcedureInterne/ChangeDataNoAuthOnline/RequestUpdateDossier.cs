using System;

namespace Aruba.Business.DTO.ProcedureInterne.ChangeDataNoAuthOnline
{
    public class RequestUpdateDossier
    {
        public string DossierGuid { get; set; }
        public string NewEmail { get; set; }
        public DateTime? NewEmailValidationUtcDate { get; set; }
        public string NewMobilePhone { get; set; }
        public DateTime? NewMobilePhoneValidationUtcDate { get; set; }
        public string NewOtpSerialNumber { get; set; }
        public DateTime? NewOtpValidationUtcDate { get; set; }
        public string NewStatus { get; set; }
    }
}
