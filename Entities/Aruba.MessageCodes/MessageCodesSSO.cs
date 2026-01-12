namespace Aruba
{
    public static class MessageCodesSSO
    {
        public static MessageCode ERR_GET_SSO_TOKEN_FAILED = new MessageCode("ERR_GET_SSO_TOKEN_FAILED", "Error encountered while trying get SSO Token", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GET_SSO_SESSIONID_FAILED = new MessageCode("ERR_GET_SSO_SESSIONID_FAILED", "Error encountered while trying get SSO SessionID for WebMail for {0} - error: {1}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GET_SSO_TOKEN_FAILED_NOAUTH = new MessageCode("ERR_GET_SSO_TOKEN_FAILED_NOAUTH", "Error encountered while trying get SSO Token, no authorized", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GET_SSO_INVALID_TYPE = new MessageCode("ERR_GET_SSO_INVALID_TYPE", "Invalid SSO Type, not found", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GET_SSO_INVALID_PARAMETER = new MessageCode("ERR_GET_SSO_INVALID_PARAMETER", "Invalid parameter {0}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GET_SSO_CRYPT_FAILED = new MessageCode("ERR_GET_SSO_CRYPT_FAILED", "Unabel to create crypt", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GET_SSO_TOKEN_MISSING_PARAMETER = new MessageCode("ERR_GET_SSO_TOKEN_MISSING_PARAMETER", "Missing parameter", MessageCode.enMessageType.Error);

        public static MessageCode ERR_GET_SSO_TOKEN_USER_NOT_EXIST = new MessageCode("ERR_GET_SSO_TOKEN_USER_NOT_EXIST", "Unable to create SSO token, user not exist", MessageCode.enMessageType.Error);

        public static MessageCode ERR_SSO_MIGRATIONAPI_REQUESTFAILURE = new MessageCode("ERR_SSO_MIGRATIONAPI_REQUESTFAILURE", "Unable to send request to MigrationApi endpoint '{0}'. See Details.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SSO_MIGRATIONAPI_AUTHREQUESTFAILURE = new MessageCode("ERR_SSO_MIGRATIONAPI_AUTHREQUESTFAILURE", "Error encountered during authentication request.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_SSO_MIGRATIONAPI_RESPONSEERROR = new MessageCode("ERR_SSO_MIGRATIONAPI_RESPONSEERROR", "MigrationApi endpoint '{0}' returned status code {2} with error: {4}; Request: {1}; Response: {3}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ARUBACORESSO_USERTOKEN_REQUESTFAILURE = new MessageCode("ERR_ARUBACORESSO_USERTOKEN_REQUESTFAILURE", "Unable to send request to Keycloak endpoint '{0}'. See Details.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ARUBACORESSO_USERTOKEN_GENERALFAILURE = new MessageCode("ERR_ARUBACORESSO_USERTOKEN_GENERALFAILURE", "Unable to get token from Keycloak.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ARUBACORESSO_USERTOKEN_INVALIDRESPONSE_INVALIDGRANT = new MessageCode("ERR_ARUBACORESSO_USERTOKEN_INVALIDRESPONSE_INVALIDGRANT", "Invalid user credentials to get token. Error: {0}. Error description: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ARUBACORESSO_USERTOKEN_INVALIDRESPONSE_GENERAL = new MessageCode("ERR_ARUBACORESSO_USERTOKEN_INVALIDRESPONSE_GENERAL", "Invalid response while getting token. Error: {0}. Error description: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ARUBACORESSO_USERTOKEN_RESPONSEPARSEFAILURE = new MessageCode("ERR_ARUBACORESSO_USERTOKEN_RESPONSEPARSEFAILURE", "Error encountered while parsing response content: {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ARUBACORESSO_USERTOKEN_RESPONSEERROR = new MessageCode("ERR_ARUBACORESSO_USERTOKEN_RESPONSEERROR", "Error encountered while reading content from response.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ARUBACORESSO_CERBERO_FAILURE = new MessageCode("ERR_ARUBACORESSO_CERBERO_FAILURE", "Unable to get password from Cerbero. Result: {0}, Message: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ARUBACORESSO_CERBERO_REQUESTFAILURE = new MessageCode("ERR_ARUBACORESSO_CERBERO_REQUESTFAILURE", "Error encountered while sending request to Cerbero: GetCerberoPassword().", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ARUBACORESSO_GENERALFAILURE = new MessageCode("ERR_ARUBACORESSO_GENERALFAILURE", "General error occured during get access token for ACU SSO.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ARUBACORESSO_MIGRATION_RESULTNOTSUCCESSFUL = new MessageCode("ERR_ARUBACORESSO_MIGRATION_RESULTNOTSUCCESSFUL", "User wasn't successful migrated. Model details: {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ARUBACORESSO_MIGRATION_CONSUMERFATALERROR = new MessageCode("ERR_ARUBACORESSO_MIGRATION_CONSUMERFATALERROR", "Inner fatal error occured in consumer during waiting for message.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ARUBACORESSO_MIGRATION_CONSUMERINITFATALERROR = new MessageCode("ERR_ARUBACORESSO_MIGRATION_CONSUMERINITFATALERROR", "Inner fatal error occured in consumer during initialization. See details. Code: {0}. Reason: {1}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ARUBACORESSO_MIGRATION_CONSUMERINITGENERICERROR = new MessageCode("ERR_ARUBACORESSO_MIGRATION_CONSUMERINITGENERICERROR", "Error encountered while initialize consumer.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ARUBACORESSO_MIGRATION_CONSUMERGENERICERROR = new MessageCode("ERR_ARUBACORESSO_MIGRATION_CONSUMERGENERICERROR", "Error encountered while consume messages from topic.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ARUBACORESSO_MIGRATION_RESULTTIMEOUTEXCEEDED = new MessageCode("ERR_ARUBACORESSO_MIGRATION_RESULTTIMEOUTEXCEEDED", "Timeout occured while consume messages from topic", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ARUBACORESSO_MIGRATION_CONSUMERINITTIMEOUTEXCEEDED = new MessageCode("ERR_ARUBACORESSO_MIGRATION_CONSUMERINITTIMEOUTEXCEEDED", "Timeout occured during consumer initialization. Details: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ACU_DESTINATION_ERROR = new MessageCode("ERR_ACU_DESTINATION_ERROR", "Error found in table. Details: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_ACU_CIAMTOKEN_ERROR = new MessageCode("ERR_ACU_CIAMTOKEN_ERROR", "Error get access token . Details: {0}", MessageCode.enMessageType.Error);
    }
}