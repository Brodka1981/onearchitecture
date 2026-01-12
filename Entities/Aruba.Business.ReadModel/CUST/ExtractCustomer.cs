using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ExtractCustomer
    {
        public string Company { get; set; }
        public string CompanyRef { get; set; }
        public string Datacenter { get; set; }
        public string Region { get; set; }
        public string ServiceDescription { get; set; }
        public string ServiceType { get; set; }
        public string TechnicalEmail { get; set; }
        public int UserID { get; set; }
        public string Username { get; set; }
        public string BusinessEmail { get; set; }
    }
}
