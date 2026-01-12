using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public static class MessageCodeAuthentication
    {
        public static MessageCode ERR_AUTHENTICATION_PASSWORD_RESET_DETAILS_FETCH_FAILED = new MessageCode("ERR_AUTHENTICATION_PASSWORD_RESET_DETAILS_FETCH_FAILED", "Error encountered while retrieving password reset details.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_AUTHENTICATION_PASSWORD_CHANGE_DETAILS_FETCH_FAILED = new MessageCode("ERR_AUTHENTICATION_PASSWORD_CHANGE_DETAILS_FETCH_FAILED", "Error encountered while retrieving password change details.", MessageCode.enMessageType.Error);

        public static MessageCode AUTHENTICATION_LOGIN_KO = new MessageCode("AUTHENTICATION_LOGIN_KO", "Authentication error", MessageCode.enMessageType.Error);
        public static MessageCode ERR_AUTHENTICATION_IDANAGRAFICA_AND_CUSTOMERID_MISMATCH = new MessageCode("ERR_AUTHENTICATION_IDANAGRAFICA_AND_CUSTOMERID_MISMATCH", "Error encountered while validate password reset detail. IdAnagrafica and CustomerID are mismatched", MessageCode.enMessageType.Error);

        public static MessageCode ERR_AUTHENTICATION_RESET_PASSWORD_FAILED = new MessageCode("ERR_AUTHENTICATION_RESET_PASSWORD_FAILED", "Error encountered while trying to reset password.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_AUTHENTICATION_CHANGE_PASSWORD_FAILED = new MessageCode("ERR_AUTHENTICATION_CHANGE_PASSWORD_FAILED", "Error encountered while trying to change password.", MessageCode.enMessageType.Error);
        
        public static MessageCode VLD_AUTHENTICATION_PASSWORD_CHANGE_DETAILS_REQUIRED = new MessageCode("VLD_AUTHENTICATION_PASSWORD_CHANGE_DETAILS_REQUIRED", "Password change details is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_AUTHENTICATION_PASSWORD_RESET_DETAILS_REQUIRED = new MessageCode("VLD_AUTHENTICATION_PASSWORD_RESET_DETAILS_REQUIRED", "Password reset details is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_AUTHENTICATION_CUSTOMERID_GT_ZERO = new MessageCode("VLD_AUTHENTICATION_CUSTOMERID_GT_ZERO", "CustomerID should be greater than zero.", MessageCode.enMessageType.Error);
    }
}
