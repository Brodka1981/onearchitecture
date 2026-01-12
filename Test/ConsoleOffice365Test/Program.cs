using Aruba.Business.DTO;
using Aruba.Interfaces.Office365;
using Aruba.Interfaces.Office365.Models;
using Aruba.Interfaces.Office365.PowerShell;
using Microsoft.Store.PartnerCenter.Models.Agreements;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleOffice365Test
{
    //public class PartnerCenterCredentialProvider : Microsoft.Graph.IAuthenticationProvider
    //{
    //    private string accessToken;

    //    public PartnerCenterCredentialProvider(string accessToken)
    //    {
    //        this.accessToken = accessToken;
    //    }

    //    public Task AuthenticateRequestAsync(HttpRequestMessage request)
    //    {
    //        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

    //        return Task.FromResult(0);
    //    }
    //}

    class Program
    {
        static void Main(string[] args)
        {
            var domainName = "adasd..365.cloud";

            var customerDomainSuffix = DomainExtractAndConcatLevels(domainName, 2, 1);
            var customerDomainPrefix = DomainExtractLevel(domainName, 3);



            // TestProvisioning();

            // WFProcessOffice365Orders();

            // WFSendAdminAlertOffice365Email();

            var expiredRefreshToken = "eyJ0eXAiOiJKV1QiLCJhbGciOiJSUzI1NiIsIng1dCI6IkN0VHVoTUptRDVNN0RMZHpEMnYyeDNRS1NSWSIsImtpZCI6IkN0VHVoTUptRDVNN0RMZHpEMnYyeDNRS1NSWSJ9.eyJhdWQiOiJodHRwczovL2dyYXBoLndpbmRvd3MubmV0IiwiaXNzIjoiaHR0cHM6Ly9zdHMud2luZG93cy5uZXQvYTg2NDA0MmMtODkyYy00NjY3LWFmZDktYjhhMjIzMWYwZDY4LyIsImlhdCI6MTU4ODE1MDg1MSwibmJmIjoxNTg4MTUwODUxLCJleHAiOjE1ODgxNTQ3NTEsImFpbyI6IjQyZGdZQkFSVzc3ZytjZjdYVUhidlFvTDl1YzlCZ0E9IiwiYXBwaWQiOiI5Nzk3OTkyNi1lMDUzLTQzM2MtYjQ3YS1jZmUwODkzZmFmNzAiLCJhcHBpZGFjciI6IjEiLCJpZHAiOiJodHRwczovL3N0cy53aW5kb3dzLm5ldC9hODY0MDQyYy04OTJjLTQ2NjctYWZkOS1iOGEyMjMxZjBkNjgvIiwib2lkIjoiNGE2MzViMzEtOWRkMS00ZDU4LWJiM2UtM2MyMmFjNWJiMjdjIiwic3ViIjoiNGE2MzViMzEtOWRkMS00ZDU4LWJiM2UtM2MyMmFjNWJiMjdjIiwidGVuYW50X3JlZ2lvbl9zY29wZSI6IkVVIiwidGlkIjoiYTg2NDA0MmMtODkyYy00NjY3LWFmZDktYjhhMjIzMWYwZDY4IiwidXRpIjoiaG5NUnczMS1Oa2VLWUJnMEc3SVBBQSIsInZlciI6IjEuMCJ9.m0N7BCuDhBlZ9tTPLwa8WQE_H4fjy5gY3OGImbZcdw3eDlANcTPBnfMHHx3mk-bEuMBnLrDgV58pqGwW4cdQHLawIwCgM-zXOigRsgY5L8-cSd5iY3uX6t3vYODRA3yACs2APxD-3dCt4tM2tcPoeeoEqIB0x29z9J_vI1xQk0tWGP2uyOqTfxaCnEAx7qC0fLMAgVhm6DyJs1qCwRdWU_IvI1RLms99uhufUbTvalJJEyOKKeU2PsWt9kKSA1uG0jH6U_Pa_JBZaIxW9snUoqXIe4u-l6QRzR9mQnvE0Fc8nx2zMdiDe4TGga7nKXKmxjhVfT477z44z5tNvJJdLg";

            var secureString = new Aruba.SecureString(expiredRefreshToken);

            secureString.SecureData = "HPGNre2x4m8VPzLC4UNJ55ypztVmPRkFUlf2sI+EqQF+iKVfVZr5dKWoJYRkRLweN8lIXFLIHsivulg4Q3TUqc9eRlK61skTgfKQ33I+bq7hfX/2k07oTvzpPEGV7hWZEitYR9VwWG+f/QEZFBHoau4IdhqFKYRNqaMeUBdgtoq4MHI00LdoF8BXIpzeB4F6ZsjQdxR56ym6/9W/ma67lIF2GNTWD4UvmqpHmaSiIfonn8vHOtTJs2EpVkEj785bmjcetcBmD9+FUJvKDWLvDNDrHrL8iHzuaFBzEy80JQuQFLAEtF6wjcbeGJLIlYnvc/CPy07dIe0sCzkfKAemq9FWG+hECoBdBkDOaCddY7quW8eTWBHSd43uREZDDjHSlzREV/i24l+NVsrZtCzLubru9D2037pB/KNM3JMUIbisnmbMPDUZVyKkSJz+ssTGglp36BQWzvlw8bgK8GrNKhXwhkYd8NWhoHgFeRcOhMxPEH7G8iQM+35hQoatUq7ZcH2TT1YEO2bow6Xrhnhm3j5OaGYFKjeBrf5TVHEYsp42F+ILl4/LKrIXOg/UfQry/GRKKm0zMRReIjfUfj7f2PyNKKMgZAiFmUMmOVqiMsClhxkWodj6nUHwpq9+L8V46fBqz3PwIr01Af7RaVJ/GWqZWu3NIvwtFLohva9yqfpMUEIWeKPM9mVA34QbeYhZCOSXN8UweoR28MJuyy2i0gl+Ef8lcPan1O6kTUyuTSnkXSOaWubd/6tRSDJICdNB+cqxxi1M85g/2E4YQj7HWe6PEhPrAEy5/rkMONAJGB9z1qKx2oyGH8Inw7PSLP/pQj5Q3F+uU4FCCFE7pYOpm2LEpuJyAF+TmHX3g/8Enh81joM7OqghlfM6Z6KZP7fVp5F9IZNb0UuLw4RNVnPHuDuAu2b5vt4U9cSmVRJg8I20pqSTRDaBjB/nYk4j+Obxg5g0dKcJnf9XhrnOUcOravBgWLwQpT500YWR4Jgd2GPQa8FOI6OSvgBzl+0KALp+KdLbrS34bT5U+S5+RdIfaEdizmkvlOIgys6U+dCB1H8DCL3yZ7k09vLFVsirbIgSkWvBn+ToDqgo2q40rc6eZdvkOF203JRMld3Eiq3Y135AY8ZT8Yq367e7mmXxeKBYD37JMLTzKE5qA3W12VKcd5b/t5OPhErx8jKTwhM9fpHjUf+YHk6qE6qo8wvcREFy4A97XzikOiMrXrBReD4iQ4GRyEzyt9lcs1kmpbfWviUC7d3NQmx7Vr8XpgIAk8eLuznMWJaCBpyHylKUPP0jKo3tpHM8DwdceStZbu++VBvJM2Z5Mb72M5wXqOK96dLp";


            var clear = secureString.GetClearTextValue();

        }

        private static string DomainExtractAndConcatLevels(string domainName, params int[] levels)
        {
            var domain = new StringBuilder();

            for (int i = 0; i < levels.Length; i++)
            {
                if (domain.Length > 0) domain.Append(".");
                domain.Append(DomainExtractLevel(domainName, levels[i]));
            }

            return domain.ToString();
        }

        private static string DomainExtractLevel(string domainName, int level)
        {
            var index = level - 1;
            var revFragments = domainName.Split(new[] { '.' }, StringSplitOptions.RemoveEmptyEntries)
                .Reverse()
                .ToArray();

            if (revFragments.Length < index)
            {
                index = revFragments.Length - 1;
            }

            return revFragments[index].Trim();
        }

        private static void TestProvisioning()
        {
            var configuration = new ProvisioningConfig
            {
                Office365DomainNameTemplate = ConfigurationManager.AppSettings["Office365DomainNameTemplate"], // timestamp, testtimestamp, arubaloginid
                Office365PartnerCountry = ConfigurationManager.AppSettings["Office365PartnerCountry"],
                AssignLicenseToCustomerAdminUser = bool.Parse(ConfigurationManager.AppSettings["AssignLicenseToCustomerAdminUser"]),
                CustomerAdminUserRoles = new[] {
                    Office365DirectoryRoles.ServiceAdministrator,
                    Office365DirectoryRoles.ExchangeAdministrator,
                    Office365DirectoryRoles.SkypeAdministrator,
                    Office365DirectoryRoles.SharePointAdministrator,
                    Office365DirectoryRoles.UserAccountAdministrator,
                },
                MaxSafeRetrieveTries = 25,
                SleepDelay = 2000
            };

            var credentials = new PartnerAppAndUserCredentials
            {
                PartnerTenantId = ConfigurationManager.AppSettings["ManagingPartnerTenantId"],
                ApplicationId = ConfigurationManager.AppSettings["PartnerCenterNativeAppId"],
                ApplicationSecret = ConfigurationManager.AppSettings["PartnerCenterNativeAppSecret"],
                RefreshToken = ConfigurationManager.AppSettings["ResourcesRefreshToken"],
            };

            var partnerOperations = PartnerCenterUtil.GetUserPartnerOperationsAsync(credentials).Result;

            //var tokenResult = PartnerCenterUtil.LoginToGraph(credentials).Result;
            //var msOnlinePowerShellSession = new MsOnlinePowerShellSession(tokenResult.Item1, traceOutput: true);
            //var msOnlinePowerShellCmdLets = new MsOnlinePowerShellCmdLets(msOnlinePowerShellSession);


            var customerId = "f389c04f-7bad-4bac-b0ba-6a1c0cc012f0";
            var agreementType = "MicrosoftCustomerAgreement";

            //msOnlinePowerShellCmdLets.TryAddExternalDomain(new ProvisioningData()
            //{
            //    PartnerCenterCustomerId = customerId,
            //    Office365DomainName = "aaaaa.com"
            //});

            var microsoftAgreement = partnerOperations.AgreementDetails.ByAgreementType(agreementType).Get().Items.Single();

            var microsoftCustomerAgreements = partnerOperations.Customers.ById(customerId)
                .Agreements.ByAgreementType(agreementType)
                .Get();

            if (microsoftCustomerAgreements.TotalCount == 0)
            {
                var createdAgreement = partnerOperations.Customers.ById(customerId).Agreements.Create(new Agreement()
                {
                    UserId = "cb00e2c6-8622-4357-8459-fc5b05511fe0",
                    PrimaryContact = new Microsoft.Store.PartnerCenter.Models.Agreements.Contact()
                    {
                        FirstName = "FRANCESCA",
                        LastName = "FRANCESCA",
                        Email = "l.battistini@fastcode.it",
                        PhoneNumber = "+39 335522554"
                    },
                    TemplateId = microsoftAgreement.TemplateId,
                    DateAgreed = DateTime.UtcNow,
                    Type = agreementType
                });
            }

            //// app with tenant consent
            //var confidentialClientApplication = Microsoft.Identity.Client.ConfidentialClientApplicationBuilder
            //.Create("84286207-df07-4331-9ef3-8e791a0e25cb")
            //.WithTenantId("07c43cdf-4a73-4ed8-acf9-e1c0149dd022") // customerId
            //.WithClientSecret("Rc4uw87b=oT5mDlGLYe@M=X-/g3OR628")
            //.Build();

            //var authProvider = new Microsoft.Graph.Auth.ClientCredentialProvider(confidentialClientApplication);

            //// graphtoken of tenant
            //// var authProvider = new PartnerCenterCredentialProvider(graphAccessToken);

            //// Create a new instance of GraphServiceClient with the authentication provider.
            //var graphClient = new Microsoft.Graph.GraphServiceClient(authProvider);

            //var domains = await graphClient.Domains.Request().GetAsync();

        }

        private static void WFSendAdminAlertOffice365Email()
        {
            var json = @"{
	""IsAsync"": false,
	""MessageId"": null,
	""ParentMessageId"": null,
	""WorkflowClassAssembly"": null,
	""WorkflowClassName"": null,
	""QueueConfigName"": null,
	""WorkflowParameters"": [{}],
	""ReferenceId"": null,
	""ReferenceValue"": null,
	""ClientIP"": ""127.0.0.1"",
	""AppName"": ""Scheduler"",
	""SessionID"": ""a20ef2c7-dad2-40c0-957e-ee533599bb6b"",
	""RequestID"": ""d28a5d09-5e7d-4f56-a777-5d36d1ad11ee"",
	""Controller"": null,
	""Action"": null,
	""Version"": null,
	""UserContext"": {
		""UserID"": 49,
		""UserName"": ""admin-cart@aruba.it"",
		""UserStatus"": 1,
		""SubjectID"": 1,
		""SubjectCode"": ""ARUBA"",
		""SubjectTypeID"": 2,
		""SubjectType"": 2,
		""SubjectStatusID"": 1,
		""CompanyID"": 1,
		""CompanyCode"": ""ARUBA"",
		""CompanyTypeID"": 2,
		""CompanyType"": 2,
		""CompanyStatusID"": 1,
		""CompanyCompatibilityLevelId"": 2,
		""CompanyCompatibilityLevel"": 2,
		""CompanyCerberoCompanyId"": 1,
		""ParentCompanyBrandID"": 0,
		""ParentCompanyBrandCode"": ""PLATFORM"",
		""IDAnagraficaTechnorail"": null,
		""UseCache"": false
	},
	""Login"": ""admin-cart@aruba.it"",
	""CompanyID"": 1
}";
            var messageBrokerRequest = JsonConvert.DeserializeObject<Aruba.MessageBrokerSystem.Entities.MessageBrokerRequest>(json);

            var param = new SendAdminAlertOffice365Email();
            param.Message = "well done";

            messageBrokerRequest.AddWorkflowParameter(param);
            messageBrokerRequest.WorkflowClassAssembly = "Aruba.Workflow.Office365";
            messageBrokerRequest.WorkflowClassName = "Aruba.Workflow.Office365.Schedulers.WFSendAdminAlertOffice365Email";
            messageBrokerRequest.Controller = "SchedulerConsole";
            messageBrokerRequest.ClientIP = "::1";
            messageBrokerRequest.AppName = "App";
            messageBrokerRequest.SessionID = Guid.NewGuid().ToString();
            messageBrokerRequest.RequestID = Guid.NewGuid().ToString();
            messageBrokerRequest.IsAsync = true;

            var response = new Aruba.MessageBrokerSystem.Client.Producer().EnqueueMessage(messageBrokerRequest);
        }
        
        private static void WFProcessOffice365Orders()
        {
            var json = @"{
	""IsAsync"": false,
	""MessageId"": null,
	""ParentMessageId"": null,
	""WorkflowClassAssembly"": null,
	""WorkflowClassName"": null,
	""QueueConfigName"": null,
	""WorkflowParameters"": [{
		""Name"": ""ProcessOffice365OrdersRequest"",
		""Value"": {
			""$type"": ""Aruba.Business.DTO.ProcessOffice365OrdersRequest, Aruba.Business.DTO"",
			""NumberOfElements"": 100
		}
	}],
	""ReferenceId"": null,
	""ReferenceValue"": null,
	""ClientIP"": ""127.0.0.1"",
	""AppName"": ""Scheduler"",
	""SessionID"": ""a20ef2c7-dad2-40c0-957e-ee533599bb6b"",
	""RequestID"": ""d28a5d09-5e7d-4f56-a777-5d36d1ad11ee"",
	""Controller"": null,
	""Action"": null,
	""Version"": null,
	""UserContext"": {
		""UserID"": 49,
		""UserName"": ""admin-cart@aruba.it"",
		""UserStatus"": 1,
		""SubjectID"": 1,
		""SubjectCode"": ""ARUBA"",
		""SubjectTypeID"": 2,
		""SubjectType"": 2,
		""SubjectStatusID"": 1,
		""CompanyID"": 1,
		""CompanyCode"": ""ARUBA"",
		""CompanyTypeID"": 2,
		""CompanyType"": 2,
		""CompanyStatusID"": 1,
		""CompanyCompatibilityLevelId"": 2,
		""CompanyCompatibilityLevel"": 2,
		""CompanyCerberoCompanyId"": 1,
		""ParentCompanyBrandID"": 0,
		""ParentCompanyBrandCode"": ""PLATFORM"",
		""IDAnagraficaTechnorail"": null,
		""UseCache"": false
	},
	""Login"": ""admin-cart@aruba.it"",
	""CompanyID"": 1
}";
            var messageBrokerRequest = JsonConvert.DeserializeObject<Aruba.MessageBrokerSystem.Entities.MessageBrokerRequest>(json);

            var param = new ProcessOffice365OrdersRequest();
            param.NumberOfChildInstances = 1;
            param.NumberOfElements = 100;

            messageBrokerRequest.AddWorkflowParameter(param);
            messageBrokerRequest.WorkflowClassAssembly = "Aruba.Workflow.Office365";
            messageBrokerRequest.WorkflowClassName = "Aruba.Workflow.Office365.Schedulers.WFProcessOffice365Orders";
            messageBrokerRequest.Controller = "SchedulerConsole";
            messageBrokerRequest.ClientIP = "::1";
            messageBrokerRequest.AppName = "App";
            messageBrokerRequest.SessionID = Guid.NewGuid().ToString();
            messageBrokerRequest.RequestID = Guid.NewGuid().ToString();
            messageBrokerRequest.IsAsync = true;

            var response = new Aruba.MessageBrokerSystem.Client.Producer().EnqueueMessage(messageBrokerRequest);
        }
    }
}
