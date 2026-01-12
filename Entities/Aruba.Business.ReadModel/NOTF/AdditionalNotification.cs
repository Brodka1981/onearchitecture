namespace Aruba.Business.ReadModel
{
    public class AdditionalNotificationInfo : NotificationInfo
    {
        public bool MustHavePrvCons { get; set; }
        public string ValidIf { get; set; }
        public string NotValidIf { get; set; }
    }
}
