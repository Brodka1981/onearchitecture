using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class ManageServicesToNotifyRequest
    {
        public List<ReadModel.ServiceToNotify> ServicesToNotify { get; set; }
        public string UserDataSourceIdentifier { get; set; }
        public int UserDataSourceType { get; set; }
        public List<ReadModel.ServiceExpiryConfigurationRecipient> Recipients { get; set; }
    }
}
