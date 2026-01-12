using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ServiceToNotify
    {
        public int ServiceID { get; set; }
        public int ServiceType { get; set; }
        public DateTime ExpireDate { get; set; }
        public string ServiceName { get; set; }
        public int IDAnagrafica { get; set; }
        public string Login { get; set; }
        public string NomeTabServizio { get; set; }
        public ServiceToNotifyHistoryDetail HistoryDetail { get; set; }
    }

    public class ServiceToNotifyHistoryDetail
    {
        public int HistoryDetailId { get; set; }
        public bool AlreadySentToNotification { get; set; }
        public string Address { get; set; }
    }
}
