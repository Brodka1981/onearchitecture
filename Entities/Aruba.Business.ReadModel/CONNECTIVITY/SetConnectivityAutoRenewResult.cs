using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class SetConnectivityAutoRenewResult
    {
        public ConnectivityType ConnectivityType { get; set; }
        public int ServiceId { get; set; }
        public string Login { get; set; }
        public bool Success { get; set; }
        public bool SendMail { get; set; }
    }
}