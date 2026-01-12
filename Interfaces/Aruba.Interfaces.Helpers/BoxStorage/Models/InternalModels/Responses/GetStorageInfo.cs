using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.BoxStorage.Models.InternalModels.Responses
{
    internal class GetStorageInfo
    {
        public long size_available_gb { get; set; }
        public long size_used_gb { get; set; }
        public long size_quota_user_gb { get; set; }
        public long size_total_gb { get; set; }
    }
}
