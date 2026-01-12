using System;
using System.Configuration;

namespace Aruba.Interfaces.Connectivity.Eolo
{
    public class ApiTokenStore
    {
        private static readonly string ServiceUsername = ConfigurationManager.AppSettings["Fiber.EoloApi.ServiceUsername"];
        private static readonly string ServicePassword = ConfigurationManager.AppSettings["Fiber.EoloApi.ServicePassword"];

        private static readonly bool IsPeriodicTokenRefreshEnabled = ConfigurationManager.AppSettings["Fiber.EoloApi.PeriodicTokenRefreshEnabled"].ToBool(true);
        private static readonly TimeSpan PeriodicTokenRefreshAdvanceTime = TimeSpan.FromSeconds(ConfigurationManager.AppSettings["Fiber.EoloApi.PeriodicTokenRefreshAdvanceSec"].ToInt(0));

        private static readonly object tokenOperationLock = new object();
        private static TokenData tokenData;

        private readonly Func<string, string, ApiResult<TokenResult>> tokenProvider;

        public ApiTokenStore(Func<string, string, ApiResult<TokenResult>> tokenProvider)
        {
            this.tokenProvider = tokenProvider;
        }

        public string GetToken()
        {
            TokenData currentTokenData = tokenData;

            if (currentTokenData == null || currentTokenData.ExpiresOnUtc < DateTime.UtcNow)
            {
                lock (tokenOperationLock)
                {
                    if (tokenData == null || tokenData.ExpiresOnUtc < DateTime.UtcNow)
                    {
                        ApiResult<TokenResult> tokenResult = tokenProvider(ServiceUsername, ServicePassword);
                        tokenResult.EnsureSuccess();

                        tokenData = TokenData.FromApiResult(tokenResult);
                    }

                    currentTokenData = tokenData;
                }
            }

            return currentTokenData.Token;
        }

        public void InvalidateToken(string invalidToken)
        {
            lock (tokenOperationLock)
            {
                if (tokenData?.Token == invalidToken)
                {
                    tokenData = null;
                }
            }
        }

        private class TokenData
        {
            public string Token { get; private set; }
            public DateTime? ExpiresOnUtc { get; private set; }

            public static TokenData FromApiResult(ApiResult<TokenResult> result) => new TokenData
            {
                Token = result.ResultData.AccessToken,
                ExpiresOnUtc = GetExpirationUtc(result.ResultData.ExpiresIn.ToIntNull())
            };

            private static DateTime? GetExpirationUtc(int? validitySeconds)
            {
                if (!IsPeriodicTokenRefreshEnabled || !validitySeconds.HasValue || validitySeconds <= 0) return null;

                TimeSpan validityPeriod = TimeSpan.FromSeconds(validitySeconds.Value) - PeriodicTokenRefreshAdvanceTime;
                DateTime expiresOnUtc = DateTime.UtcNow.Add(validityPeriod);

                return expiresOnUtc > DateTime.UtcNow
                    ? expiresOnUtc
                    : (DateTime?)null;
            }
        }
    }
}