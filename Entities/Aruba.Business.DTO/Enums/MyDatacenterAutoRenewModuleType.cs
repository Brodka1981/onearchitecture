using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.Enums
{
    public enum MyDatacenterAutoRenewModuleType
    {
        DedicatedServer = 1,
        Switch = 2,
        Firewall = 3,
        CloudBackup = 4,
        BoxStorage = 5,

        //Entità particolari
        Housing = 99,
        Project = 101
    }
}
