using System;
using System.Collections.Generic;

namespace Aruba.ImportTool.Models
{
    public class MappedBaseConfiguration
    {
        public string MainProductCode { get; set; }
        public string BaseConfigurationName { get; set; }
        public string BaseConfigurationCategoryCode { get; set; }
        public List<MappedBaseConfigurationProduct> BaseConfigurationProducts { get; set; }

        public override string ToString()
        {
            return String.Format("MainProductCode: {0}, BaseConfigurationName: {1}, BaseConfigurationCategoryCode: {2}",
                MainProductCode, BaseConfigurationName, BaseConfigurationCategoryCode);
        }
    }
}