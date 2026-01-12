using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public class MessageCodesServiceExpiry
    {
        public static MessageCode ERR_SERVICEEXPIRY_GET_CONFIGURATIONS = new MessageCode("ERR_SERVICEEXPIRY_GET_CONFIGURATIONS", "Error while trying to fetch configurations", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SERVICEEXPIRY_DATASOURCE = new MessageCode("ERR_SERVICEEXPIRY_DATASOURCE", "Error while trying to get ServiceDataSourceType or UserDataSourceType", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SERVICEEXPIRY_GET_RECIPIENTS = new MessageCode("ERR_SERVICEEXPIRY_GET_RECIPIENTS", "Error while trying to get recipients for the configuration", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SERVICEEXPIRY_GET_SERVICES = new MessageCode("ERR_SERVICEEXPIRY_GET_SERVICES", "Error while trying to fetch services", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SERVICEEXPIRY_GET_SERVICESHISTORY = new MessageCode("ERR_SERVICEEXPIRY_GET_SERVICESHISTORY", "Error while trying to fetch services history", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SERVICEEXPIRY_MANAGESERVICES = new MessageCode("ERR_SERVICEEXPIRY_MANAGESERVICES", "Error while trying to get the services contact infos", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SERVICEEXPIRY_SENDNOTIFICATION_CREDENTIALS = new MessageCode("ERR_SERVICEEXPIRY_SENDNOTIFICATION_CREDENTIALS", "Error while trying to get username and/or password from config", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SERVICEEXPIRY_SENDNOTIFICATION = new MessageCode("ERR_SERVICEEXPIRY_SENDNOTIFICATION", "Error while trying to send a notification", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SERVICEEXPIRY_SENDNOTIFICATION_HISTORY = new MessageCode("ERR_SERVICEEXPIRY_SENDNOTIFICATION_HISTORY", "Error while trying to update history for services", MessageCode.enMessageType.Error);
        
        public static MessageCode VLD_SERVICEEXPIRY_POSTCHANNEL_DATA_REQUIRED = new MessageCode("VLD_SERVICEEXPIRY_POSTCHANNEL_DATA_REQUIRED", "Valid channel data required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SERVICEEXPIRY_POSTCHANNEL_WEEKDAYS_NOT_WELL_FORMATTED = new MessageCode("VLD_SERVICEEXPIRY_POSTCHANNEL_WEEKDAYS_NOT_WELL_FORMATTED", "Error while parsing SendOnWeekDays parameters, format is not valid", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SERVICEEXPIRY_POSTCHANNEL_HOURS_NOT_WELL_FORMATTED = new MessageCode("VLD_SERVICEEXPIRY_POSTCHANNEL_HOURS_NOT_WELL_FORMATTED", "Error while parsing SendBetweenHours parameters, format is not valid", MessageCode.enMessageType.Error);

        public static MessageCode VLD_SERVICEEXPIRY_PUTCHANNEL_DATA_REQUIRED = new MessageCode("VLD_SERVICEEXPIRY_PUTCHANNEL_DATA_REQUIRED", "Valid channel data required", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SERVICEEXPIRY_PUTCHANNEL_WEEKDAYS_NOT_WELL_FORMATTED = new MessageCode("VLD_SERVICEEXPIRY_PUTCHANNEL_WEEKDAYS_NOT_WELL_FORMATTED", "Error while parsing SendOnWeekDays parameters, format is not valid", MessageCode.enMessageType.Error);
        public static MessageCode VLD_SERVICEEXPIRY_PUTCHANNEL_HOURS_NOT_WELL_FORMATTED = new MessageCode("VLD_SERVICEEXPIRY_PUTCHANNEL_HOURS_NOT_WELL_FORMATTED", "Error while parsing SendBetweenHours parameters, format is not valid", MessageCode.enMessageType.Error);
    }
}
