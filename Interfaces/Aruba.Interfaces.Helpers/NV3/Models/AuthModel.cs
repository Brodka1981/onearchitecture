using Newtonsoft.Json;

namespace Aruba.Interfaces.Helpers.NV3
{
    public class AuthRequest
    {
        public string Login { get; private set; }
        public string Password { get; private set; }
        public string CompanyCode { get; private set; }

        public AuthRequest(string login, string password, string companyCode)
        {
            Login = login;
            Password = password;
            CompanyCode = companyCode;
        }

        public AuthRequest(AuthRequest authRequest, bool isObfuscate)
        {
            Login = authRequest.Login;
            CompanyCode = authRequest.CompanyCode;
            Password = !isObfuscate ? authRequest.Password : "<hidden>";
        }

        private string Serialize(bool hidePassword)
        {
            AuthRequest ar = new AuthRequest(this, hidePassword);
            return JsonConvert.SerializeObject(ar);
        }

        public string SerializeToRequest() => Serialize(false);

        public string SerializeToLog() => Serialize(true);
    }

    public class AuthResponse
    {
        public string SsoToken { get; set; }
    }
}