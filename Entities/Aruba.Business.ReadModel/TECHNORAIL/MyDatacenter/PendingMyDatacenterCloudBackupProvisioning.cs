using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PendingMyDatacenterCloudBackupProvisioning
    {
        public int PendingMyDatacenterCloudBackupProvisioningId { get; set; }
        public int ServiceId { get; set; }
        public int IDItems { get; set; }
        public int ArticleId { get; set; }
        public Enums.PendingMyDatacenterCloudBackupProvisioningType ProvisioningType { get; set; }
        public int OrderId { get; set; }
        public bool IsRenew { get; set; }
        public int IDLogin { get; set; }
        public int? CloudBackupAccountId { get; set; }
        public int? CloudBackupArticleId { get; set; }
        public string ServiceName { get; set; }
        public bool IsActive { get; set; }
        public int DurationMonths { get; set; }
        public bool ActivateImmediatly { get; set; }
    }
}
