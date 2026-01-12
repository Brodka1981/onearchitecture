namespace Aruba.WebApi.Infrastructure.Controllers.WebApiLog.Validators
{
    public class MessageCodes
    {
        public static MessageCode ERR_WEBAPILOG_GENERIC_ERROR = new MessageCode("ERR_WEBAPILOG_GENERIC_ERROR", "An error occurred. Please wait a few moments and try again. If the problem persists, contact a system administrator.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_WEBAPILOG_GENERIC_ERROR = new MessageCode("VLD_WEBAPILOG_GENERIC_ERROR", "An error occurred. Invalid data. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_WEBAPILOG_INVALID_REQUEST = new MessageCode("VLD_WEBAPILOG_INVALID_REQUEST", "Invalid request. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_WEBAPILOG_INVALID_MINUTE_DELTA_TIME = new MessageCode("VLD_WEBAPILOG_INVALID_MINUTE_DELTA_TIME", "Invalid minute delta time. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_WEBAPILOG_INVALID_PAGING = new MessageCode("VLD_WEBAPILOG_INVALID_PAGING", "Invalid paging parameters: pageNum must be defined, pageSize must be defined and greater than zero. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_WEBAPILOG_INVALID_EXEC_STATS_SORT_FIELD = new MessageCode("VLD_WEBAPILOG_INVALID_EXEC_STATS_SORT_FIELD", "The specified sort field does not exists. Allowed fields are QueueName, QueueNameDL, ConsumerInstances, ExchangeName, ExchangeNameDL, DeadLetterQueueTTLSec, IsDefault, IsEnabled. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_WEBAPILOG_INVALID_SCHEDULER_SORT_FIELD = new MessageCode("VLD_WEBAPILOG_INVALID_SCHEDULER_SORT_FIELD", "The specified sort field does not exists. Allowed fields are SchedulerID, Name, ConsoleID, CompanyID, BrandID, Login, WorkflowClassAssembly, WorkflowClassName, MessageBrokerRequest,  Enabled, InitialDate, NextDate, ExpiryDate, LastExecutionDate, UM, NextQuantity, IsRunning, CurrentSchedulerExecutionsID, DeltaTryExecutionQuantity, DeltaTryExecutionUM, UpdateDate. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_WEBAPILOG_INVALID_SORT_MODE = new MessageCode("VLD_WEBAPILOG_INVALID_SORT_MODE", "The specified sort mode is not valid. Allowed sort modes are ASC and DESC. Please check and retry again.", MessageCode.enMessageType.Error);
    }
}