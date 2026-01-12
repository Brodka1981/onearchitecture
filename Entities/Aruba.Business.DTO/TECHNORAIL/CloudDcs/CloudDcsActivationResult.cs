using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsActivationResult
    {
        public List<MigrationInfo> MigrationResults { get; set; }

        public CloudDcsActivationResult() {
            this.MigrationResults = new List<MigrationInfo>();
        }
    }

    public class MigrationInfo
    {
        public string Multiorder { get; set; }
        public string Note { get; set; }
        public string Error { get; set; }
        public bool Elaborate { get; set; }
        public MigrationInfo()
        {
            this.Multiorder = string.Empty;
            this.Note = string.Empty;
            this.Error = string.Empty;
            this.Elaborate = false;
        }
    }


}
