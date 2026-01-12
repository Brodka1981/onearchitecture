using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.ProcedureInterne.ChangeDataNoAuthOnline.TransactionsOperation
{
    public class ResponseCambioDatiPEC
    {
        public bool Success { get; set; }
        public Meta Meta { get; set; }
        public Data Data { get; set; }
        public List<CambioDatiPecError> Errors { get; set; }
    }

    public class Meta
    {
        public long Timestamp { get; set; }
        public string ApiVersion { get; set; }
    }

    public class Data
    {
        public string AccountCreationTs { get; set; }
        public string Mail { get; set; }
        public string MailStatus { get; set; }
        public string Mobile { get; set; }
        public string MobileStatus { get; set; }
        public string OtpMailSentTs { get; set; }
        public string OtpMobileSentTs { get; set; }
        public bool Status2fa { get; set; }
        public string Type2fa { get; set; }
        public DateTime? CreateTs { get; set; }
        public DateTime? LastModifyTs { get; set; }
        public string CreationBy { get; set; }
        public string LastModifyBy { get; set; }
        public DateTime? MailLastModifyTs { get; set; }
        public string MailLastModifyBy { get; set; }
        public DateTime? MobileLastModifyTs { get; set; }
        public string MobileLastModifyBy { get; set; }
        public DateTime? Status2faLastModifyTs { get; set; }
        public string Status2faLastModifyBy { get; set; }
    }

    public class CambioDatiPecError
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string DetailedMessage { get; set; }
    }
}
