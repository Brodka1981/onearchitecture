using System;

namespace Aruba.Business.DTO
{
    public class ResumeFiberServiceRequest
    {
        public int ServiceId { get; set; }
        public int? OrderId { get; set; }
        public string Operator { get; set; }
        public string Note { get; set; }
        public bool IsAutomaticOperation { get; set; }
    }
}