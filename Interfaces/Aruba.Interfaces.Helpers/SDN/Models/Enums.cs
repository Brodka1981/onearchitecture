using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.SDN.Models.Enums
{
    public enum SDNVirtualNetworkStatus
    {
        Activating = 0,
        Active = 1,
        Deactivating = 2,
        Deactivated = 3,
        ActivationFailed = 4,
        Suspended = 5,
        Suspending = 6,
        Desuspending = 7
    }

    public enum SDNResourceStatus
    {
        Activating = 0,
        Active = 1,
        Deactivating = 2,
        Deactivated = 3,
        ActivationFailed = 4,
        Suspended = 5,
        Suspending = 6,
        Desuspending = 7,
        ActivationFinalization = 8,
        ActivationCanceled = 9,
        DeactivationFinalization = 10

    }

}
