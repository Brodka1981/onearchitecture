using System;

namespace Aruba.Provisioning.Gateway.ProvisioningAbilities
{
    interface IDowngradable<TIn, TResult>
    {
        ProvisioningResult<TResult>[] DowngradeService(ProvisioningRequest<TIn>[] request);
    }
}