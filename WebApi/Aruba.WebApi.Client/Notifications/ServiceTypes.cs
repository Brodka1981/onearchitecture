using System;

namespace Aruba.WebApi.Client.Notifications
{
    /// <summary>
    /// ServiceTypes Codes.
    /// See <a href="http://newoperatorarea.aruba.it/#/notificationsV2/serviceTypes">here</a>.
    /// </summary>
    public sealed class ServiceTypes
    {
        //Service Types
        public static readonly ServiceTypes MS365 = new ServiceTypes("MS365");
        public static readonly ServiceTypes QuadraturaOffice365 = new ServiceTypes("QuadraturaOffice365");
        public static readonly ServiceTypes COMMON = new ServiceTypes("_COMMON_");
        public static readonly ServiceTypes Conservazione = new ServiceTypes("Conservazione");
        public static readonly ServiceTypes SPID = new ServiceTypes("SPID");
        public static readonly ServiceTypes CLOUD = new ServiceTypes("CLOUD");
        public static readonly ServiceTypes VOUCHER = new ServiceTypes("VOUCHER");
        public static readonly ServiceTypes SSL = new ServiceTypes("SSL");
        public static readonly ServiceTypes CONNECTIVITY = new ServiceTypes("CONNECTIVITY");
        public static readonly ServiceTypes FirmaDigitale = new ServiceTypes("FirmaDigitale");
        public static readonly ServiceTypes CommercialContract = new ServiceTypes("CommercialContract");
        public static readonly ServiceTypes ACCOUNT = new ServiceTypes("Account");
        public static readonly ServiceTypes ExpiringServices = new ServiceTypes("ExpiringServices");
		public static readonly ServiceTypes Fibra = new ServiceTypes("Fibra");
        public static readonly ServiceTypes DCSERVICE = new ServiceTypes("DCSERVICE");
        public static readonly ServiceTypes ChangeDataNoAuth = new ServiceTypes("ChangeDataNoAuth");
        public static readonly ServiceTypes ChangeDataNoAuthPEC = new ServiceTypes("ChangeDataNoAuthPEC");
        public static readonly ServiceTypes ChangeDataOnlineREM = new ServiceTypes("ChangeDataOnlineREM");
        public static readonly ServiceTypes ArubaPEC = new ServiceTypes("ArubaPEC");
        public static readonly ServiceTypes Supervisore360 = new ServiceTypes("Supervisore360");
        public static readonly ServiceTypes Volture = new ServiceTypes("Volture");
        public static readonly ServiceTypes SMS = new ServiceTypes("SMS");
        public static readonly ServiceTypes Sistemi_pagamento = new ServiceTypes("Sistemi_pagamento");
        public static readonly ServiceTypes PianetaFibra = new ServiceTypes("PianetaFibra");

        #region Do Not Modify

        public string ServiceTypeCode { get; private set; }

        private ServiceTypes(string serviceTypeCode)
        {
            ServiceTypeCode = serviceTypeCode;
        }

        public override string ToString()
        {
            return ServiceTypeCode;
        }

        public override bool Equals(object obj)
        {
            ServiceTypes p = obj as ServiceTypes;
            if (ReferenceEquals(null, p))
            {
                return false;
            }
            return p.ServiceTypeCode == ServiceTypeCode;
        }

        public override int GetHashCode()
        {
            return ServiceTypeCode.GetHashCode();
        }

        public static explicit operator ServiceTypes(string s)
        {
            return new ServiceTypes(s);
        }

        public static implicit operator string(ServiceTypes s)
        {
            return s != null ? s.ServiceTypeCode : null;
        }

        public static bool operator ==(ServiceTypes s1, ServiceTypes s2)
        {
            if (ReferenceEquals(null, s1))
                return ReferenceEquals(null, s2);

            return s1.Equals(s2);
        }

        public static bool operator !=(ServiceTypes s1, ServiceTypes s2)
        {
            return !(s1 == s2);
        }

        /// <summary>
        /// Mimics a switch-case statement. For ex:
        /// switch(serviceType) {
        ///     case serviceType1:
        ///     case serviceType2:
        ///         ...
        ///         break;
        /// }
        ///
        /// becomes
        ///
        /// serviceType.Switch(switchConfig =>
        ///     switchConfig
        ///            .CaseWhen(serviceType1,
        ///                     serviceType2)
        ///                 .Do(() => ...));
        /// </summary>
        /// <param name="switchConfiguration">Action to configure switch-case. See example above.</param>
        public void Switch(Action<ISwitchConfiguration<ServiceTypes>> switchConfiguration)
        {
            var switchStatement = new SwitchStatement<ServiceTypes>(this);
            switchConfiguration(switchStatement);
            switchStatement.Evaluate();
        }

        #endregion
    }
}
