using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum CustomerDocumentConservationStatus
    {
        NotReady = 1,
        Ready = 2,
        InProgress = 3,
        PreserveFailed = 4,
        Preserved = 5,
        Rejected = 6,
        RejectionFailed = 7,
        Cancelled = 8
    }
}
