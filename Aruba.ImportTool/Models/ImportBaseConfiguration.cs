using System;

namespace Aruba.ImportTool.Models
{
    public class ImportBaseConfiguration
    {
        public string MainProductCode { get; set; }
        public string ProductCode { get; set; }
        public int Quantity { get; set; }
        public string BaseConfigurationName { get; set; }
        public string BaseConfigurationCategoryCode { get; set; }
        public bool Mandatory { get; set; }

        public override string ToString()
        {
            return String.Format("MainProductCode: {0}, ProductCode: {1}, BaseConfigurationName: {2}, BaseConfigurationCategoryCode: {3}",
                MainProductCode, ProductCode, BaseConfigurationName, BaseConfigurationCategoryCode);
        }
    }
}