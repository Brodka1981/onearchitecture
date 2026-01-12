namespace Aruba.Business.Notifications.Model.DeliveryProvider
{
    //TODO + HMS Cambiare il provider config
    public class FCMProviderConfig : PushProviderConfigBase //: IDeliveryProviderConfig
    {
        protected override string[] RequiredFields => new[]
        {
        "type", "project_id", "private_key_id", "private_key",
        "client_email", "client_id", "auth_uri", "token_uri",
        "auth_provider_x509_cert_url", "client_x509_cert_url"
        };


        public SecureString ServerKey { get; set; }


        protected override bool ValidateCustomFields()
        {
            return ServerKey != null;
        }


        public static FCMProviderConfig ParseConfig(string config)
        {
            return JsonSerializer.StringToObject<FCMProviderConfig>(config);
        }
    }
}
