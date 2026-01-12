using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class PiracyShieldAgentProcessItemsResult
    {
        public int ToProcess { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public List<PiracyShieldAgentProcessItemDetail> Details { get; set; }
    }

    public class PiracyShieldAgentProcessItemDetail
    {
        public string Value { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
    }
}
