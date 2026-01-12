using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ServerRenewInfo
    {
        public int ServerId { get; set; }
        public ServiceTypes ServiceType { get; set; }
        public bool IsRenewAllowed { get; set; }
    }
}
