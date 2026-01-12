using System.Collections.Generic;
using Aruba.Business.ReadModel;
using Aruba.Business.DTO.ESecurity.Result;

namespace Aruba.Business.DTO
{
    public class MergeSpidDataResult : BaseResult
    {
        public List<UpdateSpidService> ToUpdate { get; set; }
        public List<UpdateSpidService> ToDelete { get; set; }
    }
}
