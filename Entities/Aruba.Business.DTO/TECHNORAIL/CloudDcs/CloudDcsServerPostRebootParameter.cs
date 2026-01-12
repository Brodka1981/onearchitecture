using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsServerPostRebootParameter
    {
        public int ServiceId { get; set; }
        public bool CheckOnly { get; set; }

        public string ClientIP { get; set; }
        public string UserName { get; set; }

        public CloudDcsServerPostRebootParameter() { }

        public CloudDcsServerPostRebootParameter(CloudDcsServerPostReboot request, string clientIP, string userName)
        {
            this.ServiceId = request.Id;
            this.CheckOnly = request.CheckOnly;
            this.ClientIP = clientIP;
            this.UserName = userName;
        }

    }
}
