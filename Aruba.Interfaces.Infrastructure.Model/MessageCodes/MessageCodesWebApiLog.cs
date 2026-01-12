namespace Aruba.Interfaces.Infrastructure.Model.MessageCodes
{
    public class MessageCodesWebApiLog
    {
        public static MessageCode ERR_WEBAPILOG_GENERIC_ERROR = new MessageCode("ERR_WEBAPILOG_GENERIC_ERROR", "An error occurred. Please wait a few moments and try again. If the problem persists, contact a system administrator.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_WEBAPILOG_GENERIC_ERROR = new MessageCode("VLD_WEBAPILOG_GENERIC_ERROR", "An error occurred. Invalid data. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_WEBAPILOG_INVALID_REQUEST = new MessageCode("VLD_WEBAPILOG_INVALID_REQUEST", "Invalid request. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_WEBAPILOG_INVALID_MINUTE_DELTA_TIME = new MessageCode("VLD_WEBAPILOG_INVALID_MINUTE_DELTA_TIME", "Invalid minute delta time. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_WEBAPILOG_INVALID_SCHEDULER_SORT_FIELD = new MessageCode("VLD_WEBAPILOG_INVALID_SCHEDULER_SORT_FIELD", "The specified sort field does not exists. Allowed fields are SchedulerID, Name, ConsoleID, CompanyID, BrandID, Login, WorkflowClassAssembly, WorkflowClassName, MessageBrokerRequest,  Enabled, InitialDate, NextDate, ExpiryDate, LastExecutionDate, UM, NextQuantity, IsRunning, CurrentSchedulerExecutionsID, DeltaTryExecutionQuantity, DeltaTryExecutionUM, UpdateDate. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_WEBAPILOG_INVALID_HOUR = new MessageCode("VLD_WEBAPILOG_INVALID_HOUR", "Hour is not valid. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_WEBAPILOG_INVALID_MAX_SEC = new MessageCode("VLD_WEBAPILOG_INVALID_MAX_SEC", "Max sec is not valid. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_WEBAPILOG_INVALID_MAX_ASYNC_SEC = new MessageCode("VLD_WEBAPILOG_INVALID_MAX_ASYNC_SEC", "Max async sec is not valid. Please check and retry again.", MessageCode.enMessageType.Error);
    }
}