using Aruba.Business.DTO.ESecurity;
using Aruba.Business.ReadModel;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class WFUpdateSpidServiceFromProviderResponse : WorkFlowBaseResponse
    {
        public IEnumerable<UpdateSpidServiceDataResponse> Updates { get; set; }

        public IEnumerable<int> ServicesCanceled { get; set; }

        public IEnumerable<int> OrdersCanceled { get; set; }
    }
}
