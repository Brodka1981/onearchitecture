using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;


namespace Aruba.Business.ReadModel
{
    public class MyDatacenterModule
    {
        public int Id { get; set; }
        public int LineIndex { get; set; }
        public MyDatacenterModuleType ModuleType { get; set; }
        public int StatusTypeId { get; set; }
        public string ModuleName { get; set; }
        public string ModuleCustomName { get; set; }
        public string ProductName { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpiringDate { get; set; }
        public string ModeSetting { get; set; }
        public List<string> IncludedInDataCenters { get; set; }
        public List<MyDataCenterModuleCustomInfo> CustomInfos { get; set; }
        public bool EnabledAutorenew { get; set; }
        public decimal? MonthlyUnitPrice { get; set; }
        public string ServiceArticleName { get; set; }

        public bool HasUnevadedItems { get; set; }

        public string DataCenter { get; set; }
        public string IpAddress { get; set; }
    }
}
