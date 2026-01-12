namespace Aruba.Business.ReadModel
{
    public class SmsPassword
    {
        public int SmsMobytId { get; set; }
        public string Password { get; set; }
        public bool IsPasswordEncrypted { get; set; }
    }
}