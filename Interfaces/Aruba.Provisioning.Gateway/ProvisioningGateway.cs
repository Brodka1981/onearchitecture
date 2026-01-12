using System;
using Aruba.Provisioning.Gateway.ProvisioningAbilities;

namespace Aruba.Provisioning.Gateway
{
    public class ProvisioningGateway : IProvisioningGateway
    {
        public ProvisioningResult<TResult>[] CheckAvailability<TIn, TResult>(int companyID, int? brandID, int serviceTypeID, ProvisioningRequest<TIn>[] request)
        {
            var implementation = ProvisioningImplementationFactory.GetImplementation<TIn, TResult>(serviceTypeID, companyID, brandID) as IAvailabilityCheckable<TIn, TResult>;
            if (implementation == null)
            {
                throw new InvalidProvisioningImplementationException(serviceTypeID, typeof(TIn), typeof(TResult), companyID, brandID);
            }
            return implementation.CheckAvailability(request);
        }

        public ProvisioningResult<TResult>[] ProvisionService<TIn, TResult>(int companyID, int? brandID, int serviceTypeID, ProvisioningRequest<TIn>[] request)
        {
            var implementation = ProvisioningImplementationFactory.GetImplementation<TIn, TResult>(serviceTypeID, companyID, brandID) as IProvisionable<TIn, TResult>;
            if (implementation == null)
            {
                throw new InvalidProvisioningImplementationException(serviceTypeID, typeof(TIn), typeof(TResult), companyID, brandID);
            }
            return implementation.ProvisionService(request);
        }

        public ProvisioningResult<TResult>[] DeprovisionService<TIn, TResult>(int companyID, int? brandID, int serviceTypeID, ProvisioningRequest<TIn>[] request)
        {
            var implementation = ProvisioningImplementationFactory.GetImplementation<TIn, TResult>(serviceTypeID, companyID, brandID) as IDeprovisionable<TIn, TResult>;
            if (implementation == null)
            {
                throw new InvalidProvisioningImplementationException(serviceTypeID, typeof(TIn), typeof(TResult), companyID, brandID);
            }
            return implementation.DeprovisionService(request);
        }

        public ProvisioningResult<TResult>[] SuspendService<TIn, TResult>(int companyID, int? brandID, int serviceTypeID, ProvisioningRequest<TIn>[] request)
        {
            var implementation = ProvisioningImplementationFactory.GetImplementation<TIn, TResult>(serviceTypeID, companyID, brandID) as ISuspendable<TIn, TResult>;
            if (implementation == null)
            {
                throw new InvalidProvisioningImplementationException(serviceTypeID, typeof(TIn), typeof(TResult), companyID, brandID);
            }
            return implementation.SuspendService(request);
        }

        public ProvisioningResult<TResult>[] UpgradeService<TIn, TResult>(int companyID, int? brandID, int serviceTypeID, ProvisioningRequest<TIn>[] request)
        {
            var implementation = ProvisioningImplementationFactory.GetImplementation<TIn, TResult>(serviceTypeID, companyID, brandID) as IUpgradable<TIn, TResult>;
            if (implementation == null)
            {
                throw new InvalidProvisioningImplementationException(serviceTypeID, typeof(TIn), typeof(TResult), companyID, brandID);
            }
            return implementation.UpgradeService(request);
        }

        public ProvisioningResult<TResult>[] DowngradeService<TIn, TResult>(int companyID, int? brandID, int serviceTypeID, ProvisioningRequest<TIn>[] request)
        {
            var implementation = ProvisioningImplementationFactory.GetImplementation<TIn, TResult>(serviceTypeID, companyID, brandID) as IDowngradable<TIn, TResult>;
            if (implementation == null)
            {
                throw new InvalidProvisioningImplementationException(serviceTypeID, typeof(TIn), typeof(TResult), companyID, brandID);
            }
            return implementation.DowngradeService(request);
        }
    }
}