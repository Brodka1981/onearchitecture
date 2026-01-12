using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class PayConnectivityAutoRenewParameter
    {
        public ConnectivityType ConnectivityType { get; set; }
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public int LoginId { get; set; }
        public DateTime NextRenewDate { get; set; }
        public DateTime AutoPayRetryUntilDate { get; set; }
        public bool IsRetry { get; set; }
    }
}
