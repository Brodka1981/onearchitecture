using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.SSLRobot.DAL.Entities
{
    public class CSR
    {
        public int id { get; set; }
        public string csr { get; set; }
        public string password { get; set; }
        public string private_encrypted_key { get; set; }
        public DateTime request_date { get; set; }
        public string cn { get; set; }
        public string c { get; set; }
        public string st { get; set; }
        public string l { get; set; }
        public string o { get; set; }
        public string ou { get; set; }

        public string domain_domain_name { get; set; }
        public CRT crt { get; set; }
    }
}