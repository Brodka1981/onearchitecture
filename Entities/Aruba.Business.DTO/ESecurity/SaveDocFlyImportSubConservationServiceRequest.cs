using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.ESecurity
{
    public class SaveDocFlyImportSubConservationServiceRequest
    {        
        public int CompanyID { get; set; }
        public int CustomerID { get; set; }
        public ProvisioningType ProvisioningType { get; set; }
        public ClassOfService ClassOfService { get; set; }
        public int Quantity { get; set; }        
        public int? LoginID { get; set; }
        public string Login { get; set; }
        public string Username { get; set; }      
        public string UsernameDocFly { get; set; }
        public int? Duration { get; set; }
        public int NArchives { get; set; }
        public int NClasses { get; set; }
        public int NGBStorage { get; set; }
        public int NUsers { get; set; }
        public string Pec { get; set; }
        public DateTime ExpireOnUtc { get; set; }
        public CustomerInvoiceIdentity CustomerInvoiceIdentity { get; set; }
    }
}
