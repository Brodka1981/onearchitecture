namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly3.Entities
{
    public class LoginResponse
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public string refresh_token { get; set; }
        public int expires_in { get; set; }
        public string scope { get; set; }
        public bool change_password { get; set; }
        public string sub { get; set; }
        public string[] channels { get; set; }
        public string nature { get; set; }
        public string provider { get; set; }
        public string user_id { get; set; }
        public string ip { get; set; }
        public string iss { get; set; }
        public string locale { get; set; }
        public string status { get; set; }
        public string jti { get; set; }
    }
}
