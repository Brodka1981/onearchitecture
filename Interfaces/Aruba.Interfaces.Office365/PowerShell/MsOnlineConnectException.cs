using System;

namespace Aruba.Interfaces.Office365.PowerShell
{
    [Serializable]
    public class MsOnlineConnectException : Exception
    {
        public MsOnlineConnectException()
            : base()
        { }

        public MsOnlineConnectException(string message)
            : base(message)
        { }

        public MsOnlineConnectException(string message, Exception innerException)
            : base(message, innerException)
        { }
    }

    [Serializable]
    public class MsOnlineException : Exception
    {
        public MsOnlineException()
            : base()
        { }

        public MsOnlineException(string message)
            : base(message)
        { }

        public MsOnlineException(string message, Exception innerException)
            : base(message, innerException)
        { }
    }

    [Serializable]
    public class MsOnlineNewDomainException : Exception
    {
        public MsOnlineNewDomainException()
            : base()
        { }

        public MsOnlineNewDomainException(string message)
            : base(message)
        { }

        public MsOnlineNewDomainException(string message, Exception innerException)
            : base(message, innerException)
        { }
    }

    [Serializable]
    public class PartnerCenterCustomerPrimaryDomainNameExistsException : Exception
    {
        public PartnerCenterCustomerPrimaryDomainNameExistsException()
            : base()
        { }

        public PartnerCenterCustomerPrimaryDomainNameExistsException(string message)
            : base(message)
        { }

        public PartnerCenterCustomerPrimaryDomainNameExistsException(string message, Exception innerException)
            : base(message, innerException)
        { }
    }
}