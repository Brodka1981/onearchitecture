using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class MigrationKitEligibleFiberServiceRow
    {
        public int ProviderId { get; set; }
        public int ServiceId { get; set; }
        public int? OrderId { get; set; }
        public ConnectivityServiceStatus ServiceStatus { get; set; }
        public int RegionId { get; set; }
        public string ProvinceCode { get; set; }
        public string Pop { get; set; }
        public string Kit { get; set; }
        public int? Svlan { get; set; }
        public int? Cvlan { get; set; }
        public string DefaultKit { get; set; }
    }
}
