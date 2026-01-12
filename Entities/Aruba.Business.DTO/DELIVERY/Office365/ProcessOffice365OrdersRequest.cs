using System;

namespace Aruba.Business.DTO
{
    public class ProcessOffice365OrdersRequest
    {
        public int NumberOfElements { get; set; }
        public int NumberOfChildInstances { get; set; }
        public DateTime? NextDateTimeToProcessFrom { get; set; }
        public int? ServiceID { get; set; }
    }
}
