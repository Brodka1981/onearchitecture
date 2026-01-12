using Aruba.Business.ReadModel;

namespace Aruba.Business.DTO
{
    public class GetCustomerDataResult
    {
        public CustomerResult CustomerResult { get; set; }
        public bool NewCustomerCreated { get; set; }
    }
}
