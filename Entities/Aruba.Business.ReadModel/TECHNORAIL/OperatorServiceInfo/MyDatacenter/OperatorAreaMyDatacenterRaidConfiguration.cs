using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.OperatorServiceInfo
{
    public class OperatorAreaMyDatacenterRaidConfiguration
    {
        public int RaidConfigurationID { get; set; }
        public RaidConfigurationType RaidType { get; set; }
        public int Quantity { get; set; }
        public int? HDDArticleID { get; set; }
        public string HDDArticleDescription { get; set; }

        public OperatorAreaMyDatacenterRaidConfiguration() { }
        public OperatorAreaMyDatacenterRaidConfiguration(Technorail.DAL.USP_OperatorArea_GetServiceDetail_Result dbService)
        {
            RaidConfigurationID = dbService.ServerRaidConfigurationID.Value;
            RaidType = (Enums.RaidConfigurationType)(dbService.ServerRaidType ?? 0);
            Quantity = dbService.ServerRaidQuantity ?? 0;
            HDDArticleID = dbService.ServerRaidHDDArticleID;
            HDDArticleDescription = dbService.ServerRaidDescription ?? string.Empty;
        }

        public OperatorAreaMyDatacenterRaidConfiguration(Technorail.DAL.USP_OperatorArea_GetServicesToEnable_Result dbService)
        {
            RaidConfigurationID = dbService.ServerRaidConfigurationID.Value;
            RaidType = (Enums.RaidConfigurationType)(dbService.ServerRaidType ?? 0);
            Quantity = dbService.ServerRaidQuantity ?? 0;
            HDDArticleID = dbService.ServerRaidHDDArticleID;
            HDDArticleDescription = dbService.ServerRaidDescription ?? string.Empty;
        }

    }
}
