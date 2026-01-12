using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace Aruba.Workflow.ArubaWF.CustomerDocument
{
    class JiraNotificationHelper
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["DocFly.JiraNotifications.ApiUrl"];

        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["DocFly.JiraNotifications.RequestTimeoutSec"].ToIntNull();

        private static readonly string ServiceUsername = ConfigurationManager.AppSettings["DocFly.JiraNotifications.ServiceUsername"];
        private static readonly string ServicePassword = ConfigurationManager.AppSettings["DocFly.JiraNotifications.ServicePassword"];

        private static readonly string Project = ConfigurationManager.AppSettings["DocFly.JiraNotifications.Project"];
        private static readonly string Component = ConfigurationManager.AppSettings["DocFly.JiraNotifications.Component"];
        private static readonly string BusinessLine = ConfigurationManager.AppSettings["DocFly.JiraNotifications.BusinessLine"];
        private static readonly string ExternalSystem = ConfigurationManager.AppSettings["DocFly.JiraNotifications.ExternalSystem"];
        private static readonly string CF_BusinessLine = ConfigurationManager.AppSettings["DocFly.JiraNotifications.CustomFields.BusinessLine"];
        private static readonly string CF_ExternalSystem = ConfigurationManager.AppSettings["DocFly.JiraNotifications.CustomFields.ExternalSystem"];
        private static readonly string CF_ExternalRefId = ConfigurationManager.AppSettings["DocFly.JiraNotifications.CustomFields.ExternalRefId"];

        public void CreateIssue(JiraIssueData data)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/issue/");

            var fields = new JObject()
            {
                { "issuetype", new JObject {
                        { "name", "Task" }
                    }
                },
                { "project", new JObject {
                        { "key", Project }
                    }
                },
                { "priority", new JObject {
                        { "name", "High" }
                    }
                },
                { "summary", data.Summary },
                { "description", data.Description },
                { "labels", data.Label != null ? new JArray { data.Label } : null },
                { "components", new JArray {
                            new JObject {
                                { "name", Component }
                        }
                    }
                }
            };

            if (!string.IsNullOrWhiteSpace(CF_BusinessLine))
            {
                fields[CF_BusinessLine] = new JArray {
                        new JObject {
                            { "key", BusinessLine }
                    }
                };
            }
            if (!string.IsNullOrWhiteSpace(CF_ExternalSystem))
            {
                fields[CF_ExternalSystem] = new JObject {
                    { "value", ExternalSystem }
                };
            }
            if (!string.IsNullOrWhiteSpace(CF_ExternalRefId))
            {
                fields[CF_ExternalRefId] = data.ExternalReferenceId;
            }

            var requestBody = new { fields };

            request.Content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");

            using (request)
            {
                HttpResponseMessage response = SendJiraRequest(request);
                using (response)
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_NOTIFICATIONS_COMMON_JIRARESPONSEERROR.AddPar((int)response.StatusCode, GetResponseContent(response)));
                    }
                }
            }
        }

        private HttpResponseMessage SendJiraRequest(HttpRequestMessage request)
        {
            ServiceManager.SetApplicationTls();

            HttpResponseMessage response;

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                if (RequestTimeoutSec.HasValue)
                {
                    client.Timeout = TimeSpan.FromSeconds(RequestTimeoutSec.Value);
                }

                if (!string.IsNullOrWhiteSpace(ServiceUsername) && !string.IsNullOrWhiteSpace(ServicePassword))
                {
                    byte[] byteArray = Encoding.ASCII.GetBytes($"{ServiceUsername}:{ServicePassword}");
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                }

                try
                {
                    response = client.SendAsync(request).GetAwaiter().GetResult();
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_NOTIFICATIONS_COMMON_JIRAREQUESTFAILURE, ex);
                }
            }

            return response;
        }

        private string GetResponseContent(HttpResponseMessage response)
        {
            string responseContent;

            try
            {
                responseContent = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            }
            catch
            {
                responseContent = string.Empty;
            }

            return responseContent;
        }
    }

    class JiraIssueData
    {
        public string Summary { get; set; }
        public string Description { get; set; }
        public string Label { get; set; }
        public string ExternalReferenceId { get; set; }
    }
}