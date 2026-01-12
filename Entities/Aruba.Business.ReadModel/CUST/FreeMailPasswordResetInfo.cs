using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class FreeMailPasswordResetInfo
    {
        public string MailboxName { get; set; }
        public string SessionId { get; set; }
    }
}
