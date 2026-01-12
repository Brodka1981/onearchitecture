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

    public class OPUpdateDocFlyCustomerData : OperationBase<DTO.ESecurity.DocFlyAllineaAnagraficaRequest, DTO.ESecurity.DocFlyAllineaAnagraficaResponse, NullWorkflowOperationValidator<DTO.ESecurity.DocFlyAllineaAnagraficaRequest>>
    {
        #region private
        //private readonly DocFlyProvisioningService subConsProvisioningService;
        private readonly Dictionary<int, DocFlyProvisioningService> subConsProvisioningService;
        #endregion

        #region prop
        public Dictionary<int, DocFlyProvisioningService> SubConservationProvisioningService
        {
            get
            {
                return subConsProvisioningService;
            }
        }
        #endregion

        public OPUpdateDocFlyCustomerData(DTO.ESecurity.DocFlyAllineaAnagraficaRequest parameter) : base(parameter)
        {
            subConsProvisioningService = new Dictionary<int, DocFlyProvisioningService>();

            // V2
            string docFlyApiBaseUri = ConfigurationManager.AppSettings["SubConservation.DocFlyApiBaseUri"] ?? "";
            if (!docFlyApiBaseUri.EndsWith("/")) docFlyApiBaseUri += "/";
            int docFlyTimeoutInMs;
            if (!int.TryParse(ConfigurationManager.AppSettings["SubConservation.DocFlyTimeoutInMilliseconds"] ?? "", out docFlyTimeoutInMs)) docFlyTimeoutInMs = 2000;
            subConsProvisioningService.Add(2, new DocFlyProvisioningService(2,
                docFlyApiBaseUri,
                ConfigurationManager.AppSettings["SubConservation.DocFlyApiUserName"] ?? "",
                ConfigurationManager.AppSettings["SubConservation.DocFlyApiPassword"] ?? "",
                docFlyTimeoutInMs));

            // V3
            docFlyApiBaseUri = ConfigurationManager.AppSettings["SubConservation.DocFly3ApiBaseUri"] ?? "";
            if (!docFlyApiBaseUri.EndsWith("/")) docFlyApiBaseUri += "/";
            if (!int.TryParse(ConfigurationManager.AppSettings["SubConservation.DocFly3ApiValidity"] ?? "", out docFlyTimeoutInMs)) docFlyTimeoutInMs = 2000;

            subConsProvisioningService.Add(3, new DocFlyProvisioningService(3,
                docFlyApiBaseUri,
                ConfigurationManager.AppSettings["SubConservation.DocFly3ApiUserName"] ?? "",
                ConfigurationManager.AppSettings["SubConservation.DocFly3ApiClientSecret"] ?? "",
                docFlyTimeoutInMs,
                ConfigurationManager.AppSettings["SubConservation.DocFly3ApiClientId"] ?? "",
                ConfigurationManager.AppSettings["SubConservation.DocFly3Provider"] ?? ""
                ));

        }

        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse() { }

        public override void Run()
        {
            try
            {
                DTO.ESecurity.DocFlyAllineaAnagraficaResponse sendResults
                    = new DTO.ESecurity.DocFlyAllineaAnagraficaResponse()
                    {
                        DatiAnagrafica = Parameter.CodiceFiscale,
                        ErrorCode = null,
                        ErrorMessage = null,
                        Succeeded = true,
                        ServiceId = null
                    };

                foreach (string username in Parameter.ListUsers)
                {
                    int docFlyVersion = GetMigrationStatus(username).GetDocFlyVersionFromMigrationStatus();
                    switch (docFlyVersion)
                    {
                        case 2:
                            sendResults = updateDataDF2(username);
                            break;

                        case 3:
                            sendResults = updateDataDF3(username);
                            break;


                    }

                    if (!sendResults.Succeeded)
                    {
                        break;
                    }
                }

                if (!sendResults.Succeeded)
                {
                    throw new Exception(sendResults.ErrorMessage);
                    //var m = new MessageCode("ERR_DOCFLY_UPDATE_DOCFLY_CUSTOMER_DATA", Result.ErrorMessage, MessageCode.enMessageType.Error);
                    //throw new WorkflowOperationException(m);
                    //throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_ARTICLEID_MAPPING_NOT_FOUND.AddPar(product.ProductCode));
                }
            }


            catch (Exception e)
            {
                var m = new MessageCode("ERR_DOCFLY_UPDATE_DATA4", e.ToString(), MessageCode.enMessageType.Error);
                m.Message = e.ToString();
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

        private DTO.ESecurity.DocFlyAllineaAnagraficaResponse updateDataDF2(string user)
        {
            DTO.ESecurity.DocFlyAllineaAnagraficaResponse sendResults
                    = new DTO.ESecurity.DocFlyAllineaAnagraficaResponse()
                    {
                        DatiAnagrafica = Parameter.CodiceFiscale,
                        ErrorCode = null,
                        ErrorMessage = null,
                        Succeeded = true,
                        ServiceId = null
                    };

            using (var session = SubConservationProvisioningService[2].SignIn())
            {
                if (!string.IsNullOrEmpty(user))
                {
                    Parameter.username = user;
                    CreateUserResponse docFlyCreateUserResponse = session.UpdateData(Parameter);
                    if (docFlyCreateUserResponse != null && !docFlyCreateUserResponse.Success)
                    {
                        sendResults.Succeeded = false;
                        sendResults.ErrorMessage = " OPUpdateDocFlyCustomerData(), username=" + Parameter.username + "   " + docFlyCreateUserResponse.ErrorMessage;
                        sendResults.ErrorCode = docFlyCreateUserResponse.ErrorCode;
                    }
                }
            }

            return sendResults;
        }

        private DTO.ESecurity.DocFlyAllineaAnagraficaResponse updateDataDF3(string user)
        {
            DTO.ESecurity.DocFlyAllineaAnagraficaResponse sendResults
                       = new DTO.ESecurity.DocFlyAllineaAnagraficaResponse()
                       {
                           DatiAnagrafica = Parameter.CodiceFiscale,
                           ErrorCode = null,
                           ErrorMessage = null,
                           Succeeded = true,
                           ServiceId = null
                       };

            using (var session = SubConservationProvisioningService[3].SignIn())
            {
                if (!string.IsNullOrEmpty(user))
                {
                    Parameter.username = user;
                    CreateUserResponse docFlyCreateUserResponse = session.UpdateData(Parameter);
                    if (docFlyCreateUserResponse != null && !docFlyCreateUserResponse.Success)
                    {
                        sendResults.Succeeded = false;
                        sendResults.ErrorMessage = " OPUpdateDocFlyCustomerData(), username=" + Parameter.username + "   " + docFlyCreateUserResponse.ErrorMessage;
                        sendResults.ErrorCode = docFlyCreateUserResponse.ErrorCode;
                    }
                }
            }

            return sendResults;
        }
    }
}
