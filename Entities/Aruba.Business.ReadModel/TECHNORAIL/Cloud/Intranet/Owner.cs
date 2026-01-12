using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class Owner
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string BusinessName { get; set; }
        public string TaxCode { get; set; }
        public string VatNumber { get; set; }
        public string Province { get; set; }
        public string District { get; set; }
        public string Address { get; set; }
        public string Cap { get; set; }
        public string Country { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Sex { get; set; }
        public string Email { get; set; }
        public string SecondaryEmail { get; set; }
        public string MobilePhone { get; set; }
        public int? ParentCompanyID { get; set; }
    }
}
