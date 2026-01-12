using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class UserAuthData
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public string CompanyCode { get; set; }
        public string Provider { get; set; }

        public bool? IncludePermissions { get; set; }

        public List<string> RequiredBrandCodes { get; set; }
        public List<int> RequiredSubjectTypes { get; set; }
        public List<string> RequiredRoles { get; set; }
        public List<KeyValuePair<string, string>> Requirements { get; set; }


        public UserAuthSsoToken GetUserAuthSsoToken(string cerberoToken, string providerLogin = null)
        {
            var userAuthToken = new UserAuthSsoToken();

            userAuthToken.Login = Login;
            userAuthToken.CerberoToken = cerberoToken;
            userAuthToken.CompanyCode = CompanyCode;
            userAuthToken.Provider = Provider;
            userAuthToken.ProviderLogin = providerLogin;
            //userAuthToken.RequiredBrandCodes = RequiredBrandCodes;
            //userAuthToken.RequiredSubjectTypes = RequiredSubjectTypes;
            //userAuthToken.RequiredRoles = RequiredRoles;

            return userAuthToken;
        }
    }

}
