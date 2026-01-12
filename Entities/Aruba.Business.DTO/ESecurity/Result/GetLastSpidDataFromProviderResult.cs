using System.Collections.Generic;
using Aruba.Business.DTO.ESecurity.Result;
using Aruba.Business.DTO.ExternalServices.Exentrica;

namespace Aruba.Business.DTO
{
    public class GetLastSpidDataFromProviderResult : BaseResult
    {
        public List<Spid> SpidsFromProviderToUpdate { get; set; }

        public List<int> IdentityServicesToCancel { get; set; }
    }
}
