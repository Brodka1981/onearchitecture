using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class MyDatacenterOrderInternal
    {
        public List<MyDatacenterCloudBackupOrderInternal> BackupOrders { get; set; }
        public List<MyDatacenterFirewallOrderInternal> FirewallOrders { get; set; }
        public List<MyDatacenterServerOrderInternal> ServerOrders { get; set; }
        public List<MyDatacenterSwitchOrderInternal> SwitchOrders { get; set; }
        public List<MyDatacenterBoxStorageOrderInternal> BoxStorageOrders { get; set; }
        public MyDatacenterOrderProjectData ProjectData { get; set; }
        public CustomerInvoiceIdentity CustomerInvoiceIdentity { get; set; }
        public bool? EnableAutoRenew { get; set; }

        public MyDatacenterOrderInternal()
        {
            BackupOrders = new List<MyDatacenterCloudBackupOrderInternal>();
            FirewallOrders = new List<MyDatacenterFirewallOrderInternal>();
            ServerOrders = new List<MyDatacenterServerOrderInternal>();
            SwitchOrders = new List<MyDatacenterSwitchOrderInternal>();
            BoxStorageOrders = new List<MyDatacenterBoxStorageOrderInternal>();
            ProjectData = new MyDatacenterOrderProjectData();
        }
    }
}
