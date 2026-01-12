using System;

namespace Aruba.Business.ReadModel
{
    public class GetSpidCustomerDataByIdentityIdResult
    {

        public int ServiceId { get; set; }
        public string IdentityId { get; set; }
        public int CustomerID { get; set; }
        public Nullable<int> OrderID { get; set; }
        public Nullable<int> LoginID { get; set; }
        public string Login { get; set; }
    }
}
