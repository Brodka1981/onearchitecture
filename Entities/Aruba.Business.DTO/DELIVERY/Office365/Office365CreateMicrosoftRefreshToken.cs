
namespace Aruba.Business.DTO
{
    public class Office365CreateMicrosoftRefreshToken
    {
        public string RedirectUri { get; set; }
        public SecureString AuthorizationCode { get; set; }
    }

    public class Office365CreateMicrosoftRefreshTokenResult
    {

    }
}
