using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class PiracyShieldAgentAutoProcessResult
    {
        public int ToProcess { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public List<PiracyShieldAgentAutoProcessDetail> Details { get; set; }
    }

    public class PiracyShieldAgentAutoProcessDetail
    {
        public string Value { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
    }
}
