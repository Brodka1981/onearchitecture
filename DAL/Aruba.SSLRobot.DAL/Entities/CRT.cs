using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.SSLRobot.DAL.Entities
{
    public class CRT
    {
        public int id { get; set; }
        public int csr_id { get; set; }
        public string pem { get; set; }
        public string pfx_export_password { get; set; }
        public string pfx { get; set; }
    }
}