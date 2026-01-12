using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsDedicatedServerDetailsInfo : DedicatedServerDetailsInfo
    {
        public CloudDcsServerStatus CloudDcsServerStatus { get; set; }
    }
}