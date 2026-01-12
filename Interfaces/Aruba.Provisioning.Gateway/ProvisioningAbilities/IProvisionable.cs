using System;

namespace Aruba.Provisioning.Gateway.ProvisioningAbilities
{
    interface IProvisionable<TIn, TResult>
    {
        ProvisioningResult<TResult>[] ProvisionService(ProvisioningRequest<TIn>[] request);
    }
}