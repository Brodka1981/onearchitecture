using System;

namespace Aruba.Business.DTO
{
    public class SendMailForConnectivityOrderInfo
    {
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
    }
}