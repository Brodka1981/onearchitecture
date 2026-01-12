using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum DedicatedServerBoxStorageServiceType
    {
        WebDav = 1,
        Samba = 2,
        Ssh = 3,
        ExternalReachability = 4,
        SnapShotDirectoryDisplay = 5,
        RSyncd = 6,

        Unknown = 99
    }
}
