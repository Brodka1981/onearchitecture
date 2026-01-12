using System.Collections.Generic;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models
{
    public class ParseRow
    {
        public NormalizedData Normalized { get; set; } = new NormalizedData();
        public Dictionary<string, string> CustomData { get; set; }

        public ParseRow(Dictionary<string, string> customData)
        {
            CustomData = customData;
        }
    }
}
