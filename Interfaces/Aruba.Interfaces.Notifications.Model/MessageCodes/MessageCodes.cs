using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Notifications.Model.MessageCodes
{
    public static class MessageCodes
    {
        public static void Initialize()
        {
            //NOP: triggers static fields initialization
        }

        // REQUEST

        public static readonly MessageCode VLD_NOTIFICATION_INVALID_REQUEST = MessageCodesRepository.Add("VLD_NOTIFICATION_INVALID_REQUEST", "Invalid request. Please check and retry again.", MessageCode.enMessageType.Error);

        // DELIVERY PROVIDER TYPES

        public static readonly MessageCode VLD_NOTIFICATION_BAD_DELIVERY_PROVIDER_TYPE_ID = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_DELIVERY_PROVIDER_TYPE_ID", "Delivery provider type id cannot be null or <= 0.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_DELIVERY_PROVIDER_TYPE = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_DELIVERY_PROVIDER_TYPE", "Delivery provider type does not exist.", MessageCode.enMessageType.Error);


        // DELIVERY PROVIDERS

        public static readonly MessageCode VLD_NOTIFICATION_BAD_DELIVERY_PROVIDER_ID = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_DELIVERY_PROVIDER_ID", "Delivery provider id cannot be null or <= 0.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_DELIVERY_PROVIDER = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_DELIVERY_PROVIDER", "Delivery provider does not exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_DELIVERY_PROVIDER_DESC_CANNOT_BE_NULL = MessageCodesRepository.Add("VLD_NOTIFICATION_DELIVERY_PROVIDER_DESC_CANNOT_BE_NULL", "Delivery provider description cannot be null.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_DELIVERY_PROVIDER_DESC_TOO_LONG = MessageCodesRepository.Add("VLD_NOTIFICATION_DELIVERY_PROVIDER_DESC_TOO_LONG", "Delivery provider description cannot be longer than 255 characters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_DELIVERY_PROVIDER_CONFIG_CANNOT_BE_NULL = MessageCodesRepository.Add("VLD_NOTIFICATION_DELIVERY_PROVIDER_CONFIG_CANNOT_BE_NULL", "Delivery provider configuration cannot be null.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_CANNOT_DELETE_DELIVERY_PROVIDER_SERVICE_TYPE_PROVIDERS_EXIST = MessageCodesRepository.Add("VLD_NOTIFICATION_CANNOT_DELETE_DELIVERY_PROVIDER_SERVICE_TYPE_PROVIDERS_EXIST", "Cannot delete Delivery Provider because Service Type Providers still exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_DELIVERY_PROVIDER_CONFIG = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_DELIVERY_PROVIDER_CONFIG", "Unable to deserialize delivery provider configuration.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_DELIVERY_PROVIDER_MISSING_PROPERTIES = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_DELIVERY_PROVIDER_MISSING_PROPERTIES", "Invalid delivery provider configuration. The following required properties are missing: {0}", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_CERTIFICATION_TYPE = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_CERTIFICATION_TYPE", "Certification type does not exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_DELIVERY_PROVIDER_NAME_ALREADY_EXISTS = MessageCodesRepository.Add("VLD_NOTIFICATION_DELIVERY_PROVIDER_NAME_ALREADY_EXISTS", "Delivery provider already exists for the same name.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_DELIVERY_PROVIDER_NAME = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_DELIVERY_PROVIDER_NAME", "Delivery provider name cannot be null or longer than 50 characters.", MessageCode.enMessageType.Error);

        // SERVICE TYPES

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE", "Service type does not exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_SERVICE_TYPE_CODE = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_SERVICE_TYPE_CODE", "Service type code cannot be null or longer than 50 characters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_SERVICE_TYPE_ID = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_SERVICE_TYPE_ID", "Service type id cannot be null or < 0.", MessageCode.enMessageType.Error);        

        public static readonly MessageCode VLD_NOTIFICATION_SERVICE_TYPE_DESCRIPTION_TOO_LONG = MessageCodesRepository.Add("VLD_NOTIFICATION_SERVICE_TYPE_DESCRIPTION_TOO_LONG", "Service type description cannot be longer than 255 characters", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_SERVICE_TYPE_SOME_NON_EXISTING_SERVICE_TYPE_PROVIDERS = MessageCodesRepository.Add("VLD_NOTIFICATION_SERVICE_TYPE_SOME_NON_EXISTING_SERVICE_TYPE_PROVIDERS", "Some Service Type Providers do not exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_SERVICE_TYPE_SOME_BAD_DELIVERY_PROVIDER_IDS  = MessageCodesRepository.Add("VLD_NOTIFICATION_SERVICE_TYPE_SOME_BAD_DELIVERY_PROVIDER_IDS", "Delivery Provider IDs cannot be <= 0.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_SERVICE_TYPE_SOME_BAD_SENDERS  = MessageCodesRepository.Add("VLD_NOTIFICATION_SERVICE_TYPE_SOME_BAD_SENDERS", "Senders cannot be longer than 255 characters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_SERVICE_TYPE_CODE_ALREADY_EXISTS  = MessageCodesRepository.Add("VLD_NOTIFICATION_SERVICE_TYPE_CODE_ALREADY_EXISTS", "This service type code already exists.", MessageCode.enMessageType.Error);       

        public static readonly MessageCode VLD_NOTIFICATION_NOT_ALLOWED_SERVICETYPE = MessageCodesRepository.Add("VLD_NOTIFICATION_NOT_ALLOWED_SERVICETYPE", "Service type not allowed for current user.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_CANNOT_DELETE_SERVICE_TYPE_SERVICE_TYPE_USER_EXIST = MessageCodesRepository.Add("VLD_NOTIFICATION_CANNOT_DELETE_SERVICE_TYPE_SERVICE_TYPE_USER_EXIST", "Cannot delete Service Type because Service Type User still exists.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_CANNOT_DELETE_SERVICE_TYPE_SERVICE_TYPE_PROVIDER_EXIST = MessageCodesRepository.Add("VLD_NOTIFICATION_CANNOT_DELETE_SERVICE_TYPE_SERVICE_TYPE_PROVIDER_EXIST", "Cannot delete Service Type because Service Type Provider still exists.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_CANNOT_DELETE_SERVICE_TYPE_NOTIFICATION_EXIST = MessageCodesRepository.Add("VLD_NOTIFICATION_CANNOT_DELETE_SERVICE_TYPE_NOTIFICATION_EXIST", "Cannot delete Service Type because notifications with this service type still exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_SERVICE_TYPE_DUPLICATE_DELIVERY_CHANNEL = MessageCodesRepository.Add("VLD_NOTIFICATION_SERVICE_TYPE_DUPLICATE_DELIVERY_CHANNEL", "You can specify only one Delivery Provider for Delivery Channel and Certification Type.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_CANNOT_DELETE_COMMON_SERVICE_TYPE = MessageCodesRepository.Add("VLD_NOTIFICATION_CANNOT_DELETE_COMMON_SERVICE_TYPE", "Cannot delete \"_COMMON_\" Service Type.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_CANNOT_USE_COMMON_SERVICE_TYPE = MessageCodesRepository.Add("VLD_NOTIFICATION_CANNOT_USE_COMMON_SERVICE_TYPE", "Cannot use \"_COMMON_\" Service Type.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE_PROVIDER_WITH_CERTIFICATION_TYPE = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE_PROVIDER_WITH_CERTIFICATION_TYPE", "Service Type Provider with Certification Type do not exist.", MessageCode.enMessageType.Error);

        // SERVICE TYPES SENDER
        public static readonly MessageCode VLD_NOTIFICATION_SERVICE_TYPE_SENDER_SOME_BAD_SENDERS = MessageCodesRepository.Add("VLD_NOTIFICATION_SERVICE_TYPE_SENDER_SOME_BAD_SENDERS", "Senders cannot be longer than 255 characters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_SERVICE_TYPE_SENDER_SOME_BAD_DELIVERY_PROVIDER_IDS = MessageCodesRepository.Add("VLD_NOTIFICATION_SERVICE_TYPE_SENDER_SOME_BAD_DELIVERY_PROVIDER_IDS", "Delivery Provider Sender IDs cannot be <= 0.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_SERVICE_TYPE_SENDER_SOME_BAD_LANGUAGE_IDS = MessageCodesRepository.Add("VLD_NOTIFICATION_SERVICE_TYPE_SENDER_SOME_BAD_LANGUAGE_IDS", "Delivery Provider Sender LanguageIDs cannot be <= 0.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_SERVICE_TYPE_SENDER_ALREADY_EXISTS = MessageCodesRepository.Add("VLD_NOTIFICATION_SERVICE_TYPE_SENDER_DUPLICATE_DELIBERY_LANGUAGE", "You can specify only one delivery provider for the language.", MessageCode.enMessageType.Error);
        // SERVICE TYPE USERS

        public static readonly MessageCode VLD_NOTIFICATION_BAD_SERVICE_TYPE_USER_ID = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_SERVICE_TYPE_USER_ID", "Service type user id cannot be null or <= 0.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE_USER = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE_USER", "Service Type User does not exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_SERVICE_TYPE_USER_ALREADY_EXISTS = MessageCodesRepository.Add("VLD_NOTIFICATION_SERVICE_TYPE_USER_ALREADY_EXISTS", "Service type user already exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_SERVICE_TYPE_USERNAME = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_SERVICE_TYPE_USERNAME", "Username cannot be null, whitespace only or longer than 50 characters.", MessageCode.enMessageType.Error);

        // NOTIFICATION TYPES

        public static readonly MessageCode VLD_NOTIFICATION_NOTIFICATION_TYPE_CODE_ALREADY_EXISTS = MessageCodesRepository.Add("VLD_NOTIFICATION_NOTIFICATION_TYPE_CODE_ALREADY_EXISTS", "This Notification Type Code already exists.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TYPE = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TYPE", "Notification Type does not exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_NOTIFICATION_TYPE_ID = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_NOTIFICATION_TYPE_ID", "Notification type id cannot be null or <= 0.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_NOTIFICATION_TYPE_CODE = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_NOTIFICATION_TYPE_CODE", "Notification type code cannot be null or longer than 50 characters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NOTIFICATION_TYPE_DESCRIPTION_TOO_LONG = MessageCodesRepository.Add("VLD_NOTIFICATION_NOTIFICATION_TYPE_DESCRIPTION_TOO_LONG", "Notification type description cannot be longer than 255 characters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_CANNOT_DELETE_NOTIFICATION_TYPE_NOTIFICATIONS_EXIST = MessageCodesRepository.Add("VLD_NOTIFICATION_CANNOT_DELETE_NOTIFICATION_TYPE_NOTIFICATIONS_EXIST", "Cannot delete Notification Type because Notifications still exist.", MessageCode.enMessageType.Error);


        // NOTIFICATION TEMPLATES

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TEMPLATE = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TEMPLATE", "Notification Template does not exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_LANGUAGE = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_LANGUAGE", "Language does not exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_DELIVERY_CHANNEL = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_DELIVERY_CHANNEL", "Delivery Channel does not exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_TEMPLATE_FORMAT = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_TEMPLATE_FORMAT", "Template Format does not exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_INVALID_TEMPLATE_PARAMETERS = MessageCodesRepository.Add("VLD_NOTIFICATION_INVALID_TEMPLATE_PARAMETERS", "Invalid parameters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_CHANNEL_ID = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_CHANNEL_ID", "Channel ID cannot be null or <= 0.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_LANGUAGE_ID = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_LANGUAGE_ID", "Language ID cannot be null or <= 0.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_ATTACHMENT_PATH = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_ATTACHMENT_PATH", "Attachment path cannot be null or longer than 1000 characters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_PATH_NOT_EXISTS = MessageCodesRepository.Add("VLD_NOTIFICATION_PATH_NOT_EXISTS", "Specified path does not exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_ATTACHMENT_NOT_EXISTS = MessageCodesRepository.Add("VLD_NOTIFICATION_ATTACHMENT_NOT_EXISTS", "Specified attachment does not exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_BAD_TEMPLATE_TITLE = MessageCodesRepository.Add("VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_BAD_TEMPLATE_TITLE", "Template Title cannot be null or longer than 1000 characters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_BAD_TEMPLATE_CONTENT = MessageCodesRepository.Add("VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_BAD_TEMPLATE_CONTENT", "Template Content cannot be null.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_BAD_CREATED_BY = MessageCodesRepository.Add("VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_BAD_CREATED_BY", "Created By cannot be null or longer than 50 characters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_BAD_MODIFIED_BY = MessageCodesRepository.Add("VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_BAD_MODIFIED_BY", "Modified By cannot be null or longer than 50 characters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_REQUIRED_TEMPLATE_PARAMETERS_NOT_USED = MessageCodesRepository.Add("VLD_NOTIFICATION_REQUIRED_TEMPLATE_PARAMETERS_NOT_USED", "Missing required parameters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_LANGUAGE_ISO_CODE = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_LANGUAGE_ISO_CODE", "Language iso code cannot be null.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_INVALID_TEMPLATE_RESOURCES = MessageCodesRepository.Add("VLD_NOTIFICATION_INVALID_TEMPLATE_RESOURCES", "Invalid resources.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_DELETED_NOTIFICATION_TEMPLATE = MessageCodesRepository.Add("VLD_NOTIFICATION_DELETED_NOTIFICATION_TEMPLATE", "Cannot edit a deleted notification template.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_ALREADY_EXISTS = MessageCodesRepository.Add("VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_ALREADY_EXISTS", "Notification Template already exists for the same Notification, Language and Channel.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_NOTE_TOO_LONG = MessageCodesRepository.Add("VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_NOTE_TOO_LONG", "Note must be less than or equal to 250 chars.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_EMPTY_NOTE = MessageCodesRepository.Add("VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_EMPTY_NOTE", "Note cannot be null, empty or white space.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_TEMPLATE_PARAMETERS_CONFLICT = MessageCodesRepository.Add("VLD_NOTIFICATION_TEMPLATE_PARAMETERS_CONFLICT", "One or more parameters are in conflict.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_BAD_FCM_ROOT = MessageCodesRepository.Add("VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_BAD_FCM_ROOT", "FCM JSON is not in the correct format.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_FCM_ROOT_CONTAINS_UNKNOWN_PROPERTIES = MessageCodesRepository.Add("VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_FCM_ROOT_CONTAINS_UNKNOWN_PROPERTIES", "The root object of the FCM JSON can contain only the following properties: data, notification, android, apns, webpush", MessageCode.enMessageType.Error);

        // NOTIFICATION TEMPLATE DRAFTS

        public static readonly MessageCode VLD_NOTIFICATION_TEMPLATE_DRAFT_STATUS_INPUT_NOT_ALLOWED = MessageCodesRepository.Add("VLD_NOTIFICATION_TEMPLATE_DRAFT_STATUS_INPUT_NOT_ALLOWED", "Notification Template Draft Status in input not allowed.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TEMPLATE_DRAFT = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TEMPLATE_DRAFT", "Notification Template Draft does not exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_TEMPLATE_DRAFT_STATUS_NOT_ALLOWED = MessageCodesRepository.Add("VLD_NOTIFICATION_TEMPLATE_DRAFT_STATUS_NOT_ALLOWED", "Notification Template Draft Status not allowed.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_TEMPLATE_DRAFT_STATUS_APPROVING = MessageCodesRepository.Add("VLD_NOTIFICATION_TEMPLATE_DRAFT_STATUS_APPROVING", "Notification Template Draft in Approving Status.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_NOTIFICATION_TEMPLATE_DRAFT_ID = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_NOTIFICATION_TEMPLATE_DRAFT_ID", "Notification Template Draft ID cannot be null or <= 0.", MessageCode.enMessageType.Error);


        // NOTIFICATIONS

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION", "Notification does not exist.", MessageCode.enMessageType.Error);
     
        public static readonly MessageCode VLD_NOTIFICATION_BAD_NOTIFICATION_ID = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_NOTIFICATION_ID", "Notification ID cannot be null.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NOTIFICATION_BAD_DESCRIPTION = MessageCodesRepository.Add("VLD_NOTIFICATION_NOTIFICATION_BAD_DESCRIPTION", "Description cannot be null or longer than 255 characters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NOTIFICATION_BAD_SENDER = MessageCodesRepository.Add("VLD_NOTIFICATION_NOTIFICATION_BAD_SENDER", "Sender cannot be null or longer than 255 characters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NOTIFICATION_BAD_CREATED_BY = MessageCodesRepository.Add("VLD_NOTIFICATION_NOTIFICATION_BAD_CREATED_BY", "Created By cannot be null or longer than 50 characters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NOTIFICATION_BAD_MODIFIED_BY = MessageCodesRepository.Add("VLD_NOTIFICATION_NOTIFICATION_BAD_MODIFIED_BY", "Modified By cannot be null or longer than 50 characters.", MessageCode.enMessageType.Error);
       
        public static readonly MessageCode VLD_NOTIFICATION_CANNOT_DELETE_NOTIFICATION_TEMPLATES_EXIST = MessageCodesRepository.Add("VLD_NOTIFICATION_CANNOT_DELETE_NOTIFICATION_TEMPLATES_EXIST", "Cannot delete Notification because Templates still exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NOTIFICATION_ALREADY_EXISTS = MessageCodesRepository.Add("VLD_NOTIFICATION_NOTIFICATION_ALREADY_EXISTS", "Notification already exists for the same service type and notification type.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_PARAMETER_TYPE = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_PARAMETER_TYPE", "One or more of specified parameter types does not exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NO_ADDRESS_SPECIFIED = MessageCodesRepository.Add("VLD_NOTIFICATION_NO_ADDRESS_SPECIFIED", "No recipient address has been specified.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_ADDRESSES_AND_RECIPIENTS_SPECIFIED = MessageCodesRepository.Add("VLD_NOTIFICATION_ADDRESSES_AND_RECIPIENTS_SPECIFIED", "Addresses and Recipients cannot be both specified.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NOTIFICATION_BAD_MAX_RETRIES = MessageCodesRepository.Add("VLD_NOTIFICATION_NOTIFICATION_BAD_MAX_RETRIES", "Max Retries must be greater than 0 and less or equal to 1000.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_SENDER_DUPLICATE = MessageCodesRepository.Add("VLD_NOTIFICATION_SENDER_DUPLICATE", "You can specify only one Sender for Delivery Provider Type.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_SENDER_CHANNEL_MISMATCH = MessageCodesRepository.Add("VLD_NOTIFICATION_SENDER_CHANNEL_MISMATCH", "Sender must be a valid address according to the delivery channel.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NO_DELIVERY_ADDRESSES = MessageCodesRepository.Add("VLD_NOTIFICATION_NO_DELIVERY_ADDRESSES", "There are no delivery addresses to which to send notification.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_CANNOT_DELETE_NOTIFICATION_IN_UNRELEASED_RELEASE = MessageCodesRepository.Add("VLD_NOTIFICATION_CANNOT_DELETE_NOTIFICATION_IN_UNRELEASED_RELEASE", "Cannot delete Notifications in unreleased releases.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_QUEUE = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_QUEUE", "Queue does not exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_PROVIDER_SENDER_DUPLICATE = MessageCodesRepository.Add("VLD_NOTIFICATION_PROVIDER_SENDER_DUPLICATE", "You can specify only one Sender for Delivery Provider Type and Language.", MessageCode.enMessageType.Error);


        // PARAMETERS

        public static readonly MessageCode VLD_NOTIFICATION_BAD_PARAMETER_ID = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_PARAMETER_ID", "Parameter id cannot be null or <= 0.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_PARAMETER_NAME = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_PARAMETER_NAME", "Parameter name cannot be null, empty or longer than 50 characters and can contain only alphanumeric characters or underscore.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_PARAMETER_VALUE = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_PARAMETER_VALUE", "The value of the '{0}' parameter doesn't conform to its type.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_DUPLICATED_PARAMETER_NAME = MessageCodesRepository.Add("VLD_NOTIFICATION_DUPLICATED_PARAMETER_NAME", "Duplicated parameter's names are not allowed.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_PARAMETER = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_PARAMETER", "Parameter does not exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_UNMANAGED_PARAMETER_DEPTH_LEVEL = MessageCodesRepository.Add("VLD_NOTIFICATION_UNMANAGED_PARAMETER_DEPTH_LEVEL", "Manage only one depth level for array parameters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_MISSING_PARENT_PARAMETER = MessageCodesRepository.Add("VLD_NOTIFICATION_MISSING_PARENT_PARAMETER", "Cannot find parent parameter for '{0}'.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_ARRAY_PARAMETER_NO_CHILD = MessageCodesRepository.Add("VLD_NOTIFICATION_ARRAY_PARAMETER_NO_CHILD", "Array parameters must have at least one child parameter.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_UNMANAGED_CHILD_PARAMETER_TYPE = MessageCodesRepository.Add("VLD_NOTIFICATION_UNMANAGED_CHILD_PARAMETER_TYPE", "Unmanaged parameter type for child array parameter. Parameter types allowed are String (1), Int (2), DateTime (3) or Decimal (4).", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_ARRAY_PARAMETER_VALUE = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_ARRAY_PARAMETER_VALUE", "The value for parameter '{0}' must be a valid array.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_MISSING_CHILD_ARRAY_PARAMETER = MessageCodesRepository.Add("VLD_NOTIFICATION_MISSING_CHILD_ARRAY_PARAMETER", "Missing one or more mandatory child array parameters for parameter '{0}'.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_CHILD_ARRAY_PARAMETER = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_CHILD_ARRAY_PARAMETER", "One or more child array parameters for parameter '{0}' do not exist.", MessageCode.enMessageType.Error);        

        // RESOURCE

        public static readonly MessageCode VLD_NOTIFICATION_RESOURCE_ALREADY_EXISTS = MessageCodesRepository.Add("VLD_NOTIFICATION_RESOURCE_ALREADY_EXISTS", "Resource already exists.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_RESOURCE = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_RESOURCE", "Resource does not exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_RESOURCE_ID = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_RESOURCE_ID", "Resource ID cannot be null or <= 0.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_RESOURCE_NAME = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_RESOURCE_NAME", "Resource name cannot be null, empty or longer than 50 characters and can contain only alphanumeric characters, underscore, dash or dot.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_RESOURCE_URL = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_RESOURCE_URL", "Resource url cannot be null or longer than 1000 characters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_RESOURCE_NAMES_CANNOT_BE_NULL = MessageCodesRepository.Add("VLD_NOTIFICATION_RESOURCE_NAMES_CANNOT_BE_NULL", "Resource name list cannot be null or empty.", MessageCode.enMessageType.Error);


        // FILES

        public static readonly MessageCode VLD_NOTIFICATION_BAD_NR_OF_FILES_SENT = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_NR_OF_FILES_SENT", "One file per request must be sent.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_FILE_MIME_MISMATCH = MessageCodesRepository.Add("VLD_NOTIFICATION_FILE_MIME_MISMATCH", "File's content type doesn't match extension's mime type.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_USED_ATTACHMENT = MessageCodesRepository.Add("VLD_NOTIFICATION_USED_ATTACHMENT", "Specified attachment has already been used.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_EXPIRED_ATTACHMENT = MessageCodesRepository.Add("VLD_NOTIFICATION_EXPIRED_ATTACHMENT", "Specified attachment has expired.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_MISSING_ATTACHMENT_PERMISSIONS = MessageCodesRepository.Add("VLD_NOTIFICATION_MISSING_ATTACHMENT_PERMISSIONS", "You do not have permission to use specified attachment.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_EXCEEDED_MAIL_SIZE = MessageCodesRepository.Add("VLD_NOTIFICATION_EXCEEDED_MAIL_SIZE", "The size of specified attachments exceed max mail size.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_EXCEEDED_FILE_SIZE = MessageCodesRepository.Add("VLD_NOTIFICATION_EXCEEDED_FILE_SIZE", "The size of the attachment exceeds max file size.", MessageCode.enMessageType.Error);


        // RELEASE

        public static readonly MessageCode VLD_NOTIFICATION_RELEASE_NAME_ALREADY_EXISTS = MessageCodesRepository.Add("VLD_NOTIFICATION_RELEASE_NAME_ALREADY_EXISTS", "Release already exists for the same name.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_RELEASE = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_RELEASE", "Release does not exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_RELEASE_NOTIFICATION = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_RELEASE_NOTIFICATION", "Release notification does not exist.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NOT_ALLOWED_RELEASE_STATUS = MessageCodesRepository.Add("VLD_NOTIFICATION_NOT_ALLOWED_RELEASE_STATUS", "Release must be in \"Developing\" status.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_INVALID_RELEASE_STATUS = MessageCodesRepository.Add("VLD_NOTIFICATION_INVALID_RELEASE_STATUS", "Release status id can only have the following values: null, 1, 2.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_RELEASE_ID = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_RELEASE_ID", "Release id cannot be null or <= 0.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_RELEASE_NOTIFICATION_ID = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_RELEASE_NOTIFICATION_ID", "Release notification id cannot be null or <= 0.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_RELEASE_NAME = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_RELEASE_NAME", "Release name cannot be null, empty or longer than 100 characters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_RELEASE_NOTIFICATION_ALREADY_EXISTS = MessageCodesRepository.Add("VLD_NOTIFICATION_RELEASE_NOTIFICATION_ALREADY_EXISTS", "Release notification already exists for the same service type and notification type.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_RELEASE_NOTIFICATION_ALREADY_IN_UNRELEASED_RELEASE = MessageCodesRepository.Add("VLD_NOTIFICATION_RELEASE_NOTIFICATION_ALREADY_IN_UNRELEASED_RELEASE", "There is already a release notification with the same service type and notification type in another unreleased release.", MessageCode.enMessageType.Error);

        //MasterTemplates
        public static readonly MessageCode VLD_NOTIFICATION_BAD_MASTER_TEMPLATE_ID = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_MASTER_TEMPLATE_ID", "Master Template id cannot be null or <= 0.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_MASTER_TEMPLATE_BAD_NAME = MessageCodesRepository.Add("VLD_NOTIFICATION_MASTER_TEMPLATE_BAD_NAME", "Master Template name cannot be null or longer than 50 characters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_MASTER_TEMPLATE_BAD_DESCRIPTION = MessageCodesRepository.Add("VLD_NOTIFICATION_MASTER_TEMPLATE_BAD_DESCRIPTION", "Master Template description cannot be null or longer than 255 characters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_MASTER_TEMPLATE_BAD_TEMPLATE_CONTENT = MessageCodesRepository.Add("VLD_NOTIFICATION_MASTER_TEMPLATE_BAD_TEMPLATE_CONTENT", "Master Template content cannot be null, must contain exactly one {CONTENT} placeholder and cannot contain parameters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_MASTER_TEMPLATE = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_MASTER_TEMPLATE", "Master Template does not exist.", MessageCode.enMessageType.Error);

        //Snippets
        public static readonly MessageCode VLD_NOTIFICATION_BAD_SNIPPET_ID = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_SNIPPET_ID", "Snippet id cannot be null or <= 0.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_SNIPPET_BAD_NAME = MessageCodesRepository.Add("VLD_NOTIFICATION_SNIPPET_BAD_NAME", "Snippet name cannot be null or longer than 50 characters. It must be made of letters, digits or underscores.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_SNIPPET_BAD_DESCRIPTION = MessageCodesRepository.Add("VLD_NOTIFICATION_SNIPPET_BAD_DESCRIPTION", "Snippet description cannot be null or longer than 255 characters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_SNIPPET_BAD_TEXT = MessageCodesRepository.Add("VLD_NOTIFICATION_SNIPPET_BAD_TEXT", "Snippet text cannot be null and cannot contain neither parameters nor resources nor other snippets.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_INVALID_SNIPPET_PARAMETERS = MessageCodesRepository.Add("VLD_NOTIFICATION_INVALID_SNIPPET_PARAMETERS", "One or more Snippets have invalid number of Parameters.", MessageCode.enMessageType.Error);

        //UserDevice (Push)
        public static readonly MessageCode VLD_NOTIFICATION_BAD_DEVICE_ID = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_DEVICE_ID", "Device id cannot be null or empty.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_DEVICE_ID_TOO_LONG = MessageCodesRepository.Add("VLD_NOTIFICATION_DEVICE_ID_TOO_LONG", "Device id must be shorter than 256 characters. Current len: {0}.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_USER = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_USER", "User cannot be null, whitespace only or longer than 100 characters.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_BAD_TOPIC_NAME = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_TOPIC_NAME", "Topic name cannot be null or empty.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_CONNECTED_USERDEVICES = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_CONNECTED_USERDEVICES", "There are no connected User Devices.", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_NOTIFICATION_NON_EXISTING_PUSH_PROVIDER = MessageCodesRepository.Add("VLD_NOTIFICATION_NON_EXISTING_PUSH_PROVIDER", "Provider name does not exist.", MessageCode.enMessageType.Error);


        //Queue
        public static readonly MessageCode VLD_NOTIFICATION_BAD_QUEUE_ID = MessageCodesRepository.Add("VLD_NOTIFICATION_BAD_QUEUE_ID", "Queue id cannot be null or <= 0.", MessageCode.enMessageType.Error);

    }
}
