using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.ArubaWF.DcServices;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.WebApi.DcService.Controllers.LicensePlesk
{
    public class LicensePleskController : ApiControllerBase
    {
        [HttpPost]
        public ApiResponse<ReadModel.ResponseCreateProcessPleskLicense> PostCreateLicensePlesk([FromBody] DTO.RequestCreateKey requestCreateKey)
        {
            var response = new ApiResponse<ReadModel.ResponseCreateProcessPleskLicense>();

            try
            {
                var validator = new LicensePleskValidator(this);
                validator.Validate(requestCreateKey);


                var requestCreateProcessPlesk = new DTO.RequestCreateProcessPleskLicense()
                {
                    PleskMethods = ReadModel.Enums.PleskMethods.CreateKey,
                    RequestCreateKey = requestCreateKey
                };


                var workflowResult = ExecuteWorkflowEx<DTO.RequestCreateProcessPleskLicense, ReadModel.ResponseCreateProcessPleskLicense>(requestCreateProcessPlesk, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.WFCreateProcessPleskLicense", false);

                response = new ApiResponse<ReadModel.ResponseCreateProcessPleskLicense>(workflowResult);

                if (workflowResult.Success && workflowResult.Body != null)
                {
                    response.Body = new ReadModel.ResponseCreateProcessPleskLicense()
                    {
                        IdCreateProcessPleskLicense = workflowResult.Body.IdCreateProcessPleskLicense
                    };
                }

            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<ReadModel.ResponseCreateProcessPleskLicense>(
                        MessageCodesLicensePlesk.ERR_LICENSEPLESK_PROCESS_CREATION_FAILED)
                    {
                        Success = false,
                        ExceptionMessage = ex.ToString(),
                        Body = null
                    };
            }

            return response;
        }
        [HttpPost]
        public ApiResponse<ReadModel.ResponseCreateProcessPleskLicense> PostTerminateLicensePlesk([FromBody] DTO.RequestTerminateKey requestTerminateKey)
        {
            var response = new ApiResponse<ReadModel.ResponseCreateProcessPleskLicense>();

            try
            {
                var validator = new LicensePleskTerminationValidator(this);
                validator.Validate(requestTerminateKey);


                TECHNO_SERV_ReadModelInterface technorailServerReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                TECHNO_PLESK_ReadModelInterface technoPleskReadModelInterface = new TECHNO_PLESK_ReadModelInterface(UserContext);

                ReadModel.PleskLicenseDetails licenseInfo = technoPleskReadModelInterface.GetInfoPleskLicense(requestTerminateKey.LicenseCode, 0);


                if (licenseInfo == null) {
                    throw new Exception("Can't obtain plesk license info by license code");
                }

                if (!licenseInfo.ServiceID.HasValue) {
                    throw new Exception("ServiceID is missing in Plesk license info");
                }

                if (requestTerminateKey.IsCustomerRequest) {

                    if (requestTerminateKey.ServiceID.Value != licenseInfo.ServiceID 
                        || !UserContext.IDAnagraficaTechnorail.HasValue 
                        || !technorailServerReadModel.IsOwnerOfDedicatedServer(requestTerminateKey.ServiceID.Value, UserContext.IDAnagraficaTechnorail.Value)) {
                        throw new Exception("Server not belongs to customer");
                    }

                    var serverDetails = technorailServerReadModel.GetDedicatedServerDetails(requestTerminateKey.ServiceID.Value);
                    if (serverDetails == null || serverDetails.HasUnpaidOrder || serverDetails.HasProcessingSddPaymentOrder || serverDetails.HasUnEvadedItems || !serverDetails.IsPleskLicenseActive)
                        throw new Exception("Server can't be terminate");


                    requestTerminateKey.NameTabService = licenseInfo.NomeTabServizio;
                    requestTerminateKey.OperatorTermination = UserContext.UserName;
                }
                // se viene dalla intranet il ServiceID è già corretto  

                if (requestTerminateKey.IsCustomerRequest || !requestTerminateKey.NameTabService.ToLower().Equals("serverdedicati"))
                {
                    requestTerminateKey.ServiceID = licenseInfo.ServiceID.Value;
                }
                var requestCreateProcessPlesk = new DTO.RequestCreateProcessPleskLicense()
                {
                    PleskMethods = ReadModel.Enums.PleskMethods.TerminateKey,
                    RequestTerminateKey = requestTerminateKey
                };

                var workflowResult = ExecuteWorkflowEx<DTO.RequestCreateProcessPleskLicense, ReadModel.ResponseCreateProcessPleskLicense>(requestCreateProcessPlesk, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.WFCreateProcessPleskLicense", false);

                response = new ApiResponse<ReadModel.ResponseCreateProcessPleskLicense>(workflowResult);

                if (workflowResult.Success && workflowResult.Body != null)
                {
                    response.Body = new ReadModel.ResponseCreateProcessPleskLicense()
                    {
                        IdCreateProcessPleskLicense = workflowResult.Body.IdCreateProcessPleskLicense
                    };
                }

            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<ReadModel.ResponseCreateProcessPleskLicense>(
                        MessageCodesLicensePlesk.ERR_LICENSEPLESK_PROCESS_TERMINATE_FAILED)
                    {
                        Success = false,
                        ExceptionMessage = ex.ToString(),
                        Body = null
                    };
            }

            return response;
        }
        [HttpPost]
       
        public ApiResponse<ReadModel.PleskLicensesServerDedicatiRichiesteResult>PostServerDedicatiCreateLicensePlesk([FromBody] DTO.ServerDedicatiCreateLicenzePlesk request)
        {
            return ExecuteWorkflow<DTO.ServerDedicatiCreateLicenzePlesk, ReadModel.PleskLicensesServerDedicatiRichiesteResult>(request, new PostServerDedicatiCreateLicensePleskValidator(this));

        }
        [HttpPost]
        public ApiResponse<ReadModel.PleskLicensesServerDedicatiRichiesteResult> PostServerDedicatiRichiesteLicenzePlesk([FromBody]DTO.ServerDedicatiRichiesteLicenzePlesk request)
        {
            return ExecuteWorkflow<DTO.ServerDedicatiRichiesteLicenzePlesk, ReadModel.PleskLicensesServerDedicatiRichiesteResult>(request, new PostServerDedicatiRichiesteLicenzePleskValidator(this));
        }
        [HttpPost]
        public ApiResponse<ReadModel.PleskLicensesNullWorkflowResult> PostSendEmailLicenzePlesk([FromBody]DTO.PleskLicensesServerDedicatiSendEmailRequest sendEmailData)
        {
            return ExecuteWorkflow<DTO.PleskLicensesServerDedicatiSendEmailRequest, ReadModel.PleskLicensesNullWorkflowResult>(sendEmailData);
        }
        [HttpGet]
        public ApiResponse<ReadModel.PleskLicensesServerDedicatiRichiesteInfoResult> GetServerDedicatiRichiesteLicenzePlesk(int? IDRichiesta, int? IDServizio, string TabServizio, int? IDPleskLicense, int? IDOrdine, bool? StatoRichiesta)
        {
            
        var response = new ApiResponse<ReadModel.PleskLicensesServerDedicatiRichiesteInfoResult>();

            try
            {
                var technorailReadModel = new TECHNO_PLESK_ReadModelInterface(UserContext);
                response.Body = technorailReadModel.GetServerDedicatiRichiesteLicenzePlesk(IDRichiesta, IDServizio, TabServizio, IDPleskLicense, IDOrdine, StatoRichiesta);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesLicensePlesk.ERR_LICENSEPLESK_GET_SERVER_DEDICATI_RICHIESTE, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }
        [HttpGet]
        public ApiResponse<ReadModel.ResponseGetKeyPlesk> GetKeyPleskProcess([FromUri]int IdCreatePleskLicense)
        {
            var response = new ApiResponse<ReadModel.ResponseGetKeyPlesk>();
            MessageCode errMsg = new MessageCode();
            response.Success = false;

            TECHNO_PLESK_ReadModelInterface technorailReadModel = new TECHNO_PLESK_ReadModelInterface(UserContext);
            ReadModel.PleskLicenseKeyInfo infoPleskLicense = new ReadModel.PleskLicenseKeyInfo();

            try
            {
                infoPleskLicense = technorailReadModel.GetKeyInfo(IdCreatePleskLicense);

                if (infoPleskLicense.Success)
                {
                    response.Success = true;
                    if (infoPleskLicense.PleskMethods == ReadModel.Enums.PleskMethods.CreateKey)
                    {
                        response.Body = new ReadModel.ResponseGetKeyPlesk
                        {
                            IdLicense = infoPleskLicense.Licenza.IDLicenza,
                            LicenseCode = infoPleskLicense.Licenza.CodiceLicenza,
                            AttivationCode = infoPleskLicense.Licenza.CodiceAttivazione
                        };
                    }
                    else if (infoPleskLicense.PleskMethods == ReadModel.Enums.PleskMethods.TerminateKey)
                    {
                        if (String.IsNullOrWhiteSpace(infoPleskLicense.ErrorMessage.Code))
                        {
                            errMsg = MessageCodesLicensePlesk.ERR_LICENSEPLESK_PLESKLICENSE_DOES_NOT_EXIST;
                            response.SetMessageCode(errMsg);
                            response.ExceptionMessage = errMsg.Message;
                        }
                        else
                        {
                            response.SetMessageCode(infoPleskLicense.ErrorMessage);
                            response.ExceptionMessage = infoPleskLicense.ErrorMessage.Message;
                        }
                    }                    
                }
                else
                {
                    if (String.IsNullOrWhiteSpace(infoPleskLicense.ErrorMessage.Code))
                    {
                        errMsg = MessageCodesLicensePlesk.ERR_LICENSEPLESK_PLESKLICENSE_DOES_NOT_EXIST;
                        response.SetMessageCode(errMsg);
                        response.ExceptionMessage = errMsg.Message;
                    }
                    else
                    {
                        response.SetMessageCode(infoPleskLicense.ErrorMessage);
                        response.ExceptionMessage = infoPleskLicense.ErrorMessage.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesLicensePlesk.ERR_LICENSEPLESK_GETKEYPLESKPROCESS_FAILED, ex));
                response.ExceptionMessage = ex.ToString();
            }
            return response;
        }

        [HttpGet]
        public ApiResponse<List<ReadModel.PleskLicenseDataPreview>> GetCodAndDescrByIDServer(int serverId)
        {
            var response = new ApiResponse<List<ReadModel.PleskLicenseDataPreview>>();
            response.Success = false;

            TECHNO_PLESK_ReadModelInterface technorailReadModel = new TECHNO_PLESK_ReadModelInterface(UserContext);
            TECHNO_SERV_ReadModelInterface technorailServerReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
            ReadModel.PleskLicenseDataPreview pleskLicensePreview = new ReadModel.PleskLicenseDataPreview();

            try
            {
                if (!UserContext.IDAnagraficaTechnorail.HasValue || !technorailServerReadModel.IsOwnerOfDedicatedServer(serverId, UserContext.IDAnagraficaTechnorail.Value))
                    //TODO updet msg code
                    throw new WorkflowOperationException(MessageCodesDedicatedServer.ERR_REBOOT_SERVER_NOT_BELONGS_TO_CUSTOMER);
                                
                response.Body = technorailReadModel.GetCodAndDescrByIDServer(serverId);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesLicensePlesk.ERR_LICENSEPLESK_GETCODANDDESCRBYIDSERVER_FAILED, ex));
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<List<ReadModel.PleskLicenseChildInfo>> GetPleskLicenseInfoWithAddsOn(string licenseCode)
        {
            var response = new ApiResponse<List<ReadModel.PleskLicenseChildInfo>>();
            response.Success = false;

            TECHNO_PLESK_ReadModelInterface technorailReadModel = new TECHNO_PLESK_ReadModelInterface(UserContext);
            TECHNO_SERV_ReadModelInterface technorailServerReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
            List<ReadModel.PleskLicenseChildInfo> pleskLicenseInfoWithAddsOn = new List<ReadModel.PleskLicenseChildInfo>();

            try
            {
                pleskLicenseInfoWithAddsOn = technorailReadModel.GetPleskLicenseInfoWithAddsOn(licenseCode);
                if (pleskLicenseInfoWithAddsOn != null)
                {
                    var serverId = pleskLicenseInfoWithAddsOn.FirstOrDefault(pl => pl.IDLicenzaMadre == null).ServiceID;
                    if (!UserContext.IDAnagraficaTechnorail.HasValue || !technorailServerReadModel.IsOwnerOfDedicatedServer(serverId.Value, UserContext.IDAnagraficaTechnorail.Value))
                        //TODO updet msg code
                        throw new WorkflowOperationException(MessageCodesDedicatedServer.ERR_REBOOT_SERVER_NOT_BELONGS_TO_CUSTOMER);

                }
                response.Body = pleskLicenseInfoWithAddsOn;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesLicensePlesk.ERR_LICENSEPLESK_GETCODANDDESCRBYIDSERVER_FAILED, ex));
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.PleskLicensesComunicazioniLicenzeInfoResult> GetComunicazioniLicenze(int? IDComunicazione, int? IDServizio, string TabServizio, int? IDLicenza, int? IDOrdine, bool? StatoInvio)
        {

            var response = new ApiResponse<ReadModel.PleskLicensesComunicazioniLicenzeInfoResult>();

            try
            {
                var technorailReadModel = new TECHNO_PLESK_ReadModelInterface(UserContext);
                response.Body = technorailReadModel.GetComunicazioniLicenze(IDComunicazione, IDServizio, TabServizio, IDLicenza, IDOrdine, StatoInvio);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesLicensePlesk.ERR_LICENSEPLESK_GET_COMUNICAZIONI_LICENZE, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.PleskLicensesNotificationTemplateInfoResult> GetNotificationTemplateLicenzePlesk(string TabServizio, int? IDServizio, int? IDOrdine, int? IDLicenzaMadre, string CodiceLicenza, string EmailCliente, bool parseTag)
        {
             var response = new ApiResponse<ReadModel.PleskLicensesNotificationTemplateInfoResult>();
            try
            {
                response.Body = LicensePleskNotificationHelper.Create(UserContext).GetNotificationTemplateLicenzePlesk(TabServizio, IDServizio, IDOrdine, IDLicenzaMadre, CodiceLicenza, EmailCliente, parseTag);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesLicensePlesk.ERR_LICENSEPLESK_NOTIFICATIONTEMPLATEINFO_EXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            

               

            return response;
        }
        
    }
}

