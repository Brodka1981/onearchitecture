using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public enum SupportRequestStatus
    {
        InProgress = 1,
        Open = 2,
        Resolved = 3,
        Suspended = 4
    }

    public enum SupportRequestCommentType
    {
        OperatorComment = 1,
        ClientComment = 2,
        Reactivation = 3,
        Suspension = 4,
		Unknown = 5
    }
}