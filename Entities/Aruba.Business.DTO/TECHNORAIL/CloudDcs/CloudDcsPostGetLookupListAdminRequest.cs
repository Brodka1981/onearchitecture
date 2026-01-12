using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsPostGetLookupListAdminRequest : CloudDcsPostGetLookupListRequest
    {

        public string CloudUsername { get; set; }

        public CloudDcsPostGetLookupListAdminRequest() : base()
        {
            CloudUsername = string.Empty;
        }
    }
}
