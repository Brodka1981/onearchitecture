using System;

namespace Aruba.ImportTool.Models
{
    public class ImportCustomPriceModifier
    {
        public string ProductCode { get; set; }
        public string Modifier { get; set; }

        public override string ToString()
        {
            return String.Format("ProductCode: {0}, Modifier: {1}", ProductCode, Modifier);
        }
    }
}