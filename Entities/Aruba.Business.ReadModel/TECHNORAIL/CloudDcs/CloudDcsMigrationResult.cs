using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsMigrationResult
    {
        public List<AccountMigrationInfo> MigrationResult { get; set; }

        public CloudDcsMigrationResult()
        {
            this.MigrationResult = new List<AccountMigrationInfo>();
        }
    }

    public class AccountMigrationInfo
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public bool Success { get; set; }
        public string AruUsername { get; set; }
        public string Error { get; set; }
        public string Note { get; set; }

        public AccountMigrationInfo()
        {
            this.Login = string.Empty;
            this.Success = false;
            this.AruUsername = string.Empty;
            this.Error = string.Empty;
            this.Note = string.Empty;
        }
    }


}
