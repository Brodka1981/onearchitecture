using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsMigrationStatus
    {
        public int IdLogin { get; set; }
        public Enums.CloudDcsMigrationUserType? UserType { get; set; }
        public int? NewIdLogin { get; set; }
        public bool ChangedCloudOwnership { get; set; }
        public int? CompanyId { get; set; }
        public string CloudUsername { get; set; }
        public bool AddedCloudResources { get; set; }
        public bool DeactivatedSDServices { get; set; }
        public bool UpdatedPayments { get; set; }
        public bool DisabledAutorenew { get; set; }
        public bool MigratedLogin { get; set; }
        public string LastError { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
