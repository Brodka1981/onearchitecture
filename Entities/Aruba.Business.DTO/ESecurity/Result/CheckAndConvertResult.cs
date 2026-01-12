using System.Collections.Generic;

namespace Aruba.Business.DTO.ESecurity.Result
{
    public class CheckAndConvertResult
    {
        public bool Success { get; set; }
        public string IdentityId { get; set; }
        public string Errors { get; set; }
        public IList<UpdateSpidServiceDataRequest> Converted { get; set; }
    }
}
