using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsServiceIdentifier
    {
        public int Id { get; set; }
        public CloudDcsServiceType ServiceType { get; set; }

        public MyDatacenterModuleIdentifier ToMyDatacenterModuleIdentifier()
        {
            MyDatacenterModuleIdentifier result = new MyDatacenterModuleIdentifier();

            result.ModuleId = Id;
            switch (ServiceType)
            {
                case CloudDcsServiceType.Server:
                    result.ModuleType = MyDatacenterModuleType.Server;
                    break;

                case CloudDcsServiceType.Housing:
                    result.ModuleType = MyDatacenterModuleType.Housing;
                    break;

                case CloudDcsServiceType.Switch:
                case CloudDcsServiceType.SwitchSWAAS:
                    result.ModuleType = MyDatacenterModuleType.Switch;
                    break;

                case CloudDcsServiceType.Firewall:
                    result.ModuleType = MyDatacenterModuleType.Firewall;
                    break;

                case CloudDcsServiceType.CloudBackup:
                    result.ModuleType = MyDatacenterModuleType.CloudBackup;
                    break;

                case CloudDcsServiceType.SmartStorage:
                    result.ModuleType = MyDatacenterModuleType.BoxStorage;
                    break;
            }

            return result;
        }
    }
}
