using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SendDisconoscimentoNotificationRequest
    {
        public Guid GuidChange { get; set; }
        public bool ForceSendIfJustSent { get; set; }
    }
}
