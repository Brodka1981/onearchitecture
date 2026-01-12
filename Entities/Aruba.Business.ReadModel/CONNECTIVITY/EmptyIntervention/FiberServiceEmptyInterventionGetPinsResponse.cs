using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceEmptyInterventionGetPinsResponse
    {
        public int CurrentPage { get; set; }
        public int TotalRows { get; set; }
        public List<FiberServiceEmptyInterventionGetPinResponse> Rows { get; set; }
    }
}
