using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SendMailSpidImportRequest
    {
        public int CustomerId { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string LanguageIsoCode { get; set; }
        public bool SendMailNewCustomerCredentials { get; set; }
        public bool NewCustomerCreated { get; set; }
    }
}
