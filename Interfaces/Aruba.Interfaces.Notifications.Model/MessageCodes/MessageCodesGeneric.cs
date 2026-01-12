using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Notifications.Model.MessageCodes
{
    public class MessageCodesGeneric
    {
        public static readonly MessageCode NOTIFICATIONS_GENERIC_ERROR = MessageCodesRepository.Add("NOTIFICATIONS_GENERIC_ERROR", "An error occurred. Please wait a few moments and try again. If the problem persists, contact a system administrator.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_INVALID_SORT_FIELD = MessageCodesRepository.Add("VLD_INVALID_SORT_FIELD", "The specified sort field does not exists. Allowed fields are {0}. Please check and retry again.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_INVALID_SORT_MODE = MessageCodesRepository.Add("VLD_INVALID_SORT_MODE", "The specified sort mode is not valid. Allowed sort modes are ASC and DESC. Please check and retry again.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_INVALID_PAGING = MessageCodesRepository.Add("VLD_INVALID_PAGING", "Invalid paging parameters: pageNum must be defined, pageSize must be defined and greater than zero. Please check and retry again.", MessageCode.enMessageType.Error);
    }
}
