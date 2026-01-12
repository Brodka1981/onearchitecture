using System.Configuration;

namespace Aruba.Interfaces.Helpers
{
    /// <summary>
    /// VDS OpenStack config data manager
    /// </summary>
    public static class VDSOpenStackConfigManager
    {

        private const string VDSOPENSTACK_CONFIGSECTION_KEYPREFIX = "VDSOpenStack";

        private static string VDSOPENSTACK_COMPANYID_KEY = $"{VDSOPENSTACK_CONFIGSECTION_KEYPREFIX}.CompanyId";
        private static string VDSOPENSTACK_LANGUAGEID_KEY = $"{VDSOPENSTACK_CONFIGSECTION_KEYPREFIX}.LanguageId";
        private static string VDSOPENSTACK_CURRENCYCODE_KEY = $"{VDSOPENSTACK_CONFIGSECTION_KEYPREFIX}.CurrencyCode";
        private static string VDSOPENSTACK_VALIDATE_ADMINTOKEN_KEY = $"{VDSOPENSTACK_CONFIGSECTION_KEYPREFIX}.ValidateAdminToken";
        private static string VDSOPENSTACK_VALIDATE_CUSTOMERTOKEN_KEY = $"{VDSOPENSTACK_CONFIGSECTION_KEYPREFIX}.ValidateCustomerToken";

        public static string CfgKeyPrefix
        {
            get {
                return VDSOPENSTACK_CONFIGSECTION_KEYPREFIX;
            }
        }

        public static int CompanyId
        {
            get
            {
                return int.Parse(ConfigurationManager.AppSettings[VDSOPENSTACK_COMPANYID_KEY]);
            }
        }

        public static int LanguageId
        {
            get
            {
                return int.Parse(ConfigurationManager.AppSettings[VDSOPENSTACK_LANGUAGEID_KEY]);
            }
        }

        /// <summary>
        /// Currency code. Default "EUR"
        /// </summary>
        public static string CurrencyCode
        {
            get
            {
                return ConfigurationManager.AppSettings[VDSOPENSTACK_CURRENCYCODE_KEY] ?? "EUR";
            }
        }
        
        public static bool ValidateAdminToken
        {
            get
            {
                var validateAdminToken = false;
                bool.TryParse(ConfigurationManager.AppSettings[VDSOPENSTACK_VALIDATE_ADMINTOKEN_KEY], out validateAdminToken);
                return validateAdminToken;
            }
        }

        public static bool ValidateCustomerToken
        {
            get
            {
                var validateCustomerToken = false;
                bool.TryParse(ConfigurationManager.AppSettings[VDSOPENSTACK_VALIDATE_CUSTOMERTOKEN_KEY], out validateCustomerToken);
                return validateCustomerToken;
            }
        }
    }
}
