using System;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using System.Collections.Generic;
using Aruba.Workflow.ESecurity.ExternalProviders.DocFly;
using System.Configuration;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    using Aruba.Workflow.ESecurity.SubConservation;
    using MessageBrokerSystem.Entities;

    public class OPGetInfoAzienda : OperationBase<DTO.GetInfoAziendaRequest, DTO.GetInfoAziendaResponse, NullWorkflowOperationValidator<DTO.GetInfoAziendaRequest>>
    {
        private readonly Dictionary<int, DocFlyProvisioningService> subConsProvisioningServices;

        public int DocFlyVersion = -1;

        public OPGetInfoAzienda(DTO.GetInfoAziendaRequest parameter) : base(parameter)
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
            subConsProvisioningServices.Add(2, new DocFlyProvisioningService(docFlyApiBaseUri,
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
                DTO.GetInfoAziendaResponse docFlyCreateUserResponse;

                // Valore non impostato dal chiamante
                if (DocFlyVersion == -1)
                {
                    DocFlyVersion = GetMigrationStatus(Parameter.username).GetDocFlyVersionFromMigrationStatus();
                }

                using (var session = subConsProvisioningServices[DocFlyVersion].SignIn())
                {
                    docFlyCreateUserResponse = session.GetInfoAzienda(Parameter);
                    if (docFlyCreateUserResponse != null && !docFlyCreateUserResponse.Success)
                    {
                        docFlyCreateUserResponse.ErrorMessage += " username = " + Parameter.username;
                    }
                }
                Result = docFlyCreateUserResponse;

                if (!docFlyCreateUserResponse.Success)
                {
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_DOCFLY_UPDATE_DATA.AddPar(Result.ErrorMessage));
                }
            }
            catch (Exception e)
            {
                var m = new MessageCode("ERR_DOCFLY_GET_INFO_AZIENDA", e.ToString(), MessageCode.enMessageType.Error);
                throw new WorkflowOperationException(m);
            }
        }

        private DTO.MigrationStatusResponse GetMigrationStatus(string username)
        {
            DocFly.OPGetMigrationStatus getMigrationStatus = new DocFly.OPGetMigrationStatus(new DTO.UsernameRequest()
            {
                Username = username,
            });

            getMigrationStatus.Run();

            return getMigrationStatus.Result;
        }
    }
}
