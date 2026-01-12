using System;

namespace Aruba.Business.DTO
{
    public class FWManualActivationSuccessNotice
    {
        public int ServiceId { get; set; }
        public string ResourceId { get; set; }
        public string CosCode { get; set; }
        public string RouterId { get; set; }
        public string E2eId { get; set; }
        public DateTime ActivationDate { get; set; }
    }
}