using Aruba.Business.ReadModel;

namespace Aruba.Business.DTO.TECHNORAIL.ESecurity.Spid
{
   public class SpidChangeOwnerAndTypeResponse
    {
        public int CustomerID { get; set; }
        public bool OnImportRetrying { get; set; }
        public CustomerResult CustomerData { get; set; }
        public bool NewCustomerCreated { get; set; }
        public bool UpdateServices { get; set; }

    }
}
