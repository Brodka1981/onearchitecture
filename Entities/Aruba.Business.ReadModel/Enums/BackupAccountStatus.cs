using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum BackupAccountStatus
    {
        Active = 1,
        /// <summary>
        /// Obsolet
        /// </summary>
        Suspended = 2,
        Disabled = 3,
        Deleted = 4
    }
}
