using Aruba.Interfaces.Office365.MicrosoftGraph.Models;
using Aruba.Interfaces.Office365.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Office365.MicrosoftGraph
{
    public class GraphApiService
    {
        private static readonly TraceSource trace = new TraceSource("Office365Provisioning");
        private readonly HttpClient _httpClient;
        private readonly string _accessToken;
        private readonly string baseAddress = "https://graph.microsoft.com/v1.0/";

        public GraphApiService(string accessToken)
        {
            _accessToken = accessToken;
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(baseAddress)
            };
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _accessToken);
        }


        #region Pure Graph
        public async Task<List<DirectoryRoles>> GetDirectoryRoleIdsAsync()
        {
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync("directoryRoles?$select=id,deletedDateTime,description,displayName,roleTemplateId");
                
                string jsonResponse = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    dynamic roles = JsonConvert.DeserializeObject<dynamic>(jsonResponse);
                    var roleList = new List<DirectoryRoles>();

                    foreach (var role in roles.value)
                    {
                        var roleObject = new DirectoryRoles
                        {
                            Id = role.id,
                            DeletedDateTime = role.deletedDateTime,
                            Description = role.description,
                            DisplayName = role.displayName,
                            RoleTemplateId = role.roleTemplateId
                        };
                        roleList.Add(roleObject);
                    }

                    return roleList;
                }
                else
                {
                    throw new Exception($"Failed to retrieve directory roles. Status code: {response.StatusCode}\n  Content:\n  {jsonResponse}");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<User>> GetUsersAsync()
        {
            try
            {
                var requestUrl = "users?$select=displayName,givenName,jobTitle,mail,preferredLanguage,surname,userPrincipalName,id";

                HttpResponseMessage response = await _httpClient.GetAsync(requestUrl);

                string jsonResponse = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    dynamic responseDynamic = JsonConvert.DeserializeObject<dynamic>(jsonResponse);
                    var users = new List<User>();

                    // Assumi che dynamicData sia un'enumerazione di oggetti che rappresentano gli utenti
                    foreach (var data in responseDynamic.value)
                    {
                        var user = new User
                        {
                            DisplayName = data.displayName,
                            GivenName = data.givenName,
                            JobTitle = data.jobTitle,
                            Mail = data.mail,
                            PreferredLanguage = data.preferredLanguage,
                            Surname = data.surname,
                            UserPrincipalName = data.userPrincipalName,
                            Id = data.id
                        };

                        users.Add(user);
                    }

                    return users;
                }
                else
                {
                    throw new Exception($"Failed to retrieve users. Status code: {response.StatusCode}\n  Content:\n  {jsonResponse}");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //userPrincipalName == email
        public async Task<User> GetUserByUserPrincipalNameAsync(string userPrincipalName)
        {
            try
            {
                var requestUrl = $"users?$select=displayName,givenName,jobTitle,mail,preferredLanguage,surname,userPrincipalName,id&$filter=userPrincipalName eq '{userPrincipalName}'";

                HttpResponseMessage response = await _httpClient.GetAsync(requestUrl);

                string jsonResponse = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    dynamic responseDynamic = JsonConvert.DeserializeObject<object>(jsonResponse);
                    foreach (var data in responseDynamic.value)
                    {
                        return new User
                        {
                            DisplayName = data.displayName,
                            GivenName = data.givenName,
                            JobTitle = data.jobTitle,
                            Mail = data.mail,
                            PreferredLanguage = data.preferredLanguage,
                            Surname = data.surname,
                            UserPrincipalName = data.userPrincipalName,
                            Id = data.id
                        };
                    }
                    return null;
                }
                else
                {
                    throw new Exception($"Failed to retrieve user {userPrincipalName}. Status code: {response.StatusCode}\n  Content:\n  {jsonResponse}");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task AddUserToDirectoryRoleAsync(string roleId, string userId)
        {
            try
            {
                var requestUrl = $"directoryRoles/{roleId}/members/$ref";
                var jsonBody = $"{{ \"@odata.id\" : \"https://graph.microsoft.com/v1.0/directoryObjects/{userId}\" }}";
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(requestUrl, content);

                string jsonResponse = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Failed to add user to directory role. Status code: {response.StatusCode}\n  Content:\n  {jsonResponse}");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<DomainDnsRecord>> GetVerificationDnsRecordsAsync(string domainId)
        {
            try
            {
                var requestUrl = $"domains/{domainId}/verificationDnsRecords";

                HttpResponseMessage response = await _httpClient.GetAsync(requestUrl);

                string jsonResponse = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {

                    var jObject = JObject.Parse(jsonResponse);
                    var valueToken = jObject["value"];
                    var records = new List<DomainDnsRecord>();

                    foreach (var jsonObject in valueToken)
                    {
                        switch (jsonObject["@odata.type"].ToString())
                        {
                            case "#microsoft.graph.domainDnsTxtRecord":
                                records.Add(jsonObject.ToObject<DomainDnsTxtRecord>());
                                break;
                            case "#microsoft.graph.domainDnsMxRecord":
                                records.Add(jsonObject.ToObject<DomainDnsMxRecord>());
                                break;
                        }
                    }

                    return records;
                }
                else
                {
                    throw new Exception($"Failed to retrieve verification DNS records. Status code: {response.StatusCode}\n  Content:\n  {jsonResponse}");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<Models.Domain> GetDomainAsync(string domainId)
        {
            try
            {
                var requestUrl = $"domains/{domainId}?$select=authenticationType,availabilityStatus,id,isAdminManaged,isDefault,isInitial,isRoot,isVerified,supportedServices,passwordValidityPeriodInDays,passwordNotificationWindowInDays,state";

                HttpResponseMessage response = await _httpClient.GetAsync(requestUrl);

                string jsonResponse = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var jObject = JObject.Parse(jsonResponse);

                    var domain = new Models.Domain
                    {
                        AuthenticationType = jObject["authenticationType"]?.ToString(),
                        AvailabilityStatus = jObject["availabilityStatus"]?.ToString(),
                        Id = jObject["id"]?.ToString(),
                        IsAdminManaged = jObject["isAdminManaged"]?.ToObject<bool?>(),
                        IsDefault = jObject["isDefault"]?.ToObject<bool?>(),
                        IsInitial = jObject["isInitial"]?.ToObject<bool?>(),
                        IsRoot = jObject["isRoot"]?.ToObject<bool?>(),
                        IsVerified = jObject["isVerified"]?.ToObject<bool?>(),
                        SupportedServices = jObject["supportedServices"]?.ToObject<List<string>>(),
                        PasswordValidityPeriodInDays = jObject["passwordValidityPeriodInDays"]?.ToObject<int?>(),
                        PasswordNotificationWindowInDays = jObject["passwordNotificationWindowInDays"]?.ToObject<int?>(),
                        State = jObject["state"]?.ToObject<int?>()
                    };

                    return domain;
                }
                else
                {
                    throw new Exception($"Failed to retrieve verification DNS records. Status code: {response.StatusCode}\n  Content:\n  {jsonResponse}");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<ResultWithException<bool>> CreateDomainAsync(string domainId)
        {
            try
            {
                var requestUrl = "domains";
                var requestBody = new
                {
                    id = domainId
                };
                var jsonBody = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(requestUrl, content);
                string jsonResponse = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    return new ResultWithException<bool> { Result = true};
                }
                else
                {
                    return new ResultWithException<bool> { Result = false, Exception = new Exception($"Failed to create domain. Status code: {response.StatusCode}\n  Content:\n  {jsonResponse}")};
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<DelegatedAdminRelationship>> GetAllDelegatedAdminRelationshipsAsync()
        {
            try
            {
                var requestUrl = "tenantRelationships/delegatedAdminRelationships?$select=id,displayName,duration,status,createdDateTime,activatedDateTime,lastModifiedDateTime,endDateTime,autoExtendDuration,customer,accessDetails";

                HttpResponseMessage response = await _httpClient.GetAsync(requestUrl);

                string jsonResponse = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {

                    GetAllDelegatedAdminRelationshipsAsyncResult relationships = JsonConvert.DeserializeObject<GetAllDelegatedAdminRelationshipsAsyncResult>(jsonResponse);
                    return relationships.Value;
                }
                else
                {
                    throw new Exception($"Failed to retrieve delegated admin relationships. Status code: {response.StatusCode}\n  Content:\n  {jsonResponse}");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<DelegatedAdminRelationship>> GetDelegatedAdminRelationshipsByCustomerTenantIdAsync(string customerTenantId)
        {
            try
            {
                var requestUrl = $"tenantRelationships/delegatedAdminRelationships?$filter=customer/tenantId eq '{customerTenantId}'&$select=id,displayName,duration,status,createdDateTime,activatedDateTime,lastModifiedDateTime,endDateTime,autoExtendDuration,customer,accessDetails";

                HttpResponseMessage response = await _httpClient.GetAsync(requestUrl);

                string jsonResponse = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {

                    GetAllDelegatedAdminRelationshipsAsyncResult relationships = JsonConvert.DeserializeObject<GetAllDelegatedAdminRelationshipsAsyncResult>(jsonResponse);
                    return relationships.Value;
                }
                else
                {
                    throw new Exception($"Failed to retrieve delegated admin relationships for customerTenantId:{customerTenantId}. Status code: {response.StatusCode}\n  Content:\n  {jsonResponse}");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<DelegatedAdminRelationship> GetDelegatedAdminRelationshipsByDisplayNameAsync(string displayName)
        {
            try
            {
                var relationships = await GetAllDelegatedAdminRelationshipsAsync();
                return relationships.Where(x => x.DisplayName.Equals(displayName)).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<DelegatedAdminRelationship> GetDefaultDelegatedAdminRelationshipsByCustomerTenantIdAsync(string customerTenantId)
        {
            try
            {
                var relationships = await GetDelegatedAdminRelationshipsByCustomerTenantIdAsync(customerTenantId);
                if (relationships.Count == 0)
                {
                    throw new ArgumentNullException($"No admin relationship founded");
                }
                return relationships.Where(x => x.DisplayName.ToLower().Contains("default") && x.Customer.TenantId.Equals(customerTenantId)).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<ResultWithException<bool>> CreateDelegatedAdminRelationshipAsync(string customerTenantId, string customerName, string roleDefinitionId)
        {
            try
            {
                var requestUrl = "tenantRelationships/delegatedAdminRelationships";
                var random = Guid.NewGuid().ToString("N").Substring(0, 5);
                var displayName = $"Amministrazione_{customerName}_{random}";

                var requestBody = new
                {
                    displayName,
                    duration = "P730D",
                    customer = new
                    {
                        tenantId = customerTenantId,
                        displayName = customerName
                    },
                    accessDetails = new
                    {
                        unifiedRoles = new[]
                        {
                            new
                            {
                                roleDefinitionId
                            }
                        }
                    },
                    autoExtendDuration = "P0D"
                };

                var jsonBody = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(requestUrl, content);

                string jsonResponse = await response.Content.ReadAsStringAsync();

                var result = new ResultWithException<bool>() { Result = false};
                if (response.IsSuccessStatusCode)
                {
                    result.Result = true;
                }
                else
                {
                    string errorMessage = "";
                    var responseDeserialized = JsonConvert.DeserializeObject<dynamic>(jsonResponse);
                    if ((responseDeserialized as JObject).ContainsKey("error"))
                    {
                        errorMessage = (string)responseDeserialized.error.message;
                    }
                    result.Exception = new Exception($"Cannot Create Delegated Relationship for customer {customerTenantId} and roleId {roleDefinitionId}. Error: {errorMessage}");
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<ResultWithException<bool>> AutoExtendDelegatedAdminRelationshipAsync(string delegatedAdminRelationshipid)
        {
            try
            {
                var result = new ResultWithException<bool>() { Result = false };
                var requestUrl = $"{baseAddress}tenantRelationships/delegatedAdminRelationships/{delegatedAdminRelationshipid}";

                var requestBody = new
                { 
                    autoExtendDuration = "P180D" 
                };

                var jsonBody = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                var request = new HttpRequestMessage(new HttpMethod("PATCH"), requestUrl) { Content = content };

                var response = await _httpClient.SendAsync(request);

                string jsonResponse = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    result.Result = true;
                }
                else
                {
                    string errorMessage = "";
                    var jsonresponse = await response.Content.ReadAsStringAsync();
                    var responseDeserialized = JsonConvert.DeserializeObject<dynamic>(jsonresponse);
                    if ((responseDeserialized as JObject).ContainsKey("error"))
                    {
                        errorMessage = (string)responseDeserialized.error.message;
                    }
                    result.Exception = new Exception($"Cannot Extend Delegated Relationship for relationship {delegatedAdminRelationshipid}. Error: {errorMessage}");
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<ResultWithException<bool>> VerifyDomainAsync(string domainId)
        {
            var result = new ResultWithException<bool>();
            string jsonResponse = "";
            try
            {
                var requestUrl = $"domains/{domainId}/verify";
                var requestBody = new
                {
                    id = domainId
                };
                var jsonBody = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(requestUrl, content);

                jsonResponse = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    result.Result = true;
                    result.Exception = null;
                }
                else
                {
                    result.Result = false;
                    var respose = JsonConvert.DeserializeObject<dynamic>(jsonResponse);
                    if ((respose as JObject).ContainsKey("error"))
                    {
                        result.Exception = new Exception((string)respose.error.message);
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                throw (new Exception($"accesstoken: {_accessToken} | JsonResponse: {jsonResponse}\n ", ex));
            }
        }

        public async Task<bool> SetDomainDefaultAsync(string domainId)
        {
            try
            {
                var requestUrl = $"domains/{domainId}";
                var requestBody = new
                {
                    isDefault = true
                };

                var jsonBody = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                var request = new HttpRequestMessage(new HttpMethod("PATCH"), requestUrl) { Content = content };

                var response = await _httpClient.SendAsync(request);

                string jsonResponse = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    throw new Exception($"Failed to set domain {domainId} as default. Status code: {response.StatusCode}\n  Content:\n  {jsonResponse}");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<GetSecurityEnabledGroupsAsyncResponse>> GetSecurityEnabledGroupsAsync()
        {
            try
            {
                var requestUrl = "groups?$filter=securityEnabled eq true&$select=id,displayName";

                HttpResponseMessage response = await _httpClient.GetAsync(requestUrl);

                string jsonResponse = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {

                    var jObject = JObject.Parse(jsonResponse);
                    var valueToken = jObject["value"];

                    dynamic groups = JsonConvert.DeserializeObject<dynamic>(jsonResponse);
                    List<GetSecurityEnabledGroupsAsyncResponse> groupList = new List<GetSecurityEnabledGroupsAsyncResponse>();

                    foreach (var group in groups.value)
                    {
                        groupList.Add(new GetSecurityEnabledGroupsAsyncResponse
                        {
                            Id = group.id,
                            DisplayName = group.displayName
                        });
                    }

                    return groupList;
                }
                else
                {
                    throw new Exception($"Failed to retrieve security-enabled groups. Status code: {response.StatusCode}\n  Content:\n  {jsonResponse}");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<GetSecurityEnabledGroupsAsyncResponse> GetSecurityEnabledGroupsByDisplayNameAsync(string displayName)
        {
            try
            {
                var relationships = await GetSecurityEnabledGroupsAsync();
                return relationships.Where(x => x.DisplayName.ToLower().Equals(displayName.ToLower())).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<PostAccessAssignmentAsyncResponseList.PostAccessAssignmentAsyncResponse>> GetAccessAssignmentsAsync(string delegatedAdminRelationshipId)
        {
            try
            {
                var requestUrl = $"tenantRelationships/delegatedAdminRelationships/{delegatedAdminRelationshipId}/accessAssignments?$select=id,status,createdDateTime,lastModifiedDateTime,lastModifiedDateTime,accessContainer,accessDetails";

                HttpResponseMessage response = await _httpClient.GetAsync(requestUrl);

                string jsonResponse = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var assignments = JsonConvert.DeserializeObject<PostAccessAssignmentAsyncResponseList>(jsonResponse);
                    return assignments.Value;
                }
                else
                {
                    throw new Exception($"Failed to retrieve access assignments for delegatedAdminRelationship {delegatedAdminRelationshipId}. Status code: {response.StatusCode}\n  Content:\n  {jsonResponse}");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<ResultWithException<bool>> PostAccessAssignmentAsync(string delegatedAdminRelationshipId, string groupId)
        {
            try
            {
                var requestUrl = $"tenantRelationships/delegatedAdminRelationships/{delegatedAdminRelationshipId}/accessAssignments";

                var requestBody = new
                {
                    accessContainer = new
                    {
                        accessContainerId = groupId,
                        accessContainerType = "securityGroup"
                    },
                    accessDetails = new
                    {
                        unifiedRoles = new[]
                        {
                    new { roleDefinitionId = "7be44c8a-adaf-4e2a-84d6-ab2649e08a13" },
                    new { roleDefinitionId = "e8611ab8-c189-46e8-94e1-60213ab1f814" },
                    new { roleDefinitionId = "fe930be7-5e62-47db-91af-98c3a49a38b1" },
                    new { roleDefinitionId = "729827e3-9c14-49f7-bb1b-9608f156bbb8" },
                    new { roleDefinitionId = "4d6ac14f-3453-41d0-bef9-a3e0c569773a" },
                    new { roleDefinitionId = "9b895d92-2cd3-44c7-9d02-a6ac2d5ea5c3" },
                    new { roleDefinitionId = "158c047a-c907-4556-b7ef-446551a6b5f7" },
                    new { roleDefinitionId = "f023fd81-a637-4b56-95fd-791ac0226033" },
                    new { roleDefinitionId = "9360feb5-f418-4baa-8175-e2a00bac4301" },
                    new { roleDefinitionId = "88d8e3e3-8f55-4a1e-953a-9b9898b8876b" },
                    new { roleDefinitionId = "f2ef992c-3afb-46b9-b7cf-a126ee74c451" },
                    //new { roleDefinitionId = "8329153b-31d0-4727-b945-745eb3bc5f31" },
                }
                    }
                };

                var requestBodyJson = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(requestBodyJson, Encoding.UTF8, "application/json");


                HttpResponseMessage response = await _httpClient.PostAsync(requestUrl, content);

                string jsonResponse = await response.Content.ReadAsStringAsync();

                var result = new ResultWithException<bool>() { Result = false };
                if (response.IsSuccessStatusCode)
                {
                    result.Result = true;
                }
                else
                {
                    string errorMessage = "";
                    var responseDeserialized = JsonConvert.DeserializeObject<dynamic>(jsonResponse);
                    if ((responseDeserialized as JObject).ContainsKey("error"))
                    {
                        errorMessage = (string)responseDeserialized.error.message;
                    }
                    if (String.IsNullOrWhiteSpace(errorMessage) && errorMessage.Contains("The resource already exists"))
                    {
                        result.Result = true;
                        return result;
                    }
                    result.Exception = new Exception($"Cannot Add Group {groupId} with Entra Roles to relationship {delegatedAdminRelationshipId}, Error: {errorMessage}");
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        ///*
        // * Si occupa di confermare un contratto (in PostAgreementBody presente id del contratto per partnercenter)
        // * Obbligatorio per acquistare una subscription
        // * In dashboard è l'equivalente di Customer- Account - Customer acceptance confirmed by partner - Edit
        // */
        //public async Task<bool> PostAgreementAsync(string customerID, string userId, PrimaryContact primaryContact)
        //{
        //    try
        //    {
        //        var requestUrl = $"customers/{customerID}/agreements";

        //        var requestBody = new PostAgreementBody(userId, primaryContact);

        //        var requestBodyJson = JsonConvert.SerializeObject(requestBody);
        //        var content = new StringContent(requestBodyJson, Encoding.UTF8, "application/json");

        //        HttpResponseMessage response = await _httpClient.PostAsync(requestUrl, content);

        //        if (response.IsSuccessStatusCode)
        //        {
        //            return true;
        //        }
        //        else
        //        {
        //            return false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
        #endregion

        public async Task SetUserRoles(List<string> roleTemplateIds, string userId)
        {
            List<string> rolesIds = new List<string>();
            var roles = await GetDirectoryRoleIdsAsync();

            rolesIds = roles.Where(x => roleTemplateIds.Contains(x.RoleTemplateId)).Select(x => x.Id as string).ToList();

            foreach (string id in rolesIds)
            {
                try
                {
                    await AddUserToDirectoryRoleAsync(id, userId);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public async Task<ProvisioningData> UpdateVerificationStatus(ProvisioningData data)
        {
            data.Office365DomainNameVerificationLabel = "";
            data.Office365DomainNameVerified = false;

            var dnsVerifications = await GetVerificationDnsRecordsAsync(data.Office365DomainName);
            foreach (var dnsVerification in dnsVerifications)
            {
                if (dnsVerification is DomainDnsTxtRecord)
                {
                    var txtRecord = (DomainDnsTxtRecord)dnsVerification;
                    data.Office365DomainNameVerificationLabel = txtRecord.Text;
                    break;
                }
            }

            if (!string.IsNullOrWhiteSpace(data.Office365DomainNameVerificationLabel))
            {
                var domain = await GetDomainAsync(data.Office365DomainName);
                if (domain.State == 1)
                {
                    trace.TraceEvent(TraceEventType.Warning, 0, $"domain {data.Office365DomainName} status verified.");

                    data.Office365DomainNameVerified = true;
                }
            }
            return data;
        }

        public async Task<ProvisioningData> TryAddExternalDomain(ProvisioningData data)
        {
            if (data == null)
                throw new ArgumentNullException("data");

            var createDomainResult = await CreateDomainAsync(data.Office365DomainName);

            if (createDomainResult.Result == false)
            {
                trace.TraceEvent(TraceEventType.Warning, 0, $"an error occurred while registering domain {data.Office365DomainName} as an office365 domain. {createDomainResult.Exception.Message}");
                var domain = await GetDomainAsync(data.Office365DomainName);
                if (domain == null || !(domain?.State == null))
                {
                    throw new Exception($"Microsoft Graph, Error in Get Domain {data.Office365DomainName}, state non found");
                }
                else
                {
                    bool domainVerified = domain.State == 1;
                    trace.TraceEvent(TraceEventType.Warning, 0, string.Format("domain {0} verified: {1}", data.Office365DomainName, domainVerified));
                    data.Office365DomainNameVerified = domainVerified;
                }
            }
            // domain verification dns records
            if (!data.Office365DomainNameVerified)
            {
                var dnsVerifications = await GetVerificationDnsRecordsAsync(data.Office365DomainName);
                foreach (var dnsVerification in dnsVerifications)
                {
                    if (dnsVerification is DomainDnsTxtRecord)
                    {
                        var txtRecord = (DomainDnsTxtRecord)dnsVerification;
                        data.Office365DomainNameVerificationLabel = txtRecord.Text;
                        break;
                    }
                }
            }
            return data;
        }

        public async Task<ResultWithException<ProvisioningData>> TryConfirmExternalDomain(ProvisioningData data)
        {
            ResultWithException<ProvisioningData> result = new ResultWithException<ProvisioningData> { };
            if (data == null) throw new ArgumentNullException("data");

            var domainVerified = false;
            var domain = await GetDomainAsync(data.Office365DomainName);

            if ((domain.State == null) && domain != null)
            {
                domainVerified = domain.State == 1;
                if (!domainVerified)
                {
                    var verifyResult = await VerifyDomainAsync(data.Office365DomainName);
                    if (!verifyResult.Result)
                    {
                        result.Exception = verifyResult.Exception;
                        if (!verifyResult.Exception.Message.Contains("Domain verification failed") &&
                            !verifyResult.Exception.Message.Contains("VerificationMissing") &&
                            !verifyResult.Exception.Message.Contains("Try again later") &&
                            !verifyResult.Exception.Message.Contains("Domain is already verified.")
                            )
                        {
                            throw new Exception($"Error while verify domain calling domains/{{domainId}}/verify: {verifyResult.Exception.Message}");
                        }
                    }
                }

                // check again
                domain = await GetDomainAsync(data.Office365DomainName);
                if (domain != null && domain.IsVerified == true)
                {
                    data.Office365DomainNameVerified = true;
                    domainVerified = domain.IsDefault == false;
                }

            }

            if (domainVerified)
            {
                data.Office365DomainNameVerified = await SetDomainDefaultAsync(data.Office365DomainName);
            }
            
            result.Result = data;
            
            return result;
        }

        public async Task Test()
        {
            try
            {
                var test = await GetAllDelegatedAdminRelationshipsAsync();
                bool verified = false;
                var dnsVerifications = await GetVerificationDnsRecordsAsync("repartosdo.it");
                //var dnsVerifications = await _graphClient.Domains[data.Office365DomainName].VerificationDnsRecords.GetAsync();
                foreach (var dnsVerification in dnsVerifications)
                {

                    if (dnsVerification is DomainDnsTxtRecord)
                    {
                        verified = true;
                        break;
                    }
                    //if (dnsVerification.OdataType.Contains("microsoft.graph.domainDnsMxRecord"))
                    //{
                    //    var test = dnsVerification.AdditionalData;
                    //}
                }
                //data.Office365DomainNameVerificationLabel = "MS=" /*+ labelFragments[0]*/;

                if (verified)
                {
                    var domain = await GetDomainAsync("repartosdo.it");
                    if ((domain.State == null) && domain != null && domain.State == 1)
                    {
                        var _ = "";
                    }
                }
            }
            catch (Exception)
            {
            }
        }
    }
}
