using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.SSLRobot.DAL.Entities
{
    public class Domain
    {
        public string DomainName { get; set; }
        public CSR CSR { get; set; }
    }
}