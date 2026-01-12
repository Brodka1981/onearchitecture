using System;

namespace Aruba.Business.DTO
{
    public class FWManualActivationStartNotice
    {
        public int ServiceId { get; set; }
        public string OrderCode { get; set; }
        public DateTime ActivationRequestDate { get; set; }
    }
}