namespace Aruba.Business.ReadModel
{
    public class AuthLoginCerberoResult
    {
        public string Token { get; set; }
        public bool? IsPasswordChangeSuggested { get; set; }
    }
}