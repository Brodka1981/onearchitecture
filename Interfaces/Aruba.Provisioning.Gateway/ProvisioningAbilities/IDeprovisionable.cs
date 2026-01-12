using System;

namespace Aruba.Provisioning.Gateway.ProvisioningAbilities
{
    interface IDeprovisionable<TIn, TResult>
    {
        ProvisioningResult<TResult>[] DeprovisionService(ProvisioningRequest<TIn>[] request);
    }
}