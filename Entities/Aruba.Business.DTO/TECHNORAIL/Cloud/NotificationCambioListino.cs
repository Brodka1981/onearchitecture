using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class NotificationCambioListino
    {
        public List<ContractCambioListino> Contracts { get; set; }
        public string AdditionalTextIT { get; set; }
        public string AdditionalTextEN { get; set; }
    }

    public class ContractCambioListino
    {
        public string Language { get; set; }
        public string Email { get; set; }
        public string ContractCode { get; set; }
    }

    public class CambioListinoNotificationResult
    {
        public Dictionary<int,string> NotificationsSent { get; set; }
        public int TotalNotificationsToSend { get; set; }
    }
}
