using System.Collections.Generic;

namespace Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Order
{
    public class EsecurityGetSpidOrdersResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public IEnumerable<int> ServicesHasOrder { get; set; }
    }
}
