using System;

namespace Aruba.Business.DTO
{
    public class SendMailForExpirationAlertInfo
    {
        public int SmsMobytId { get; set; }
        public string ProfileName { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Email { get; set; }
    }
}