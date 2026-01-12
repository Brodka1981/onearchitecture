using Aruba.Business.DTO.Enums;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class SendMailForMyDatacenterAutoRenewParameter
    {
        public NotificationType NotificationType { get; set; }
        public string UserName { get; set; }        
        public int CustomerID { get; set; }
        public MyDatacenterAutoRenewModuleType MyDcRenewType { get; set; }
        public int ServiceId { get; set; }
        public string UniqueContextCode { get; set; }
        public List<PostNotificationEventParameter> NotificationEventParameters { get; set; }
    }
}
