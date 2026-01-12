using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Cloud.Common
{
    public sealed class FPSWebApiCaller : IDisposable
    {
        class InsertOrUpdateRequest
        {
            public string Value { get; set; }
            public string Description { get; set; }
            public bool Enabled { get; set; }

            public InsertOrUpdateRequest(string value, string description, bool enabled)
            {
                Value = value;
                Description = description;
                Enabled = enabled;
            }
        }

        public class RiskAssessmentOrderResponse
        {
            public Guid Id { get; set; }
            public int AlgorithmId { get; set; }
            public bool Result { get; set; }
            public int Info { get; set; }
        }

        public class InsertInCloudBlacklistRequest
        {
            public string AccountCloud { get; set; }
            public string EmailComunicazioni { get; set; }
            public string CellulareComunicazioni { get; set; }
            public string EmailAnagrafica { get; set; }
            public string CellulareAnagrafica { get; set; }
            public string TelefonoAnagrafica { get; set; }
        }

        const string DEFAULT_DESC = "ACCOUNT CLOUD";

        HttpClient _client;
        readonly string _desc;
        bool _isDisposed;
        public int _riskAssessment_CompanyID;

        public FPSWebApiCaller()
        {
            _isDisposed = false;

            _client = new HttpClient();
            _client.BaseAddress = new Uri(ConfigurationManager.AppSettings["CloudFPS_Url"]);
            var username = ConfigurationManager.AppSettings["CloudFPS_FPSUsername"];
            var cryptedPwd = new SecureString() { IsCrypted = true };
            cryptedPwd.SetClearTextValue(ConfigurationManager.AppSettings["CloudFPS_FPSPassword"]);
            var password = cryptedPwd.GetClearTextValue();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Basic",
                Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"))
            );

            _desc = ConfigurationManager.AppSettings["CloudFPS_Description"].ToStringEx(DEFAULT_DESC);
            _riskAssessment_CompanyID = ConfigurationManager.AppSettings["CloudFPS_RiskAssessment_CompanyID"].ToInt(1);
        }

        private void EnsureIsNotDisposed()
        {
            if (_isDisposed)
                throw new ObjectDisposedException(nameof(FPSWebApiCaller));
        }


        #region CloudAbuse

        public async Task InsertInCloudAbuseBlacklist(IEnumerable<InsertInCloudBlacklistRequest> reqObj)
        {
            EnsureIsNotDisposed();

            await BlacklistCallService(
                method: HttpMethod.Post,
                requestUri: "api/KnownObjectCloud/PostKnownObjectCloud",
                body: reqObj);
        }

        public async Task RemoveFromCloudAbuseBlacklist(IEnumerable<string> cloudAccounts)
        {
            EnsureIsNotDisposed();

            await BlacklistCallService(
                method: HttpMethod.Delete,
                requestUri: "api/KnownObjectCloud/DeleteKnownObjectCloud",
                body: cloudAccounts);
        }

        #endregion

        #region CloudInt

        public async Task InsertInCloudIntBlacklist(IEnumerable<string> cloudAccounts)
        {
            EnsureIsNotDisposed();

            var reqs = cloudAccounts.Select(cloudAccount => new InsertOrUpdateRequest(cloudAccount, _desc, true)).ToArray();

            await BlacklistCallService(
                method: HttpMethod.Post,
                requestUri: "api/KnownObject/InsertUpdateKnownObjectsBlackListCloud",
                body: reqs);
        }

        public async Task RemoveFromCloudIntBlacklist(IEnumerable<string> cloudAccounts)
        {
            EnsureIsNotDisposed();

            var reqs = cloudAccounts.Select(cloudAccount => new InsertOrUpdateRequest(cloudAccount, _desc, false)).ToArray();

            await BlacklistCallService(
                method: HttpMethod.Post,
                requestUri: "api/KnownObject/InsertUpdateKnownObjectsBlackListCloud",
                body: reqs);
        }

        #endregion

        #region Cloud

        public async Task InsertInLoginCloudBlacklist(IEnumerable<string> cloudAccounts)
        {
            EnsureIsNotDisposed();

            var reqs = cloudAccounts.Select(cloudAccount => new InsertOrUpdateRequest(cloudAccount, _desc, true)).ToArray();

            await BlacklistCallService(
                method: HttpMethod.Post,
                requestUri: "api/KnownObject/InsertUpdateKnownObjectsBlackListAccountCloud",
                body: reqs);
        }

        public async Task RemoveFromLoginCloudBlacklist(IEnumerable<string> cloudAccounts)
        {
            EnsureIsNotDisposed();

            var reqs = cloudAccounts.Select(cloudAccount => new InsertOrUpdateRequest(cloudAccount, _desc, false)).ToArray();

            await BlacklistCallService(
                method: HttpMethod.Post,
                requestUri: "api/KnownObject/InsertUpdateKnownObjectsBlackListAccountCloud",
                body: reqs);
        }

        async Task BlacklistCallService(HttpMethod method, string requestUri, object body)
        {
            var jsonReq = JsonSerializer.ObjectToString(body);

            var res = await _client.SendAsync(new HttpRequestMessage
            {
                Content = new StringContent(jsonReq, Encoding.UTF8, "application/json"),
                Method = method,
                RequestUri = new Uri(requestUri, UriKind.Relative)
            });

            if (!res.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"FPS Response: {(int)res.StatusCode} {res.StatusCode} - {await res.Content.ReadAsStringAsync()}");
            }
        }

        #endregion


        #region RiskAssessment

        public async Task<RiskAssessmentOrderResponse> GetRiskAssessment(string orderId)
        {
            var res = await _client.GetAsync($"api/RiskAssessment?companyId={_riskAssessment_CompanyID}&orderId={orderId}");
            if (!res.IsSuccessStatusCode)
            {
                throw new FPSResponseException(res.StatusCode, await res.Content.ReadAsStringAsync());
            }
            return await res.Content.ReadAsAsync<RiskAssessmentOrderResponse>();
        }

        #endregion


        public void Dispose()
        {
            _client.Dispose();
            _isDisposed = true;
        }
    }


    public class FPSResponseException : Exception
    {
        public System.Net.HttpStatusCode StatusCode { get; private set; }

        public FPSResponseException(System.Net.HttpStatusCode statusCode, string response)
            : base($"FPS Response: {(int)statusCode} {statusCode} - {response}")
        {
            StatusCode = statusCode;
        }
    }
}
