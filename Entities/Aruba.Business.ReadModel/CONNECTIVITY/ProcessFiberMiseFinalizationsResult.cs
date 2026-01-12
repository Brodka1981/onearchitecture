using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberMiseFinalizationsResult
    {
        public int ToProcess { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public List<FiberMiseFinalizationProcessingResult> Details { get; set; }
    }

    public class FiberMiseFinalizationProcessingResult
    {
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public string State { get; set; }
        public string ProcessingError { get; set; }
    }
}