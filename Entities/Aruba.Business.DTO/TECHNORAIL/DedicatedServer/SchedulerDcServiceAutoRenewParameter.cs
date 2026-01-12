using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SchedulerDcServiceAutoRenewParameter
    {
        public int DaysBeforeExpire { get; set; }
        public int DaysBeforeAutoRenewReminder { get; set; }
        public int DaysBeforeExpireSdd { get; set; }
        public int DaysBeforeAutoRenewReminderSdd { get; set; }
        public bool IsAsync { get; set; }        
    }
}
