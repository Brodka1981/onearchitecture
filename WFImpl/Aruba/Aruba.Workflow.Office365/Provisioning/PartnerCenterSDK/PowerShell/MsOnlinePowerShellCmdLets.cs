using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Aruba.Workflow.Office365.Provisioning.PartnerCenterSDK;

namespace PartnerCenterSDK.PowerShell
{
    public sealed class MsOnlinePowerShellCmdLets : IDisposable
    {
        private static readonly TraceSource trace = new TraceSource("Office365Provisioning");
        private readonly MsOnlinePowerShellSession session;
        private const string MSSTRING= "MS=";

        public MsOnlinePowerShellCmdLets(MsOnlinePowerShellSession session)
        {
            this.session = session;
        }

        public void SetCustomerAdminUserRoles(string partnerCenterCustomerId, string customerAdminUserId, string customerAdminUserUserPrincipalName, string[] customerAdminUserRoles)
        {
            trace.TraceInformation(string.Format("setting roles for user {0}...", customerAdminUserUserPrincipalName));

            var getObjectResult = session.GetObject<IEnumerable<Role>>("get-msolrole");
            if (getObjectResult.HasErrors)
                throw new MsOnlineException(getObjectResult.GetFullString());

            try
            {
                var roles = getObjectResult.Value;
                var allRoles = roles.ToDictionary(r => r.ObjectId);
                var rolesToSet = new HashSet<string>(customerAdminUserRoles)
                .Where(r => allRoles.ContainsKey(r))
                .Select(r => allRoles[r]);

                foreach (var roleToSet in rolesToSet)
                {
                    var addRoleScript = string.Format(
                    "add-msolrolemember -RoleObjectId {0} -TenantId {1} -RoleMemberObjectId {2}",
                    roleToSet.ObjectId,
                    partnerCenterCustomerId,
                    customerAdminUserId);

                    if (!session.TryRunScript(addRoleScript))
                    {
                        trace.TraceEvent(TraceEventType.Error, 0, string.Format("an error occurred while adding role {0} to {1}",
                            roleToSet.Name,
                            customerAdminUserUserPrincipalName));
                    }
                    else
                    {
                        trace.TraceInformation(string.Format("role {0} added to {1}.",
                            roleToSet.Name,
                            customerAdminUserUserPrincipalName));
                    }
                }

                trace.TraceInformation(string.Format("roles set for user {0}.", customerAdminUserUserPrincipalName));
            }
            catch (Exception ex)
            {
                trace.TraceEvent(TraceEventType.Error, 0,
                    string.Format("Unable to set roles for user {0}: {1}", customerAdminUserUserPrincipalName, ex.Message));

                throw;
            }
        }
        
        public ProvisioningData UpdateVerificationStatus(ProvisioningData data)
        {
            data.Office365DomainNameVerificationLabel = "";
            data.Office365DomainNameVerified = false;

            // domain verification dns records
            var getDomainVerScript = string.Format(
                "get-msoldomainverificationdns -TenantId {0} -DomainName {1}",
                data.PartnerCenterCustomerId, // tenantId,
                data.Office365DomainName);

            var domainVerificationObjectResult = session.GetObject<DomainVerification>(getDomainVerScript);
            var domainVerification = domainVerificationObjectResult.Value;
            if (domainVerification != null)
            {
                var domainVerificationLabel = domainVerification.Label ?? string.Empty;
                var labelFragments = domainVerificationLabel.Split(new[] { '.' }, StringSplitOptions.RemoveEmptyEntries);

                if (!string.IsNullOrWhiteSpace(domainVerificationLabel) && labelFragments.Length > 0)
                {
                    data.Office365DomainNameVerificationLabel = MSSTRING + labelFragments[0];
                }
            }

            if (!string.IsNullOrWhiteSpace(data.Office365DomainNameVerificationLabel))
            {
                //isVerified
                var getDomains = string.Format(
                   "get-msoldomain -TenantId {0} -DomainName  {1}",
                   data.PartnerCenterCustomerId, // tenantId,
                   data.Office365DomainName);

                var domainVerifiedObjectResult = session.GetObject<Domain>(getDomains);
                var domainVerified = domainVerifiedObjectResult.Value;
                if (domainVerified != null && domainVerified.Status == 1)
                {
                    trace.TraceEvent(TraceEventType.Warning, 0, string.Format("domain {0} status verified.", data.Office365DomainName));

                    data.Office365DomainNameVerified = true;
                }
            }

            return data;
        }

