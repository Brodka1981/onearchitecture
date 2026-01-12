using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class WFImportSpidServicesResult
    {
        public bool Success { get; set; }
        public string Errors { get; set; }
        public SeverityType Severity { get; set; }
        public PostImportSpidServiceResponse Result { get; set; }
    }
}
