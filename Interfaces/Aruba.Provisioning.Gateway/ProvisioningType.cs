using System;

namespace Aruba.Provisioning.Gateway
{
    public enum ProvisioningType
    {
        Domain = 1,
        WebHosting,
        DomainRedirect,
        DomainDNS,
        DomainPark,
        SSLCertificate,
        IPAddress,
        Mailbox,
        PECMailbox,
        PECDomainCertification,
        PECExternalDomainCertification,
        SQLServer,
        MySQL
    }
}