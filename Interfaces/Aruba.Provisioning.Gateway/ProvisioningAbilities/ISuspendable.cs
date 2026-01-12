using System;

namespace Aruba.Provisioning.Gateway.ProvisioningAbilities
{
    interface ISuspendable<TIn, TResult>
    {
        ProvisioningResult<TResult>[] SuspendService(ProvisioningRequest<TIn>[] request);
    }
}