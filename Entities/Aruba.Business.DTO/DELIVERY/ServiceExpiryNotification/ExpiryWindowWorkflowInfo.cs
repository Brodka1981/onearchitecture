using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ExpiryWindowWorkflowInfo
    {
        public string ProductCode { get; set; }
        public int ProductType { get; set; }
        public string ProductTypeTag { get; set; }
        public string ChannelType { get; set; }
        public System.Guid WindowID { get; set; }
        public string LanguageCode { get; set; }
        public int Threshold { get; set; }
        public int? Duration { get; set; }
        public string ServiceDataSourceIdentifier { get; set; }
        public int ServiceDataSourceType { get; set; }
        public string UserDataSourceIdentifier { get; set; }
        public int UserDataSourceType { get; set; }
        public List<ReadModel.ServiceExpiryConfigurationRecipient> Recipients { get; set; }
    }
}
