using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.WsEndUser.Enums
{
    public enum CloudJobType
    {
        [Description("AllTypes")]
        AllTypes,

        [Description("ServerCreation")]
        CreateComputeInstance,

        [Description("ServerUpgrade")]
        UpgradeComputeInstance,

        [Description("ServerDeletion")]
        DeleteComputeInstance,

        [Description("ServerStart")]
        StartComputeInstance,

        [Description("ServerStop")]
        ShutOffComputeInstance,

        [Description("GetRemoteUrl")]
        CreateWebConsoleUrl
    }

}
