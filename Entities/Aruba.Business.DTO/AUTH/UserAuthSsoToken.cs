using System;
using System.Text;

namespace Aruba.Business.DTO
{
    public class UserAuthSsoToken
    {
        public string Login { get; set; }
        public string CerberoToken { get; set; }
        public string CompanyCode { get; set; }
        public string Provider { get; set; }
        public string ProviderLogin { get; set; }

        public string RequestImpersonationLogin { get; set; }

        //public List<string> RequiredBrandCodes { get; set; }
        //public List<int> RequiredSubjectTypes { get; set; }
        //public List<string> RequiredRoles { get; set; }

        public UserAuthData GetUserAuthData(UserAuthData userAuthDataPar = null)
        {
            var userAuthData = new UserAuthData();

            userAuthData.Login = Login;
            userAuthData.CompanyCode = CompanyCode;
            userAuthData.Provider = Provider;
            //userAuthData.RequiredBrandCodes = RequiredBrandCodes;
            //userAuthData.RequiredSubjectTypes = RequiredSubjectTypes;
            //userAuthData.RequiredRoles = RequiredRoles;

            if (userAuthDataPar != null)
            {
                userAuthData.RequiredBrandCodes = userAuthDataPar.RequiredBrandCodes;
                userAuthData.RequiredSubjectTypes = userAuthDataPar.RequiredSubjectTypes;
                userAuthData.RequiredRoles = userAuthDataPar.RequiredRoles;
                userAuthData.IncludePermissions = userAuthDataPar.IncludePermissions;
                userAuthData.Requirements = userAuthDataPar.Requirements;
            }

            return userAuthData;
        }

        public string FormatSsoToken()
        {
            var json = JsonSerializer.ObjectToString(this);
            var jsonBase64 = Convert.ToBase64String(Encoding.Default.GetBytes(json));
            return jsonBase64;

            //CRYPTED VERSION
            //var json = JsonSerializer.ObjectToString(this);
            //return json.Encrypt();
        }

        public static UserAuthSsoToken FromSsoToken(string ssoToken)
        {
            ssoToken = Encoding.ASCII.GetString(Convert.FromBase64String(ssoToken));
            return JsonSerializer.StringToObject<DTO.UserAuthSsoToken>(ssoToken);

            //CRYPTED VERSION
            //var json = ssoToken.Decrypt();
            //return JsonSerializer.StringToObject<UserAuthSsoToken>(json);
        }
    }
}
