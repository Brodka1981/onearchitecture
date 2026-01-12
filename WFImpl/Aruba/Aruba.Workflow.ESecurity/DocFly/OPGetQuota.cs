using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.ExternalProviders.DocFly;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace Aruba.Workflow.ESecurity.DocFly
{
    public class OPGetQuota : OperationBase<Business.DTO.UsernameRequest, Business.DTO.QuotaResponse, NullWorkflowOperationValidator<Business.DTO.UsernameRequest>>
    {
        private readonly Dictionary<int, DocFlyProvisioningService> subConsProvisioningServices;

        public int DocFlyVersion;

        public OPGetQuota(Business.DTO.UsernameRequest parameter) : base(parameter)
        {
            subConsProvisioningServices = new Dictionary<int, DocFlyProvisioningService>();

            // DocFly3
            string docFlyApiBaseUri = ConfigurationManager.AppSettings["SubConservation.DocFly3ApiBaseUri"] ?? "";
            if (!docFlyApiBaseUri.EndsWith("/")) docFlyApiBaseUri += "/";
            subConsProvisioningServices.Add(3, new DocFlyProvisioningService(3, docFlyApiBaseUri,
                ConfigurationManager.AppSettings["SubConservation.DocFly3ApiUserName"] ?? "",
                ConfigurationManager.AppSettings["SubConservation.DocFly3ApiClientSecret"] ?? "",
                int.Parse(ConfigurationManager.AppSettings["SubConservation.DocFly3ApiValidity"] ?? ""),
                ConfigurationManager.AppSettings["SubConservation.DocFly3ApiClientId"] ?? "",
                ConfigurationManager.AppSettings["SubConservation.DocFly3Provider"] ?? ""));

            // DocFly2
            docFlyApiBaseUri = ConfigurationManager.AppSettings["SubConservation.DocFlyApiBaseUri"] ?? "";
            if (!docFlyApiBaseUri.EndsWith("/")) docFlyApiBaseUri += "/";
            subConsProvisioningServices.Add(2,new DocFlyProvisioningService(docFlyApiBaseUri,
                ConfigurationManager.AppSettings["SubConservation.DocFlyApiUserName"] ?? "",
                ConfigurationManager.AppSettings["SubConservation.DocFlyApiPassword"] ?? ""));
        }

        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse() { }

        public override void Run()
        {
            try
            {
                var par = Parameter;

                using (var session = subConsProvisioningServices[DocFlyVersion].SignIn())
                {
                    var docFlyGetQuotaResponse = session.GetQuota(par);

                    if (docFlyGetQuotaResponse == null)
                        throw new Exception("GetQuota return null");

                    if (!docFlyGetQuotaResponse.Success)
                        throw new Exception(docFlyGetQuotaResponse.ErrorMessage);

                    Result = docFlyGetQuotaResponse.Data;
                }
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_DOCFLY_GET_QUOTA.AddPar(e.Message));
            }
        }
        
    }
}
