using System.Collections.Generic;
using Aruba.Business.DTO.ESecurity.Result;
using Aruba.Business.ReadModel;

namespace Aruba.Business.DTO
{
    public class OPUpdateSpidServiceDataResult : BaseResult
    {
        public List<UpdateSpidServiceDataResponse> Response { get; set; }
    }
}
