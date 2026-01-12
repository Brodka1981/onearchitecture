using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerModifiedData
    {
        public int CustomerId { get; set; }
        public string CommLanguage { get; set; }
        public int OldCustomerLogId { get; set; }
        public string OldEmail { get; set; }
        public string OldCell { get; set; }
        public string NewEmail { get; set; }
        public string NewCell { get; set; }
        public string LoginChange { get; set; }
        public DateTime? DataChange { get; set; }
        public string IpChange { get; set; }
        public string DeviceChange { get; set; }
        public string PublicUrl { get; set; }
        public bool NotificationJustSent { get; set; }
        public bool DisconoscimentoJustDone { get; set; }
        public bool DisconoscimentoLinkExpired { get; set; }
    }
}
