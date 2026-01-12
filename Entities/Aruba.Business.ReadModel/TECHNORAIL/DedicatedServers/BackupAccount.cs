using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class BackupAccount
    {
        public int BackupAccountId { get; set; }
        public BackupAccountStatus Status { get; set; }
        public int TotalStorage { get; set; }
        public int UsedStorage { get; set; }
        public int AgentsNumber { get; set; }
        public DateTime RenewalDate { get; set; }
        public DateTime CreatingDate { get; set; }
        public DateTime UpdateDate { get; set; }
        public DateTime? LastStatusDate { get; set; }
        public DateTime? DeletionDate { get; set; }
        public string URLPublicPortal { get; set; }
        public List<BackupResource> BackupResources { get; set; }
        public List<BackupServer> BackupServers { get; set; }
    }
}