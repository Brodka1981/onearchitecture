using System;

namespace Aruba.Provisioning.Gateway.ProvisioningAbilities
{
    interface IUpgradable<TIn, TResult>
    {
        ProvisioningResult<TResult>[] UpgradeService(ProvisioningRequest<TIn>[] request);
    }
}