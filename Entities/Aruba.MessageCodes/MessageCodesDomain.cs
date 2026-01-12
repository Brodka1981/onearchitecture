using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public static class MessageCodesDomain
    {
        public static MessageCode ERR_DOMAIN_CHECK_AVAILABILITY_FAILED = new MessageCode("ERR_DOMAIN_CHECK_AVAILABILITY_FAILED", "Error encountered while checking domain availability.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DOMAIN_TLD_NOT_SUPPORTED = new MessageCode("ERR_DOMAIN_TLD_NOT_SUPPORTED", "Provided top-level domain is not supported: {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_DOMAIN_DOUBLE_DASHES_NOT_ALLOWED = new MessageCode("ERR_DOMAIN_DOUBLE_DASHES_NOT_ALLOWED", "Double dashes are not allowed in domain names.", MessageCode.enMessageType.Error);
    }
}
