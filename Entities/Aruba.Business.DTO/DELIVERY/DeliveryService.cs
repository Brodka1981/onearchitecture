using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class DeliveryService
    {
        public int? ParentServiceID { get; set; }
        public int CompanyID { get; set; }        
        public int CustomerID { get; set; }
        public ProvisioningType ProvisioningType { get; set; }
        public ClassOfService ClassOfService { get; set; }
        public int Quantity { get; set; }        
        public int OrderID { get; set; }
        public int? LoginID { get; set; }
        public string Login { get; set; }  
    }
}
