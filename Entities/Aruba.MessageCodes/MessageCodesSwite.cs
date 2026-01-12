using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public static class MessageCodesSwite
    {
        public static MessageCode ERR_LOAD_DOMAIN_SWITE_UNPROVISION_FAILED = new MessageCode("ERR_LOAD_DOMAIN_SWITE_UNPROVISION_FAILED ", "Error encountered while trying to load domains for swite unprovision.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MAKE_DOMAIN_SWITE_UNPROVISION_FAILED = new MessageCode("ERR_LOAD_DOMAIN_SWITE_UNPROVISION_FAILED ", "Error encountered while trying to call deletedomain endpoint.", MessageCode.enMessageType.Error);
    }
}
