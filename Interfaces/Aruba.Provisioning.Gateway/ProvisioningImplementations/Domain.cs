using System;
using System.Collections.Generic;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.DomainsService;
using Aruba.Provisioning.Gateway.DTO;
using Aruba.Provisioning.Gateway.ProvisioningAbilities;

namespace Aruba.Provisioning.Gateway.ProvisioningImplementations
{
    class Domain : ProvisioningImplementation,
        IAvailabilityCheckable<string, DomainAvailabilityResponse>
    {
        public ProvisioningResult<DomainAvailabilityResponse>[] CheckAvailability(ProvisioningRequest<string>[] request)
        {
            if (request == null || request.Length == 0 || String.IsNullOrWhiteSpace(request[0].Data))
            {
                throw new ArgumentNullException("request");
            }

            var response = new ProvisioningResult<DomainAvailabilityResponse>();
            var domainFullName = request[0].Data.ToLowerInvariant();
            var serviceManager = new ServiceManager();
            DomainAvailabilityEntity[] availabilityCheckResult = null;
            try
            {
                var domainsClient = serviceManager.GetDomainsClient();
                var availabilityResult = domainsClient.GetIsAvailableDomainNameFree(new GetIsAvailableDomainRequest
                {
                    Body = new InputDomainNameEntity
                    {
                        DomainFullName = domainFullName
                    }
                });
                if (availabilityResult.Success)
                {
                    availabilityCheckResult = availabilityResult.Value;
                }
                else
                {
                    response.SetError(ProvisioningResultErrorSource.WsDomains, availabilityResult.ResultCode, availabilityResult.ResultMessage);
                }
            }
            catch (Exception e)
            {
                response.SetError(ProvisioningResultErrorSource.ProvisioningGateway, -1, e.ToString());
            }

            if (availabilityCheckResult != null)
            {
                var isDomainAvailable = false;
                var suggestedDomainNames = new List<string>();
                foreach (var domainEntry in availabilityCheckResult)
                {
                    if (domainEntry.IsAvailable)
                    {
                        var entryDomainFullName = domainEntry.DomainName.DomainFullName.ToLowerInvariant();
                        if (entryDomainFullName == domainFullName)
                        {
                            isDomainAvailable = true;
                        }
                        else
                        {
                            suggestedDomainNames.Add(entryDomainFullName);
                        }
                    }
                }

                response.Success = true;
                response.Data = new DomainAvailabilityResponse
                {
                    DomainName = domainFullName,
                    IsAvailable = isDomainAvailable,
                    AlternateDomainNames = suggestedDomainNames.ToArray()
                };
            }

            return response.ToArray();
        }
    }
}