        public ProvisioningData TryAddExternalDomain(ProvisioningData data)
        {
            if (data == null)
                throw new ArgumentNullException("data");

            var tenantId = data.PartnerCenterCustomerId;

            var addDomainScript = string.Format(
                "new-msoldomain -TenantId {0} -Name {1}",
                tenantId,
                data.Office365DomainName);

            var addDomainScriptOutput = string.Empty;

            if (!session.TryRunScript(addDomainScript, out addDomainScriptOutput))
            {
                trace.TraceEvent(TraceEventType.Warning, 0, string.Format("an error occurred while registering domain {0} as an office365 domain.",
                    data.Office365DomainName));

                var getDomains = string.Format(
                   "get-msoldomain -TenantId {0} -DomainName  {1}",
                   tenantId,
                   data.Office365DomainName);

                var getDomainResultObjectResult = session.GetObject<Domain>(getDomains);
                var getDomainResult = getDomainResultObjectResult.Value;
                if (getDomainResult != null)
                {
                    var domainVerified = getDomainResult.Status == 1;
                    trace.TraceEvent(TraceEventType.Warning, 0, string.Format("domain {0} verified: {1}", data.Office365DomainName, domainVerified));
                    data.Office365DomainNameVerified = domainVerified;
                }
                else
                {
                    throw new MsOnlineNewDomainException(string.Format("Msonline module error: {0}\nInput: '{1}'",addDomainScriptOutput, addDomainScript));
                }
            }

            // domain verification dns records
            if (!data.Office365DomainNameVerified)
            {
                var getDomainVerScript = string.Format(
                   "get-msoldomainverificationdns -TenantId {0} -DomainName {1}",
                   tenantId,
                   data.Office365DomainName);

                var domainVerificationObjectResult = session.GetObject<DomainVerification>(getDomainVerScript);
                var domainVerification = domainVerificationObjectResult.Value;
                if (domainVerification != null)
                {
                    var domainVerificationLabel = domainVerification.Label ?? string.Empty;
                    var labelFragments = domainVerificationLabel.Split(new[] { '.' }, StringSplitOptions.RemoveEmptyEntries);

                    if (!string.IsNullOrWhiteSpace(domainVerificationLabel) && labelFragments.Length > 0)
                    {
                        data.Office365DomainNameVerificationLabel = MSSTRING + labelFragments[0];
                    }
                }
            }

            return data;
        }

        public ProvisioningData TryConfirmExternalDomain(ProvisioningData data)
        {
            if (data == null) throw new ArgumentNullException("data");

            var domainVerified = false;
            var getDomain = string.Format(
                   "get-msoldomain -TenantId {0} -DomainName  {1}",
                   data.PartnerCenterCustomerId,
                   data.Office365DomainName);

            //TODO: add error visibility
            var getDomainResultObjectResult = session.GetObject<Domain>(getDomain);
            if (getDomainResultObjectResult.HasErrors)
                throw new MsOnlineException(getDomainResultObjectResult.GetFullString());

            var getDomainResult = getDomainResultObjectResult.Value;
            if (getDomainResult != null)
            {
                domainVerified = getDomainResult.Status == 1;

                if (!domainVerified)
                {
                    var confirmDomainVerScriptOutput = string.Empty;
                    var confirmDomainVerScript = string.Format(
                        "confirm-msoldomain -TenantId {0} -DomainName {1}",
                        data.PartnerCenterCustomerId,
                        data.Office365DomainName);

                    if (!session.TryRunScript(confirmDomainVerScript, out confirmDomainVerScriptOutput))
                    {
                        if (!confirmDomainVerScriptOutput.Contains("Domain verification failed") &&
                            !confirmDomainVerScriptOutput.Contains("VerificationMissing") &&
                            !confirmDomainVerScriptOutput.Contains("Try again later"))
                        {
                            throw new MsOnlineNewDomainException(confirmDomainVerScriptOutput);
                        }
                    }

                    // check again
                    getDomainResultObjectResult = session.GetObject<Domain>(getDomain);
                    getDomainResult = getDomainResultObjectResult.Value;
                    if (getDomainResult != null)
                    {
                        domainVerified = getDomainResult.Status == 1;
                    }
                }
            }

            if (domainVerified)
            {
                var setDomainDefaultScript = string.Format(
                    "set-msoldomain -TenantId {0} -Name {1} -IsDefault",
                    data.PartnerCenterCustomerId,
                    data.Office365DomainName);

                data.Office365DomainNameVerified = session.TryRunScript(setDomainDefaultScript);
            }

            return data;
        }

        #region IDisposable Support
        private bool disposedValue = false; // To detect redundant calls

        void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    if (trace != null)
                        trace.Close();
                }
                disposedValue = true;
            }
        }

        // This code added to correctly implement the disposable pattern.
        public void Dispose()
        {
            // Do not change this code. Put cleanup code in Dispose(bool disposing) above.
            Dispose(true);
        }
        #endregion
    }
}
