using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class InternalPaymentNotificationParameters
    {
        public int InternalPaymentNotificationID { get; set; }
        public int PaymentID { get; set; }
        public bool IsProcessing { get; set; }
        public bool MailSent { get; set; }
        public DateTime? MailDate { get; set; }
    }
}
