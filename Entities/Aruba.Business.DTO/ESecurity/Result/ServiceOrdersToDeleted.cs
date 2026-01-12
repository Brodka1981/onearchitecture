using System.Collections.Generic;

namespace Aruba.Business.DTO.ESecurity.Result
{
    public class ServiceOrdersToDeleted 
    {
        public bool Success { get; set; }
        public int ServiceID { get; set; }
        public string ErrorMessage { get; set; }
        public List<int> OrdersToDelete { get; set; }
    }
}