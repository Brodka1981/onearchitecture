using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class OFOutgoingMigrationCheckSessionNotice
    {
        public string OperatorCodeRecipient { get; set; }
        public string OperatorCodeWholesale { get; set; }
        public string OrderCodeWholesale { get; set; }
        public string NotificationId { get; set; }
        public DateTime NotificationDate { get; set; }
        public string SessionCode { get; set; }
        public string CorCode { get; set; }
        public string Note { get; set; }
        public List<string> DirectoryNumbers { get; set; }
    }
}