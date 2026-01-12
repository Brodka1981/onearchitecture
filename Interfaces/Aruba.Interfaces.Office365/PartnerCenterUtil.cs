using Aruba.Interfaces.Office365.Models;
using Aruba.Interfaces.Office365.Network;
using Microsoft.Store.PartnerCenter;
using Microsoft.Store.PartnerCenter.Extensions;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Office365
{
    public static class PartnerCenterUtil
    {
        private const string AADInstance = "https://login.microsoftonline.com";
        
        /// <summary>
        /// The client used to perform HTTP operations.
        /// </summary>
        private static readonly HttpClient httpClient = new HttpClient();

        /// <summary>
        /// The client used to request resources such as access tokens.
        /// </summary>
        private static readonly PartnerServiceClient serviceClient = new PartnerServiceClient(httpClient);

        public static string GetRefreshTokenUrl(string partnerTenantId, string applicationId, string redirectUri)
        {
            return $"{AADInstance}/{partnerTenantId}/oauth2/authorize?client_id={applicationId}&response_type=code&redirect_uri={redirectUri}&response_mode=query";
        }

        public static async Task<Tuple<string, DateTimeOffset>> GetRefreshToken(string partnerTenantId, string applicationId, string applicationSecret, string authorizationCode, string redirectUri)
        {
            AuthenticationResult token = await serviceClient.GetRefreshTokenAsync(
                $"{AADInstance}/{partnerTenantId}/oauth2/token",
                applicationId,
                applicationSecret, 
                authorizationCode,
                redirectUri).ConfigureAwait(false);

            return new Tuple<string, DateTimeOffset>(token.RefreshToken, token.ExpiresOn);
        }

        public static async Task<Tuple<string, DateTimeOffset>> LoginToPartnerCenter(PartnerAppAndUserCredentials credentials)
        {
            AuthenticationResult token = await serviceClient.RefreshAccessTokenAsync(
                $"{AADInstance}/{credentials.PartnerTenantId}/oauth2/token",
                "https://api.partnercenter.microsoft.com",
                credentials.RefreshToken,
                credentials.ApplicationId,
                credentials.ApplicationSecret).ConfigureAwait(false);

            return new Tuple<string, DateTimeOffset>(token.AccessToken, token.ExpiresOn);
        }

        /// <summary>
        /// Generates a token for the partner tenant using a refresh token.
        /// </summary>
        /// <param name="tenantId">partner tenant id</param>
        /// <returns>
        /// Access token and expiry time. 
        /// </returns>
        public static async Task<Tuple<string, DateTimeOffset>> LoginToGraph(PartnerAppAndUserCredentials credentials)
        {
            AuthenticationResult token = await serviceClient.RefreshAccessTokenAsync(
                $"{AADInstance}/{credentials.PartnerTenantId}/oauth2/token",
                "https://graph.windows.net",
                credentials.RefreshToken,
                credentials.ApplicationId,
                credentials.ApplicationSecret).ConfigureAwait(false);

            return new Tuple<string, DateTimeOffset>(token.AccessToken, token.ExpiresOn);
        }

        public static async Task<Tuple<string, DateTimeOffset>> LoginToNewGraph(PartnerAppAndUserCredentials credentials)
        {
            AuthenticationResult token = await serviceClient.RefreshAccessTokenAsync(
                $"{AADInstance}/{credentials.PartnerTenantId}/oauth2/token",
                "https://graph.microsoft.com",
                credentials.RefreshToken,
                credentials.ApplicationId,
                credentials.ApplicationSecret).ConfigureAwait(false);

            return new Tuple<string, DateTimeOffset>(token.AccessToken, token.ExpiresOn);
        }

        public static async Task<Tuple<string,string, DateTimeOffset>> LoginToNewGraphWithRefresh(PartnerAppAndUserCredentials credentials)
        {
            AuthenticationResult token = await serviceClient.RefreshAccessTokenAsync(
                $"{AADInstance}/{credentials.PartnerTenantId}/oauth2/token",
                "https://graph.microsoft.com",
                credentials.RefreshToken,
                credentials.ApplicationId,
                credentials.ApplicationSecret).ConfigureAwait(false);

            return new Tuple<string,string, DateTimeOffset>(token.AccessToken, token.RefreshToken, token.ExpiresOn);
        }

        public static async Task<Tuple<string, DateTimeOffset>> LoginToPartnerCustomerAdministration(PartnerAppAndUserCredentials credentials)
        {
            AuthenticationResult token = await serviceClient.RefreshAccessTokenAsync(
                $"{AADInstance}/{credentials.PartnerTenantId}/oauth2/token",
                "https://api.partnercustomeradministration.microsoft.com",
                credentials.RefreshToken,
                credentials.ApplicationId,
                credentials.ApplicationSecret).ConfigureAwait(false);

            return new Tuple<string, DateTimeOffset>(token.AccessToken, token.ExpiresOn);
        }

        /// <summary>
        /// Using Partner center .NET SDK to make partner center calls. If you are using java application, you can either us REST calls or use Java SDK to make partner center calls
        /// In all the mentioned cases, the token generated by LoginToPartnerCenter method should work.
        /// </summary>
        /// <param name="PartnerId">partner tenant id</param>
        /// <returns>SDK reference for contextual calls</returns>
        public static async Task<IAggregatePartner> GetUserPartnerOperationsAsync(PartnerAppAndUserCredentials credentials)
        {
            Tuple<string, DateTimeOffset> aadAuthenticationResult = await LoginToPartnerCenter(credentials);

            // Authenticate by user context with the partner service
            IPartnerCredentials userCredentials = PartnerCredentials.Instance.GenerateByUserCredentials(
                credentials.ApplicationId,
                new AuthenticationToken(
                    aadAuthenticationResult.Item1,
                    aadAuthenticationResult.Item2),
                async delegate
                {
                    // token has expired, re-Login to Azure Active Directory
                    Tuple<string, DateTimeOffset> aadToken = await LoginToPartnerCenter(credentials);
                    return new AuthenticationToken(aadToken.Item1, aadToken.Item2);
                });

            return PartnerService.Instance.CreatePartnerOperations(userCredentials);
        }
    }
}
