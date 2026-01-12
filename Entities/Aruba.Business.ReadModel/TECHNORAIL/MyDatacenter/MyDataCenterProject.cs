using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class MyDataCenterProject
    {
        public int Id { get; set; }
        public string DataCenterName { get; set; }
        public string DataCenterCustomName { get; set; }
        public bool AutoRenewEnabled { get; set; }
        public DateTime CreationDate { get; set; }
        public bool HasExpiringServices { get; set; }
        public int ServiceCounter { get; set; }
        public bool HasUnevadedItems { get; set; }

        public List<string> IncludedModules { get; set; }
    }
}
