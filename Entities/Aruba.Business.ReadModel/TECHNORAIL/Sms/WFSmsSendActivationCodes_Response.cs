using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class WFSmsSendActivationCodes_Response
    {
        public List<WFSmsSendActivationCodes_Response_ProfilesProcessed> ProfileProcessed { get; set; }

        public WFSmsSendActivationCodes_Response()
        {
            ProfileProcessed = new List<WFSmsSendActivationCodes_Response_ProfilesProcessed>();
        }

        public class WFSmsSendActivationCodes_Response_ProfilesProcessed
        {
            public string UsernameMobyt { get; set; }
            public int IDSmsMobyt { get; set; }
            public int IDLogin { get; set; }

            //public bool Is... { get; set; }
            //public DateTime Date { get; set; }
            public string NotificationMessage { get; set; }
            public string Error { get; set; }
            public bool Success { get; set; }
        }

    }
}
