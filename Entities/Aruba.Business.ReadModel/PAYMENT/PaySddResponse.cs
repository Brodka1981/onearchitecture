using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PaySddResponse
    {

        public System.Nullable<System.Guid> CBA_Transation_ID { get; set; }

        public MerchantActionResponse MerchantAction { get; set; }

        public System.Nullable<int> ProviderPayCode { get; set; }

        public class MerchantActionResponse
        {
            public System.Runtime.Serialization.ExtensionDataObject ExtensionData { get; set; }

        }
    }
}
