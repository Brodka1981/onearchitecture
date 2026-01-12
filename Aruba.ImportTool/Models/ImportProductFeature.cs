using System;

namespace Aruba.ImportTool.Models
{
    public class ImportProductFeature
    {
        public string ProductCode { get; set; }
        public string Name { get; set; }
        public string ProductFeatureCode { get; set; }
        public string MeasureUnit { get; set; }
        public string Value { get; set; }

        public override string ToString()
        {
            return String.Format("ProductCode: {0}, Name: {1}, ProductFeatureCode: {2}", ProductCode, Name, ProductFeatureCode);
        }
    }
}