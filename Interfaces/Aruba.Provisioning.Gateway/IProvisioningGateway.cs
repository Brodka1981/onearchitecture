using System;

namespace Aruba.Provisioning.Gateway
{
    public interface IProvisioningGateway
    {
        ProvisioningResult<TResult>[] CheckAvailability<TIn, TResult>(int companyID, int? brandID, int serviceTypeID, ProvisioningRequest<TIn>[] request);

        ProvisioningResult<TResult>[] ProvisionService<TIn, TResult>(int companyID, int? brandID, int serviceTypeID, ProvisioningRequest<TIn>[] request);

        ProvisioningResult<TResult>[] DeprovisionService<TIn, TResult>(int companyID, int? brandID, int serviceTypeID, ProvisioningRequest<TIn>[] request);

        ProvisioningResult<TResult>[] SuspendService<TIn, TResult>(int companyID, int? brandID, int serviceTypeID, ProvisioningRequest<TIn>[] request);

        ProvisioningResult<TResult>[] UpgradeService<TIn, TResult>(int companyID, int? brandID, int serviceTypeID, ProvisioningRequest<TIn>[] request);

        ProvisioningResult<TResult>[] DowngradeService<TIn, TResult>(int companyID, int? brandID, int serviceTypeID, ProvisioningRequest<TIn>[] request);
    }
}