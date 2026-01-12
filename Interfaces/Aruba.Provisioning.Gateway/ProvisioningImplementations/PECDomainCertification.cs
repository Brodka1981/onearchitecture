using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Provisioning.Gateway.DTO;
using Aruba.Provisioning.Gateway.ProvisioningAbilities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.DominioManagerService;

namespace Aruba.Provisioning.Gateway.ProvisioningImplementations
{
    class PECDomainCertification : ProvisioningImplementation,
        IAvailabilityCheckable<string, bool>
    {
        public ProvisioningResult<bool>[] CheckAvailability(ProvisioningRequest<string>[] request)
        {
            if (request == null || request.Length == 0 || String.IsNullOrWhiteSpace(request[0].Data))
            {
                throw new ArgumentNullException("request");
            }

            var response = new ProvisioningResult<bool>();
            var domainFullName = request[0].Data.ToLowerInvariant();

            var preparedValue = domainFullName.ToLowerInvariant().Replace(" ", "");

            var tldIndex = preparedValue.EndsWith(".name")
                ? preparedValue.LastIndexOf('.')
                : preparedValue.IndexOf('.');

            var secondLevelName = preparedValue.Substring(0, tldIndex);
            var topLevelName = preparedValue.Substring(tldIndex + 1);

            var serviceManager = new ServiceManager();
            var wsUsername = ConfigurationManager.AppSettings["DominioManagerServiceUserName"];
            var wsPassword = ConfigurationManager.AppSettings["DominioManagerServiceUserPassword"];

            try
            {
                var dominioManager = serviceManager.GetDominioManager();
                ReturnValues accountExist = dominioManager.IsDomainCertificate(new AuthHeader { password = wsPassword, username = wsUsername },
                    secondLevelName, topLevelName);

                if (Convert.ToInt16(accountExist.errorNum) == 0)
                {
                    response.Success = true;
                    response.Data = Convert.ToInt16(accountExist.returnValue) == 0;
                }
                else
                {
                    response.SetError(ProvisioningResultErrorSource.WsDomains, accountExist.errorNum, accountExist.errorDesc);
                }
            }
            catch (Exception ex)
            {
                response.SetError(ProvisioningResultErrorSource.AccountVendorManager, -1, ex.ToString());
            }

            return response.ToArray();
        }
    }
}
