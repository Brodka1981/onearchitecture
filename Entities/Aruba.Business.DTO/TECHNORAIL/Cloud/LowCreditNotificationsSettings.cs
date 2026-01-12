using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class LowCreditNotificationsSettings
    {
        public int PageSize { get; set; }
        public int DaysNumber { get; set; }
        public string NotificationType { get; set; }
        public string NewsTemplates { get; set; }
        public string NewsTemplatesForAutorecharge { get; set; }
    }
}
