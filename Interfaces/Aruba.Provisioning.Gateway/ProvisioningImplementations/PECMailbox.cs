using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Provisioning.Gateway.DTO;
using Aruba.Provisioning.Gateway.ProvisioningAbilities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.AccountVendorManagerService;

namespace Aruba.Provisioning.Gateway.ProvisioningImplementations
{
    class PECMailbox : ProvisioningImplementation,
        IAvailabilityCheckable<string, bool>
    {
        public ProvisioningResult<bool>[] CheckAvailability(ProvisioningRequest<string>[] request)
        {
            if (request == null || request.Length == 0 || String.IsNullOrWhiteSpace(request[0].Data))
            {
                throw new ArgumentNullException("request");
            }

            var response = new ProvisioningResult<bool>();
            var mailboxName = request[0].Data.ToLowerInvariant();
            var mailboxNameSplited = mailboxName.Split('@');

            var serviceManager = new ServiceManager();
            var wsPassword = ConfigurationManager.AppSettings["AccountVendorManagerServiceUserPassword"];
            var wsUsername = ConfigurationManager.AppSettings["AccountVendorManagerServiceUserName"];
            
            try
            {
                var accountVendorManager = serviceManager.GetAccountVendorManager();
                ReturnValues accountExist = accountVendorManager.AccountExist(new AuthHeader {password = wsPassword, username = wsUsername},
                    mailboxNameSplited[1].Trim(), mailboxNameSplited[0].Trim());

                if (Convert.ToInt16(accountExist.errorNum) == 0)
                {
                    response.Success = true;
                    response.Data = Convert.ToInt16(accountExist.returnValue) != 1;
                }
                else
                {
                    response.SetError(ProvisioningResultErrorSource.WsDomains, accountExist.errorNum, accountExist.errorDesc);
                }
            }
            catch (Exception ex)
            {
                response.SetError(ProvisioningResultErrorSource.AccountVendorManager, - 1, ex.ToString());
            }

            return response.ToArray();
        }
    }
}
