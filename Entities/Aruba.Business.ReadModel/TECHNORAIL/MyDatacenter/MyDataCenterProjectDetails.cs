using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class MyDataCenterProjectDetails
    {
        public int Id { get; set; }
        public int LoginId { get; set; }
        public string Name { get; set; }
        public string CustomName { get; set; }
        public DateTime CreationDate { get; set; }
        public decimal? MonthlyUnitPrice { get; set; }
        public bool HasUnevadedItems { get; set; }

        //RenewData
        public bool AutoRenew { get; set; }
        public int? DeviceID { get; set; }
        public Enums.DeviceType? DeviceType { get; set; }
        public int? AutoRenewFrequency { get; set; }


        public List<MyDatacenterModule> IncludedModules { get; set; }
    }
}
