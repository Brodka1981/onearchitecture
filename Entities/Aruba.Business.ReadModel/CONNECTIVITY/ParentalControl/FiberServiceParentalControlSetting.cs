using Aruba.Business.ReadModel.Enums;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceParentalControlSetting
    {
        public int? SettingId { get; set; }
        public ServiceStatuses Status { get; set; }
        public int? DnsServerId { get; set; }
        public List<int> FilterIds { get; set; }
    }
}