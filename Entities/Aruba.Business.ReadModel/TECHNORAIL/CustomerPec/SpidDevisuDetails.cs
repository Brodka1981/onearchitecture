using System;

namespace Aruba.Business.ReadModel
{
    public class SpidDevisuDetails
    {
        public int SpidId { get; set; }
        public int DevisuId { get; set; }
        public string DvoCode { get; set; }
        public int Retry { get; set; }
        public string Link { get; set; }
        public bool Usable { get; set; }
        public DateTime TimeExecution { get; set; }

    }
}