using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.TECHNORAIL.ESecurity.Spid;

namespace Aruba.Business.DTO.ESecurity.Result
{
   public class WFSpidChangeOwnerAndTypeResult
    {
        public bool Success { get; set; }
        public string Errors { get; set; }
        public SeverityType Severity { get; set; }

        public SpidChangeOwnerAndTypeResponse Result { get; set; }
    }
}
