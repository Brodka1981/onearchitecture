using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ProcessDisconoscimentoQueueResponse
    {
        public int NumNotificationsSent { get { return Details != null ? Details.Where(d => d.NotificationSent == true).Count() : 0; } }
        public int NumNotificationsNotSent { get { return Details != null ? Details.Where(d => d.NotificationSent == false).Count() : 0; } }
        public int NumErrors { get { return Details != null ? Details.Where(d => !string.IsNullOrWhiteSpace(d.Error)).Count() : 0; } }
        public List<ProcessDisconoscimentoQueueResponseDetail> Details { get; set; }        
    }

    public class ProcessDisconoscimentoQueueResponseDetail
    {
        public Guid GuidChange { get; set; }
        public bool NotificationSent { get; set; }
        public bool RequestExpired { get; set; }
        public string Error { get; set; }
    }
}
