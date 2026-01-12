namespace Aruba.Business.ReadModel
{
    public class ServerGroupDetailsInfo : ServerBaseInfo
    {
        public int ServerCount { get; set; }
        public int ManagedServersCount { get; set; }
        public bool AutomaticRenew { get; set; }
        public bool IsAutomaticallyRenewed { get; set; }
        public bool Renewable { get; set; }
    }
}