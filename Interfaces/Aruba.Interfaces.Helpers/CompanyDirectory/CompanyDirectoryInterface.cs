using Aruba.Business.ReadModel.Cerved;
using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;

namespace Aruba.Interfaces.Helpers.CompanyDirectory
{
    public class CompanyDirectoryInterface
    {
        private readonly string _apiUrlBase;
        private readonly string _clientId;
        private readonly string _clientSecret;
        private readonly string _KeycloakToken;

        public CompanyDirectoryInterface(string apiUrlBase, string clientId, string clientSecret)
        {
            _apiUrlBase = apiUrlBase;
            _clientId = clientId;
            _clientSecret = clientSecret;
        }
        public CompanyDirectoryInterface(string apiUrlBase, string clientId, string clientSecret, string KeycloakToken)
        {
            _apiUrlBase = apiUrlBase;
            _clientId = clientId;
            _clientSecret = clientSecret;
            _KeycloakToken = KeycloakToken;
        }

        public Business.ReadModel.Cerved.CompanyInfoCerved CompanyDirectoryCervedSearch(Business.DTO.CervedSearchRequest fiscalValidationSearch)
        {
            var uriBuilder = new UriBuilder(Path.Combine(_apiUrlBase, "search"));
            var query = HttpUtility.ParseQueryString(uriBuilder.Query);
            query.Add("query", fiscalValidationSearch.Query);
            query.Add("entityType", fiscalValidationSearch.EntityType);
            query.Add("hideDeleted", fiscalValidationSearch.HideDeleted.ToString());
            query.Add("ignoreDeleted", fiscalValidationSearch.IgnoreDeleted.ToString());
            query.Add("ignoreDeleted", fiscalValidationSearch.IgnoreDeleted.ToString());
            uriBuilder.Query = query.ToString();
            var companyInfoCerved = new CompanyInfoCerved();
            //string stringResponseResult = null;
            //string stringResponse = null;
            HttpResponseMessage response = null;
            try
            {
                using (var httpClient = new HttpClient())
                {
                    var authString = Convert.ToBase64String(Encoding.UTF8.GetBytes(_clientId + ":" + _clientSecret));

                    httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", authString);
                    // httpClient.DefaultRequestHeaders.Add("Authorization", string.Format("Basic {0}",authString));
                    response = httpClient.GetAsync(uriBuilder.ToString()).Result;
                    response.EnsureSuccessStatusCode();
                    //stringResponseResult = response.Content.ReadAsStringAsync().Result;
                    //stringResponse = response.ToString();

                    var responseDeserialized = JsonConvert.DeserializeObject<CompanyInfoCerved>(response.Content.ReadAsStringAsync().Result);
                    if (responseDeserialized != null)
                    {
                        companyInfoCerved = responseDeserialized;
                    }
                    if (companyInfoCerved.Companies.Count == 0)
                        throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_GETCOMPANYDIRECTORY_EMPTY);

                    if (companyInfoCerved.Companies[0].ActivityData.ActivityStatusCode == CompanyDirectorActivityStatusCode.Inactive.Value ||
                        companyInfoCerved.Companies[0].ActivityData.ActivityStatusCode == CompanyDirectorActivityStatusCode.Failed.Value ||
                        companyInfoCerved.Companies[0].ActivityData.ActivityStatusCode == CompanyDirectorActivityStatusCode.Ceased.Value ||
                        companyInfoCerved.Companies[0].ActivityData.ActivityStatusCode == CompanyDirectorActivityStatusCode.Cancelled.Value)
                        throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_GETCOMPANYDIRECTORY_DELETED);


                }
                return companyInfoCerved;
            }
            catch (HttpRequestException e)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_GETCOMPANYDIRECTORY_GENERIC, e);
                //throw new HttpRequestException("Entra al primo!  Result: "+ response.Content.ReadAsStringAsync().Result);

            }
            catch (Exception ex)
            {
                if (ex.Message == MessageCodesCustomer.ERR_CUSTOMER_GETCOMPANYDIRECTORY_EMPTY.Message ||
                   ex.Message == MessageCodesCustomer.ERR_CUSTOMER_GETCOMPANYDIRECTORY_DELETED.Message)
                    throw ex;
                else
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_GETCOMPANYDIRECTORY_GENERIC, ex);
                //  throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_GETCOMPANYDIRECTORY_GENERIC, ex);

            }
        }

        /// <summary>
        /// Get company by fiscal code with additional parameters.
        /// </summary>
        /// <param name="fiscalCode">The fiscal code of the company.</param>
        /// <param name="hidedeleted">Indicates if deleted companies should be hidden. Default is false.</param>
        /// <param name="limitdate">The maximum age acceptable for the requested data. If not provided, the data will always be retrieved from the cache if present.</param>
        /// <param name="dataset">Indicates the specific dataset to search on. Can be "ipa", "runts", or "cerved". If not provided, all datasets are searched.</param>
        /// <returns>The company directory response.</returns>
        /// <exception cref="WorkflowOperationException"></exception>
        public string GetCompanyByFiscalCode(string fiscalCode, bool hidedeleted = false, DateTime? limitdate = null, string dataset = null)
        {
            string token = _KeycloakToken;
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                // Build the query string with the parameters
                var queryParams = new List<string>
                {
                    $"hidedeleted={hidedeleted.ToString().ToLower()}"
                };

                if (limitdate.HasValue)
                {
                    queryParams.Add($"limitdate={limitdate.Value:yyyy-MM-ddTHH:mm:ssZ}");
                }

                if (!string.IsNullOrEmpty(dataset))
                {
                    queryParams.Add($"dataset={dataset}");
                }

                string queryString = string.Join("&", queryParams);
                string url = $"{_apiUrlBase}/companies/{fiscalCode}/?{queryString}";

                var response = client.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result;
                    return json;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return response.Content.ReadAsStringAsync().Result;
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_GETCOMPANYDIRECTORY_GENERIC, new Exception($"API returned {response.StatusCode}: {response.ReasonPhrase}"));
                }
            }
        }
    }
}