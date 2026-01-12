using System;
using Aruba.Business.ReadModel;


namespace Aruba.Business.ReadModel
{
    public class MyDatacenterModuleToAutoRenew
    {
        public Enums.MyDatacenterModuleType ServiceType { get; set; }
        public int ServiceId { get; set; }
        public DateTime ExpireDate { get; set; }
        public int FrequencyDuration { get; set; }
        public int? OrderIdNotPaid { get; set; }
        public string ServiceName { get; set; }
        public string UserName { get; set; }
        public int CustomerId { get; set; }
        public Enums.DeviceType DeviceType { get; set; }
        public string CloudDcsUsername { get; set; }
    }
}
