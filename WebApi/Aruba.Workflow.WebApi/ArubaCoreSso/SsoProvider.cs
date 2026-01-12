using Aruba.Interfaces.Helpers.KeyCloak;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoSecService;
using System;
using System.Configuration;
using System.Threading;

namespace Aruba.Workflow.WebApi.ArubaCoreSso
{
    public class SsoProvider
    {
        private static readonly string KeycloakApiUrl = ConfigurationManager.AppSettings["ArubaCoreSso.Sso.Keycloak.ApiUrl"];
        private static readonly string KeycloakScope = ConfigurationManager.AppSettings["ArubaCoreSso.Sso.Keycloak.Scope"];
        private static readonly string KeycloakClientId = ConfigurationManager.AppSettings["ArubaCoreSso.Sso.Keycloak.ClientId"];
        private static readonly string KeycloakClientSecret = ConfigurationManager.AppSettings["ArubaCoreSso.Sso.Keycloak.ClientSecret"];

        private static readonly int OperationTimeoutMilliSeconds = ConfigurationManager.AppSettings["ArubaCoreSso.Sso.OperationTimeoutSec"].ToInt(60) * 1000;
        private static readonly string CerberoUsr = ConfigurationManager.AppSettings["CerberoSecUser"];
        private static readonly string CerberoKey = ConfigurationManager.AppSettings["CerberoSecKey"];

        private readonly string requestId;
        private readonly string clientIp;
        private readonly int companyId;

        private readonly UserMigrationApiClient migrationApiClient = new UserMigrationApiClient();

        public SsoProvider(string requestId, string clientIp, int companyId)
        {
            this.requestId = requestId;
            this.clientIp = clientIp;
            this.companyId = companyId;
        }

        public SsoResult PerformSso(string login)
        {
            var result = new SsoResult();
            var cancellationTokenSource = new CancellationTokenSource(OperationTimeoutMilliSeconds);

            try
            {
                string password = GetCerberoPassword(login);

                string accessToken = GetAccessToken(login, password, cancellationTokenSource.Token, ignoreInvalidGrantError: true);

                if (accessToken == null)
                {
                    using (var migrationResultListener = UserMigrationResultListener.Initialize(requestId, cancellationTokenSource.Token))
                    {
                        UserMigrationApiResult response = migrationApiClient.MigrateUser(login, cancellationTokenSource.Token);
                        response.EnsureSuccess();

                        migrationResultListener.EnsureInitialized();
                        migrationResultListener.WaitForCompletion(login, cancellationTokenSource.Token);
                    }

                    accessToken = GetAccessToken(login, password, cancellationTokenSource.Token, ignoreInvalidGrantError: false);
                }

                result.IsSuccess = true;
                result.Token = accessToken;
            }
            catch (WorkflowOperationException ex)
            {
                result.Exception = ex;
            }
            catch (Exception ex)
            {
                result.Exception = new WorkflowOperationException(MessageCodesSSO.ERR_ARUBACORESSO_GENERALFAILURE, ex);
            }

            return result;
        }

        private string GetCerberoPassword(string login)
        {
            var serviceManager = new ServiceManager();

            var cerberoSecService = serviceManager.GetCerberoSecService();
            ResponseOfGetUserPasswordResponseData userPasswordResult = null;
            try
            {
                userPasswordResult = cerberoSecService.GetUserPassword(new GetUserPasswordRequest
                {
                    Authorization = new CerberoAuthorization
                    {
                        CerberoUsr = CerberoUsr,
                        CerberoKey = CerberoKey
                    },
                    Data = new GetUserPasswordRequestData
                    {
                        UserName = login
                    },
                    IPRequest = clientIp
                }, companyId);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSSO.ERR_ARUBACORESSO_CERBERO_REQUESTFAILURE, ex);
            }

            if (!userPasswordResult.ResponseResult.Success)
            {
                throw new WorkflowOperationException(MessageCodesSSO.ERR_ARUBACORESSO_CERBERO_FAILURE.AddPar(userPasswordResult.ResponseResult.Result, userPasswordResult.ResponseResult.Message));
            }
            return userPasswordResult.ResponseData.Password;
        }

        private string GetAccessToken(string login, string password, CancellationToken cancellationToken, bool ignoreInvalidGrantError)
        {
            string accessToken = null;
            try
            {
                var keykloakInterface = new KeyCloakInterface(KeycloakApiUrl, KeycloakClientId, KeycloakClientSecret, login, password, KeycloakScope);
                accessToken = keykloakInterface.GetAccessToken(cancellationToken);
            }
            catch (WorkflowOperationException woe) when (IgnoreWrongUserCredentialsError(ignoreInvalidGrantError, woe.MessageCode.Code))
            {
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSSO.ERR_ARUBACORESSO_USERTOKEN_GENERALFAILURE, ex);
            }
            return accessToken;
        }

        private static bool IgnoreWrongUserCredentialsError(bool ignoreError, string messageCode) => ignoreError && messageCode == MessageCodesSSO.ERR_ARUBACORESSO_USERTOKEN_INVALIDRESPONSE_INVALIDGRANT.Code;
    }

    public class SsoResult
    {
        public string Token { get; set; }
        public bool IsSuccess { get; set; }
        public WorkflowOperationException Exception { get; set; }
    }
}