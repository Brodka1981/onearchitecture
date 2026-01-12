using Aruba.Interfaces.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.WebApi.Common
{
    public class Consts
    {
        public static readonly string TOKEN_EXPIRY = "TokenExpiry";
        public static readonly string CERBERO_USER_NAME = "CerberoUserName";
        public static readonly string CERBERO_USER_PASSWORD = "CerberoUserPassword";

        public static readonly int Aruba_CerberoCompanyId = 1;
    }

    public class HttpContextKeys
    {
        public const string USERCONTEXT = "USERCONTEXT";
        public const string USERAUTHSSOTOKEN = "USERAUTHSSOTOKEN";
        public const string MSGPROVIDER = "MSGPROVIDER";
        public const string MESSAGEID = "MESSAGEID";
        public const string AUTHCACHEUSED = "AUTHCACHEUSED";
    }
}
