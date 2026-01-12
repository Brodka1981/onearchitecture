namespace Aruba.WebApi.Infrastructure.Controllers.MessageBroker.Validators
{
    public class MessageCodes
    {
        public static MessageCode ERR_MSGBROKER_GENERIC_ERROR = new MessageCode("ERR_MSGBROKER_GENERIC_ERROR", "An error occurred. Please wait a few moments and try again. If the problem persists, contact a system administrator.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_MSGBROKER_GENERIC_ERROR = new MessageCode("VLD_MSGBROKER_GENERIC_ERROR", "An error occurred. Invalid data. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_MSGBROKER_INVALID_REQUEST = new MessageCode("VLD_MSGBROKER_INVALID_REQUEST", "Invalid request. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_MSGBROKER_INVALID_QUEUE_NAME = new MessageCode("VLD_MSGBROKER_INVALID_QUEUE_NAME", "Invalid queue name. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_MSGBROKER_INVALID_CONSUMER_INSTANCES = new MessageCode("VLD_MSGBROKER_INVALID_CONSUMER_INSTANCES", "Consumer instances value is invalid (it must be an integer value greater than or equals to zero). Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_MSGBROKER_SCHEDULER_ID_NOT_SPECIFIED = new MessageCode("VLD_MSGBROKER_SCHEDULER_ID_NOT_SPECIFIED", "Scheduler ID is not specified. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_MSGBROKER_INVALID_NEXT_QUANTITY = new MessageCode("VLD_MSGBROKER_INVALID_NEXT_QUANTITY", "Next quantity value is invalid (it must be an integer value greater than or equals to zero). Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_MSGBROKER_INVALID_CONSOLE_ID = new MessageCode("VLD_MSGBROKER_INVALID_CONSOLE_ID", "Console ID value is invalid (it must be an integer value greater than zero). Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_MSGBROKER_INVALID_UM = new MessageCode("VLD_MSGBROKER_SCHEDULER_NEXT_QUANTITY_NOT_SPECIFIED", "Invalid UM. Allowed UMs are MI, HH, DD, WW, MM, YY. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_MSGBROKER_INVALID_PAGING = new MessageCode("VLD_MSGBROKER_INVALID_PAGING", "Invalid paging parameters: pageNum must be defined, pageSize must be defined and greater than zero. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_MSGBROKER_INVALID_CONFIG_QUEUE_SORT_FIELD = new MessageCode("VLD_MSGBROKER_INVALID_CONFIG_QUEUE_SORT_FIELD", "The specified sort field does not exists. Allowed fields are QueueName, QueueNameDL, ConsumerInstances, ExchangeName, ExchangeNameDL, DeadLetterQueueTTLSec, IsDefault, IsEnabled. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_MSGBROKER_INVALID_MESSAGEQUEUE_EXECSTATS_SORT_FIELD = new MessageCode("VLD_MSGBROKER_INVALID_MESSAGEQUEUE_EXECSTATS_SORT_FIELD", "The specified sort field does not exists. Allowed fields are WorkflowClassName, AvgExecutionTime. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_MSGBROKER_INVALID_SCHEDULER_SORT_FIELD = new MessageCode("VLD_MSGBROKER_INVALID_SCHEDULER_SORT_FIELD", "The specified sort field does not exists. Allowed fields are SchedulerID, Name, ConsoleID, CompanyID, BrandID, Login, WorkflowClassAssembly, WorkflowClassName, MessageBrokerRequest,  Enabled, InitialDate, NextDate, ExpiryDate, LastExecutionDate, UM, NextQuantity, IsRunning, CurrentSchedulerExecutionsID, DeltaTryExecutionQuantity, DeltaTryExecutionUM, UpdateDate. Please check and retry again.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_MSGBROKER_INVALID_SORT_MODE = new MessageCode("VLD_MSGBROKER_INVALID_SORT_MODE", "The specified sort mode is not valid. Allowed sort modes are ASC and DESC. Please check and retry again.", MessageCode.enMessageType.Error);
    }
}