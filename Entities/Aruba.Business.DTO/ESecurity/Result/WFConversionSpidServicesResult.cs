using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class WFConversionSpidServicesResult
    {
        public bool Success { get; set; }
        public string Errors { get; set; }
        public SeverityType Severity { get; set; }
        public ConversionSpidServiceResponse Result { get; set; }
    }
}
