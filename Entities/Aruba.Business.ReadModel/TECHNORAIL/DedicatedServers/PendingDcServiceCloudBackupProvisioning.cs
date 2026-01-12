using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PendingDcServiceCloudBackupProvisioning
    {
        public int PendingDcServiceCloudBackupProvisioningId { get; set; }
        public int DcServiceId { get; set; }
        public int IDItems { get; set; }
        public int ArticleId { get; set; }
        public PendingDcServiceCloudBackupProvisioningType ProvisioningType { get; set; }
        public int OrderId { get; set; }
        public bool IsRenew { get; set; }
        public int IDLogin { get; set; }
        public int? CloudBackupAccountId { get; set; }
        public int? CloudBackupArticleId { get; set; }
        public string ServerName { get; set; }
        public bool IsActiveServer { get; set; }
        public bool ServerSpianato{ get; set; }
    }
}
