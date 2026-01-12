using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.Office365;
using Aruba.Interfaces.Office365.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Office365.Provisioning
{
    public static class MicrosoftOnlineHelper
    {
        public static string GetMicrosoftRefreshTokenUrl(string redirectUri)
        {
            var partnerTenantId = ConfigurationManager.AppSettings["ManagingPartnerTenantId"];
            var applicationId = ConfigurationManager.AppSettings["PartnerCenterNativeAppId"];

            return PartnerCenterUtil.GetRefreshTokenUrl(partnerTenantId, applicationId, redirectUri);
        }

        public static string GetMicrosoftRefreshToken(string authorizationCode, string redirectUri)
        {
            var partnerTenantId = ConfigurationManager.AppSettings["ManagingPartnerTenantId"];
            var applicationId = ConfigurationManager.AppSettings["PartnerCenterNativeAppId"];
            var applicationSecret = ConfigurationManager.AppSettings["PartnerCenterNativeAppSecret"];

            return PartnerCenterUtil.GetRefreshToken(partnerTenantId, applicationId, applicationSecret, authorizationCode, redirectUri).Result.Item1;
        }

        public static void CreateMicrosoftRefreshToken(string refreshToken, UserContext userContext)
        {
            // test refresh token
            var credentials = new PartnerAppAndUserCredentials
            {
                PartnerTenantId = ConfigurationManager.AppSettings["ManagingPartnerTenantId"],
                ApplicationId = ConfigurationManager.AppSettings["PartnerCenterNativeAppId"],
                ApplicationSecret = ConfigurationManager.AppSettings["PartnerCenterNativeAppSecret"],
                RefreshToken = refreshToken,
            };

            new Office365Provisioning(credentials, null);

            // save
            var deliveryModelInterface = new DELIVERY_ModelInterface(userContext);
            deliveryModelInterface.CreateOffice365RefreshToken(refreshToken, false, DateTime.Now, userContext.UserName);
        }

    }
}
