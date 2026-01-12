using System.Collections.Generic;
using Aruba.Business.DTO.ESecurity.Result;

namespace Aruba.Business.DTO
{
    public class OPGetSpidSubAccountsResult : BaseResult
    {
        public List<int> ServicesToDeprecate { get; set; }

    }
}