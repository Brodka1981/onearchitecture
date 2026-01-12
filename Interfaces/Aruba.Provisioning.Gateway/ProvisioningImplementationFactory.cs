using System;
using Aruba.Provisioning.Gateway.ProvisioningImplementations;
using Aruba.Provisioning.Gateway.DTO;

namespace Aruba.Provisioning.Gateway
{
    static class ProvisioningImplementationFactory
    {
        internal static object GetImplementation<TIn, TResult>(int serviceTypeID, int companyID, int? brandID)
        {
            var inputType = typeof(TIn);
            var resultType = typeof(TResult);
            ProvisioningImplementation implementation = null;

            switch (serviceTypeID)
            {
                case (int)ProvisioningType.Domain:
                    if (inputType == typeof(string) && resultType == typeof(DomainAvailabilityResponse))
                    {
                        implementation = new Domain();
                    }
                    break;
                case (int)ProvisioningType.PECMailbox:
                    if (inputType == typeof(string) && resultType == typeof(bool))
                    {
                        implementation = new PECMailbox();
                    }
                    break;
                case (int)ProvisioningType.PECDomainCertification:
                case (int)ProvisioningType.PECExternalDomainCertification:
                    if (inputType == typeof(string) && resultType == typeof(bool))
                    {
                        implementation = new PECDomainCertification();
                    }
                    break;
                default:
                    break;
            }

            if (implementation == null)
            {
                throw new InvalidProvisioningImplementationException(serviceTypeID, inputType, resultType, companyID, brandID);
            }
            implementation.CompanyID = companyID;
            implementation.BrandID = brandID;
            return implementation;
        }
    }
}