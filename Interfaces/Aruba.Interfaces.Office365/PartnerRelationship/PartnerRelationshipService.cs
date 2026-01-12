using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Office365.PartnerRelationship.Models;

namespace Aruba.Interfaces.Office365.PartnerRelationship
{
    public class PartnerRelationshipService
    {
        private readonly HttpClient _httpClient;
        public PartnerRelationshipService()
        {
            _httpClient = new HttpClient();
        }
        public async Task<GetDelegatedAdminRelationshipsResponse> GetDelegatedAdminRelationshipsAsync(string tenantIdCustomer, string accessToken)
        {
            try
            {
                string url = $"https://traf-pcsvcadmin-prod.trafficmanager.net/CustomerServiceAdminApi/Web/v1/delegatedAdminRelationships?$count=true&$filter=customer%2FtenantId+eq+%27{tenantIdCustomer}%27";
                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

                HttpResponseMessage response = await _httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<GetDelegatedAdminRelationshipsResponse>(content);
                }
                else 
                {
                    throw new Exception($"Failed to retrieve Delegated Admin Relationships for tenant {tenantIdCustomer}.\n Status code: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}