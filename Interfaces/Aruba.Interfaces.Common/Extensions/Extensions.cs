using Aruba.Business.ReadModel.AUTH;

namespace Aruba.Interfaces.Common.Extensions
{
    public static class Extensions
    {
        public static bool IsCloudUser(this UserContext userContext)
        {
            return (userContext.Provider == AuthProviders.AuthProvider_Cloud || userContext.Provider == AuthProviders.AuthProvider_Cloud_Reseller_Customer) && !string.IsNullOrEmpty(userContext.ProviderLogin);
        }

        public static bool IsCloudResellerCustomerUser(this UserContext userContext)
        {
            return (userContext.Provider == AuthProviders.AuthProvider_Cloud_Reseller_Customer);
        }
    }
}
