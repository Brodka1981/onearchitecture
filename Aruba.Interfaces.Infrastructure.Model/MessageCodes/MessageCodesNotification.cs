namespace Aruba.Interfaces.Infrastructure.Model.MessageCodes
{
    public static class MessageCodesNotification
    {
        public static readonly MessageCode VLD_NOTIFICATION_INVALID_REQUEST = NewMessageCode("VLD_NOTIFICATION_INVALID_REQUEST", "Invalid request. Please check and retry again.", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_NOTIFICATION_INVALID_TEMPLATE_TITLE = NewMessageCode("VLD_NOTIFICATION_INVALID_TEMPLATE_TITLE", "Template title cannot be null or empty and with a max length of 1000 characters.", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_NOTIFICATION_INVALID_TEMPLATE_CONTENT = NewMessageCode("VLD_NOTIFICATION_INVALID_TEMPLATE_CONTENT", "Template content cannot be null or empty.", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_NOTIFICATION_INVALID_TEMPLATE_PARAMETERS = NewMessageCode("VLD_NOTIFICATION_INVALID_TEMPLATE_PARAMETERS", "Unexpected notification parameter.", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_NOTIFICATION_REQUIRED_TEMPLATE_PARAMETERS_NOT_USED = NewMessageCode("VLD_NOTIFICATION_REQUIRED_TEMPLATE_PARAMETERS_NOT_USED", "One or more notification required parameters aren't being used.", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_TEMPLATE = NewMessageCode("VLD_NOTIFICATION_NON_EXISTING_TEMPLATE", "Notification template does not exist.", MessageCode.enMessageType.Error);

        private static MessageCode NewMessageCode(string code, string message, MessageCode.enMessageType messageType)
        {
            var mc = new MessageCode(code, message, messageType);
            MessageCodesRepository.Instance.Add(code, mc);
            return mc;
        }
    }
}
