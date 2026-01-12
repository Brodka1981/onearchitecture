using Aruba.Business.ReadModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Aruba.Interfaces.Helpers
{
    public class HostingHedDomainsInterface
    {
        private readonly string _apiUrlBase;
        private readonly string _accessToken;

        public HostingHedDomainsInterface(string apiUrlBase, string accessToken)
        {
            _apiUrlBase = apiUrlBase;
            _accessToken = accessToken;
        }

        public List<CustomerDomainsResponse> GetOwnerDomains(int anagraficaId)
        {
            var uriBuilder = new UriBuilder(Path.Combine(_apiUrlBase, "owner/domains"));
            var query = HttpUtility.ParseQueryString(uriBuilder.Query);
            query.Add("anagraficaId", anagraficaId.ToString());
            uriBuilder.Query = query.ToString();

            try
            {
                var ownerDomainsResponseList = new List<CustomerDomainsResponse>();
                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
                    var response = httpClient.GetAsync(uriBuilder.ToString()).Result;
                    response.EnsureSuccessStatusCode();
                    var responseDeserialized = JsonConvert.DeserializeObject<List<CustomerDomainsResponse>>(response.Content.ReadAsStringAsync().Result);
                    if (responseDeserialized.Any())
                    {
                        ownerDomainsResponseList = responseDeserialized;
                    }
                }
                return ownerDomainsResponseList;
            }
            catch (HttpRequestException e)
            {
                throw new HttpRequestException(e.Message);
            }
        }

        public CustomerDomainsAlignResponse OwnerDomainsAlign(List<CustomerDomainsResponse> customerDomains)
        {
            CustomerDomainsAlignResponse customerDomainsAlignResponse = new CustomerDomainsAlignResponse();
            customerDomainsAlignResponse.Domains = new List<DomainAlignResponse>();
            try
            {
                int maxSize = 0;
                Int32.TryParse(ConfigurationManager.AppSettings["Hosting.Hed.Domains.MaxSizeDomainsList"], out maxSize);
                List<List<CustomerDomainsResponse>> listCustomerDomains = new List<List<CustomerDomainsResponse>>();
                while (customerDomains.Any())
                {
                    listCustomerDomains.Add(customerDomains.Take(maxSize).ToList());
                    customerDomains = customerDomains.Skip(maxSize).ToList();
                }
                foreach (var s in listCustomerDomains)
                {
                    var resp = PostOwnerDomainsAlign(s);
                    customerDomainsAlignResponse.ErrorsCount += resp.ErrorsCount;
                    customerDomainsAlignResponse.Domains.AddRange(resp.Domains);
                }
                //await Task.Run(() => Parallel.ForEach(listCustomerDomains, s =>
                //{
                //    var resp = PostOwnerDomainsAlign(s);
                //    customerDomainsAlignResponse.ErrorsCount += resp.ErrorsCount;
                //    customerDomainsAlignResponse.Domains.AddRange(resp.Domains);
                //}));

            }

            catch (HttpRequestException e)
            {
                throw new HttpRequestException(e.Message);
            }

            return customerDomainsAlignResponse;
        }
        private CustomerDomainsAlignResponse PostOwnerDomainsAlign(List<CustomerDomainsResponse> customerDomains)
        {
            var uriBuilder = new UriBuilder(Path.Combine(_apiUrlBase, "owner/domains/align"));
            var customerDomainsAlignResponse = new CustomerDomainsAlignResponse();
            try
            {

                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
                    var json = JsonConvert.SerializeObject(customerDomains);
                    var stringData = new StringContent(json, Encoding.UTF8, "application/json");
                    var response = httpClient.PostAsync(uriBuilder.Uri, stringData).Result;
                    if (response.StatusCode != System.Net.HttpStatusCode.OK && response.StatusCode != System.Net.HttpStatusCode.Accepted)
                    {
                        throw new HttpRequestException(response.ReasonPhrase);
                    }
                    customerDomainsAlignResponse = JsonConvert.DeserializeObject<CustomerDomainsAlignResponse>(response.Content.ReadAsStringAsync().Result);
                }

            }
            catch (HttpRequestException e)
            {
                throw new HttpRequestException(e.Message);
            }

            return customerDomainsAlignResponse;
        }
    }
}
