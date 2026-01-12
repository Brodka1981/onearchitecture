using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class MyDatacenterFastRenewModulesDetails
    {
        public List<DedicatedServerDetailsInfo> Servers { get; set; } = new List<DedicatedServerDetailsInfo>();
        public List<DedicatedServerSwitchDetailsInfo> Switchs { get; set; } = new List<DedicatedServerSwitchDetailsInfo>();
        public List<DedicatedServerFirewallDetailsInfo> Firewalls { get; set; } = new List<DedicatedServerFirewallDetailsInfo>();
        public List<DedicatedServerCloudBackupDetailsInfo> CloudBackups { get; set; } = new List<DedicatedServerCloudBackupDetailsInfo>();
        public List<DedicatedServerBoxStorageDetailsInfo> BoxStorages { get; set; } = new List<DedicatedServerBoxStorageDetailsInfo>();

        public string BundleCode { get; set; } = "";

    }
}
