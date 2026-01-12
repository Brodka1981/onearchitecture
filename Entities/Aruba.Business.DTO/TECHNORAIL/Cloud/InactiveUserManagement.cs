using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class InactiveUserManagement
    {
        public const string FlowType_ExtraCredit = "ExtraCredit";
        public const string FlowType_UserInactivity = "UserInactivity";
        public const string FlowType_FirstAccessUser = "FirstAccessUser";
        public const string FlowType_UserSuspended = "UserSuspended";
        public const string FlowType_Autorecharge = "Autorecharge";

        public string FlowType { get; set; }
    }
}
