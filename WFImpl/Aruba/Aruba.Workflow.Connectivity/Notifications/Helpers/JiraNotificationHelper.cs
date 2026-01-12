using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Notifications.Helpers
{
    class JiraNotificationHelper
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["Connectivity.JiraNotifications.ApiUrl"];

        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["Connectivity.JiraNotifications.RequestTimeoutSec"].ToIntNull();

        private static readonly string ServiceUsername = ConfigurationManager.AppSettings["Connectivity.JiraNotifications.ServiceUsername"];
        private static readonly string ServicePassword = ConfigurationManager.AppSettings["Connectivity.JiraNotifications.ServicePassword"];

        private static readonly string Component = ConfigurationManager.AppSettings["Connectivity.JiraNotifications.Component.Connectivity"];
        private static readonly string BusinessLine = ConfigurationManager.AppSettings["Connectivity.JiraNotifications.BusinessLine"];
        private static readonly string ExternalSystem = ConfigurationManager.AppSettings["Connectivity.JiraNotifications.ExternalSystem"];

        private static readonly string CF_BusinessLine = ConfigurationManager.AppSettings["Connectivity.JiraNotifications.CustomFields.BusinessLine"];
        private static readonly string CF_ExternalSystem = ConfigurationManager.AppSettings["Connectivity.JiraNotifications.CustomFields.ExternalSystem"];
        private static readonly string CF_ExternalRefId = ConfigurationManager.AppSettings["Connectivity.JiraNotifications.CustomFields.ExternalRefId"];

        public string Project { get; private set; }

        public JiraNotificationHelper()
        {
            SetContext(null); // initialize with default context
        }

        public JiraIssueId CreateIssue(JiraIssueData data)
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
                                { "name", data.Component ?? Component}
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
            if (data.DueDate.HasValue)
            {
                fields["duedate"] = data.DueDate;
            }

            var requestBody = new { fields };

            request.Content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");

            JiraIssueId result = null;
            using (request)
            {
                HttpResponseMessage response = SendJiraRequest(request);
                using (response)
                {
                    string responseContent = TryGetResponseContent(response);

                    if (!response.IsSuccessStatusCode)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_JIRARESPONSEERROR.AddPar((int)response.StatusCode, responseContent));
                    }

                    try
                    {
                        result = JsonConvert.DeserializeObject<JiraIssueId>(responseContent);
                    }
                    catch
                    {
                        // for now it's not critical to have the issue ID, so we don't care
                        // it's more important that the returned HTTP status is ok, which means that the jira issue was created
                        // if in this case we would raise an error because we were not able to parse the response (while HTTP status is ok) then we would cause a retry of the operation which would result in a duplicate task created
                    }
                }
            }

            return result ?? new JiraIssueId();
        }

        public JiraNotificationHelper SetContext(ReadModel.Enums.FiberServiceOrderCustomerType? orderCustomerType)
        {
            switch (orderCustomerType)
            {
                case ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra:
                    Project = ConfigurationManager.AppSettings["Connectivity.JiraNotifications.Project.PianetaFibra"];
                    break;

                default:
                    Project = ConfigurationManager.AppSettings["Connectivity.JiraNotifications.Project"];
                    break;
            }

            return this;
        }

        public JiraNotificationHelper SetContext(int serviceId, DELIVERY_ReadModelInterface readModelInterface)
        {
            ReadModel.FiberService service = readModelInterface.GetFiberService(serviceId);
            return SetContext(service?.FiberServiceOrderCustomerTypeId);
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
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_JIRAREQUESTFAILURE, ex);
                }
            }

            return response;
        }

        private string TryGetResponseContent(HttpResponseMessage response)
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
        public DateTime? DueDate { get; set; }
        public string ExternalReferenceId { get; set; }
        public string Component { get; set; }
    }

    class JiraIssueId
    {
        public string Id { get; set; }
        public string Key { get; set; }
    }
}