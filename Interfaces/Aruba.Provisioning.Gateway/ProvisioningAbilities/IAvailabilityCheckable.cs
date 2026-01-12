using System;

namespace Aruba.Provisioning.Gateway.ProvisioningAbilities
{
    interface IAvailabilityCheckable<TIn, TResult>
    {
        ProvisioningResult<TResult>[] CheckAvailability(ProvisioningRequest<TIn>[] request);
    }
}