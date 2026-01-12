using Aruba.Business.ReadModel.Enums;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsSmartStorageDetails : CloudDcsSmartStorage
    {
        public string CustomName { get; set; }
        public decimal MonthlyUnitPrice { get; set; }
        public bool AutoRenewEnabled { get; set; }
        public bool AutoRenewAllowed { get; set; } // Is possible to autorenew the service
        public bool RenewAllowed { get; set; }
        public bool UpgradeAllowed { get; set; }
        public string Package { get; set; } //MaxGBStorageSpace
        public int MaxSnapshots { get; set; }
        public int MaxSmartFolders { get; set; }
        public bool HasReplica { get; set; }
        public string IPAddress { get; set; }
        public string MaskSuffix { get; set; }
        public bool FirstSetupDone { get; set; }
        public string Username { get; set; }
        public string ServerAddress { get; set; }
        public string SambaAddress { get; set; }

        public DedicatedServerBoxStorageInfo SmartStorageInfo { get; set; }
        public CloudDcsAutoRenewInfo AutoRenewInfo { get; set; }

    }
}
