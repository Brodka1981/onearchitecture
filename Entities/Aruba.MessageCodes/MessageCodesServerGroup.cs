using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public class MessageCodesServerGroup
    {
        public static MessageCode ERR_SERVERGROUP_GETSERVERGROUPS_FAILED = new MessageCode("ERR_SERVERGROUP_GETSERVERGROUPS_FAILED", "Error encountered while getting server groups.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SERVERGROUP_GETSERVERGROUPDETAIL_FAILED = new MessageCode("ERR_SERVERGROUP_GETSERVERGROUPDETAIL_FAILED", "Error encountered while getting server group detail.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SERVERGROUP_GETSERVERGROUPDETAIL_INACTIVE = new MessageCode("ERR_SERVERGROUP_GETSERVERGROUPDETAIL_INACTIVE", "The requested server group is not active or does not exist: {0}.", MessageCode.enMessageType.Error);
    }
}
