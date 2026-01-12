using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum ServiceNotificationsStatuses
    {
        NotSent = 1,
        ToBeProcessed = 2,
        Processed = 3,
        ProcessedWithErrors = 4,
        Sent = 5,
        SentWithErrors = 6
    }
}
