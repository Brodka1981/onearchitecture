using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.DTO.Enums
{
    public enum Office365ServiceStatuses
    {
        Active = 2,
        Suspended = 4,
        Deactivated = 6,
        Created = 7,
        ToBeActivated = 8,
        ToBeUpgraded = 9,
        Deleted = 10
    }
}
