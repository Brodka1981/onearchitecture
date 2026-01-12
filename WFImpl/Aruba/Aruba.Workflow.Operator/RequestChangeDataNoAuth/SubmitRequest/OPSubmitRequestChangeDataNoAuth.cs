using System;
using System.Linq;
using System.Collections.Generic;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Business.DTO;
using System.Threading.Tasks;
using NTF = Aruba.WebApi.Client.Notifications;
using Aruba.Workflow.Operator.RequestChangeDataNoAuth.Common;
using System.Net;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Helpers.KeyCloak;
using Aruba.Interfaces.Helpers;
using System.Configuration;

namespace Aruba.Workflow.Operator
{
    public class OPSubmitRequestChangeDataNoAuth : OperationBase<DTO.RequestChangeDataNoAuthSubmitRequest, bool, NullWorkflowOperationValidator<DTO.RequestChangeDataNoAuthSubmitRequest>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSubmitRequestChangeDataNoAuth(DTO.RequestChangeDataNoAuthSubmitRequest parameter) : base(parameter) { }
      
        public override void Run()
        {
            var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);

            try
            {
                //  ...............................................................................................
                //      Validation for value of InsOTPSMSValidIP && InsOTPEmailValidIP Validation
                //  ...............................................................................................
                if (!Parameter.InsOTPSMSValidIP.Is_Valid_IP_Format())
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.VLD_IP_FORMAT_INVALID);
                if (!Parameter.InsOTPEmailValidIP.Is_Valid_IP_Format())
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.VLD_IP_FORMAT_INVALID);

                var procedureInterne_ReadModelInterface = new ProcedureInterne_ReadModelInterface(UserContext);
                var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                procedureInterne_ModelInterface.BeginTransaction();

                var requestDetail = procedureInterne_ReadModelInterface.RequestChangeDataNoAuth_GetRequestDetail(Parameter.RequestId);

                if (requestDetail == null)
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.REQUEST_NOT_FOUND.AddPar(Parameter.RequestId.ToString()));
                }
                else if (requestDetail.State != RequestChangeDataNoAuthState.Draft)
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.SUBMIT_REQUEST_VALIDATION.AddPar("Request not in Draft state"));
                }
                else if (requestDetail.RequestType == RequestChangeDataNoAuthType.ArubaLogin && 
                        (!Parameter.InsOTPSMSValidDate.HasValue || string.IsNullOrWhiteSpace(Parameter.InsOTPSMSValidIP)))
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.SUBMIT_REQUEST_VALIDATION.AddPar("OTP data required"));
                }


                //Modifiche per PECConsumer e PECPartner per fare in modo che nel nuovo flusso proveniente da Change contact (in cui l'utente può modificare anche solo uno tra telefono, email o OTP).
                else if ((requestDetail.RequestType == RequestChangeDataNoAuthType.PECConsumer ||
                    requestDetail.RequestType == RequestChangeDataNoAuthType.PECPartner ||
                     requestDetail.RequestType == RequestChangeDataNoAuthType.PecActalis) && 
                          !(
                            (Parameter.InsOTPSMSValidDate.HasValue && !String.IsNullOrWhiteSpace(Parameter.InsOTPSMSValidIP)) || 
                            (Parameter.InsOTPEmailValidDate.HasValue && !String.IsNullOrWhiteSpace(Parameter.InsOTPEmailValidIP)) ||
                            (Parameter.InsOTPDisplayValidDate.HasValue && !String.IsNullOrWhiteSpace(Parameter.InsOTPDisplayValidIP))
                           )
                        )
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.SUBMIT_REQUEST_VALIDATION.AddPar("OTP data required for Email or MobilePhoneNumber or OTPDisplaySerialNumber."));
                }
                else if (requestDetail.RequestType != RequestChangeDataNoAuthType.ArubaLogin &&
                    requestDetail.RequestType != RequestChangeDataNoAuthType.PECConsumer &&
                    requestDetail.RequestType != RequestChangeDataNoAuthType.PECPartner &&
                    requestDetail.RequestType != RequestChangeDataNoAuthType.PecActalis &&
                        (!Parameter.InsOTPSMSValidDate.HasValue || 
                        String.IsNullOrWhiteSpace(Parameter.InsOTPSMSValidIP) ||
                        !Parameter.InsOTPEmailValidDate.HasValue ||
                        String.IsNullOrWhiteSpace(Parameter.InsOTPEmailValidIP)))
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.SUBMIT_REQUEST_VALIDATION.AddPar("OTP data required"));
                }


                else if (string.IsNullOrWhiteSpace(requestDetail.FirstName))
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.SUBMIT_REQUEST_VALIDATION.AddPar("FirstName required"));
                }
                else if (string.IsNullOrWhiteSpace(requestDetail.LastName))
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.SUBMIT_REQUEST_VALIDATION.AddPar("LastName required"));
                }
                else if (requestDetail.UserType == ReadModel.Enums.RequestChangeDataNoAuthUserType.Private && string.IsNullOrWhiteSpace(requestDetail.FiscalCode))
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.SUBMIT_REQUEST_VALIDATION.AddPar("FiscalCode required for Phisical Person"));
                }
                else if (requestDetail.UserType != ReadModel.Enums.RequestChangeDataNoAuthUserType.Private && string.IsNullOrWhiteSpace(requestDetail.VatNumber))
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.SUBMIT_REQUEST_VALIDATION.AddPar("VatNumber required for Legal Person"));
                }
                else if (string.IsNullOrWhiteSpace(requestDetail.Country))
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.SUBMIT_REQUEST_VALIDATION.AddPar("Country required"));
                }
                else if (requestDetail.CountryCode == "IT" && string.IsNullOrWhiteSpace(requestDetail.Province))
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.SUBMIT_REQUEST_VALIDATION.AddPar("Province required for Italy country"));
                }
                else if (string.IsNullOrWhiteSpace(requestDetail.City))
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.SUBMIT_REQUEST_VALIDATION.AddPar("City required"));
                }
                else if (string.IsNullOrWhiteSpace(requestDetail.Address))
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.SUBMIT_REQUEST_VALIDATION.AddPar("Address required"));
                }
                else if (string.IsNullOrWhiteSpace(requestDetail.ZipCode))
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.SUBMIT_REQUEST_VALIDATION.AddPar("ZipCode required"));
                }
                //Esclusione per PECConsumer e PECPartner per fare in modo che nel nuovo flusso proveniente da Change contact (in cui l'utente può modificare anche solo uno tra telefono, email o OTP) venga sollevata eccezione.
                else if (requestDetail.RequestType != RequestChangeDataNoAuthType.PECConsumer && 
                         requestDetail.RequestType != RequestChangeDataNoAuthType.PECPartner &&
                         requestDetail.RequestType != RequestChangeDataNoAuthType.PecActalis &&
                         String.IsNullOrWhiteSpace(requestDetail.MobilePhoneNumber))
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.SUBMIT_REQUEST_VALIDATION.AddPar("MobilePhoneNumber required"));
                }
                //Esclusione per PECConsumer e PECPartner per fare in modo che nel nuovo flusso proveniente da Change contact (in cui l'utente può modificare anche solo uno tra telefono, email o OTP) venga sollevata eccezione.
                else if (requestDetail.RequestType != RequestChangeDataNoAuthType.PECConsumer &&
                         requestDetail.RequestType != RequestChangeDataNoAuthType.PECPartner &&
                         requestDetail.RequestType != RequestChangeDataNoAuthType.PecActalis &&
                         String.IsNullOrWhiteSpace(requestDetail.Email))
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.SUBMIT_REQUEST_VALIDATION.AddPar("Email required"));
                }
                //Aggiunta controllo per PECConsumer e PECPartner per fare in modo che nel nuovo flusso proveniente da Change contact almeno un campo tra telefono, email o OTP venga valorizzato.
                else if ((requestDetail.RequestType == RequestChangeDataNoAuthType.PECConsumer ||
                    requestDetail.RequestType != RequestChangeDataNoAuthType.PECPartner ||
                    requestDetail.RequestType != RequestChangeDataNoAuthType.PecActalis) &&
                         (String.IsNullOrWhiteSpace(requestDetail.Email) && String.IsNullOrWhiteSpace(requestDetail.MobilePhoneNumber) && String.IsNullOrWhiteSpace(requestDetail.OTPDisplaySerialNumber)))
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.SUBMIT_REQUEST_VALIDATION.AddPar("Email or MobilePhoneNumber or OTPDisplaySerialNumber required"));
                }
                else if (requestDetail.Attachments == null || !requestDetail.Attachments.Any() || requestDetail.Attachments.Count > 4)
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.SUBMIT_REQUEST_VALIDATION.AddPar("Attachments must be from 1 to 4"));
                }
                else
                {
                    if (requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.ArubaLogin)
                    {
                        //Add Ids refs
                        var fiscalCode = requestDetail.UserType == ReadModel.Enums.RequestChangeDataNoAuthUserType.Private ? requestDetail.FiscalCode : null;
                        var vatNumber = requestDetail.UserType != ReadModel.Enums.RequestChangeDataNoAuthUserType.Private ? requestDetail.VatNumber : null;

                        if (!string.IsNullOrWhiteSpace(fiscalCode) || !string.IsNullOrWhiteSpace(vatNumber))
                        {
                            var customerRefIds = technoCustReadModelInterface.GetCustomerIdsByFiscalData(fiscalCode, vatNumber);

                            if (customerRefIds != null && customerRefIds.Any())
                            {
                                if (Parameter.CustomerID.HasValue && customerRefIds.Any(c => c.CustomerId == Parameter.CustomerID))
                                {
                                    customerRefIds = customerRefIds.Where(c => c.CustomerId == Parameter.CustomerID).ToList();
                                }

                                foreach (var customerRefId in customerRefIds)
                                {
                                    procedureInterne_ModelInterface.RequestChangeDataNoAuth_AddCustomerIds(new RequestChangeDataNoAuthCustomerIds()
                                    {
                                        CustomerId = customerRefId.CustomerId,
                                        RequestId = Parameter.RequestId,
                                        Login = customerRefId.Login,
                                        LoginId = customerRefId.LoginId
                                    });
                                }
                            }
                            else
                            {
                                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.SUBMIT_REQUEST_VALIDATION.AddPar("Customers with FiscalCode or VatNumber not found"));
                            }

                        }
                        else
                        {
                            throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.SUBMIT_REQUEST_VALIDATION.AddPar("FiscalCode or VatNumber not inserted"));
                        }
                    }

                    //Submit request
                    procedureInterne_ModelInterface.RequestChangeDataNoAuth_SubmitRequest(Parameter);

                    procedureInterne_ModelInterface.CommitTransaction();

                    Task.Factory.StartNew(() =>
                    {
                        //Recupero della email attuale da utilizzare per l'invio della email di submit pratica nel caso in cui la pratica
                        //non contenga una richiesta di sostituzione email ma solo la modifica del telefono o l'associazione di un nuovo OTP.
                        string email = requestDetail.Email;

                        if (String.IsNullOrWhiteSpace(email))
                        {
                            email = GetPecActualEmailContact(requestDetail);
                        }
                        
                        var day = requestDetail.DateIns.Value.ToString("dd/MM/yyyy");
                        var hour = requestDetail.DateIns.Value.ToString("HH:mm");

                        var recipients = new List<NTF.Recipient>
                        {
                            new NTF.Recipient(email, NTF.AddressTypes.Mail)
                        };


                        var parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("IDRICHIESTA", requestDetail.PracticeId),
                            new NTF.Parameter("GIORNO", day),
                            new NTF.Parameter("ORARIO", hour)
                        };


                        var maxRetry = 3;
                        var notificationSent = false;

                        for (int k = 0; k < maxRetry; k++)
                        {
                            if (notificationSent)
                            {
                                break;
                            }

                            try
                            {
                                if (requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.Supervisore360Consumer || requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.Supervisore360Partner)
                                {
                                    parameters.Add(new NTF.Parameter("NOME", requestDetail.FirstName));
                                    parameters.Add(new NTF.Parameter("COGNOMEORRAGIONESOCIALE", requestDetail.UserType == RequestChangeDataNoAuthUserType.Company ? requestDetail.BusinessName : requestDetail.LastName));
                                    parameters.Add(new NTF.Parameter("USERNAMESUPERVISORE", requestDetail.UserName));

                                    NTF.NotificationsCaller.SendNotification(
                                        serviceType: NTF.ServiceTypes.Supervisore360,
                                        notificationType: NTF.NotificationTypes.InserimentoRichiesta,
                                        recipients: recipients,
                                        parameters: parameters,
                                        languageIsoCode: "it"
                                    );
                                }
                                else
                                {
                                    NTF.NotificationsCaller.SendNotification(
                                        serviceType: requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.ArubaLogin ? NTF.ServiceTypes.ChangeDataNoAuth : NTF.ServiceTypes.ChangeDataNoAuthPEC,
                                        notificationType: NTF.NotificationTypes.InserimentoRichiesta,
                                        recipients: recipients,
                                        parameters: parameters,
                                        languageIsoCode: "it"
                                    );
                                }
                                notificationSent = true;
                            }
                            catch { }

                        }

                    });

                    if (requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.PECConsumer ||
                        requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.PECPartner ||
                        requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.PecActalis)
                    {
                        var utils = new RequestChangeDataNoAuthUtils(procedureInterne_ModelInterface);
                        utils.InsertPECNote(requestDetail.PEC, string.Format("Nuova richiesta cambio dati contatto casella {0}.", requestDetail.PracticeId), requestDetail.OperatorMod);
                    }

                    Result = true;
                }

            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                procedureInterne_ModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_SUBMIT_REQUEST.AddPar(e.ToString()));
            }
        }

        private string GetPecActualEmailContact(RequestChangeDataNoAuthDetail detail)
        {
            string pecCoreApiUrlBase = ConfigurationManager.AppSettings["RequestDataNoAuth.PECCore.ApiBaseUrl"];
            string keyCloakApiUrlBase = ConfigurationManager.AppSettings["RequestDataNoAuth.KeyCloak.ApiBaseUrl"];
            string keyCloakClientId = ConfigurationManager.AppSettings["RequestDataNoAuth.KeyCloak.ClientId"];
            string keyCloakClientSecret = ConfigurationManager.AppSettings["RequestDataNoAuth.KeyCloak.ClientSecret"];

            var keykloakInterface = new KeyCloakInterface(keyCloakApiUrlBase, keyCloakClientId, keyCloakClientSecret);

            var pecCoreAccessToken = keykloakInterface.GetAccessToken();
            if (pecCoreAccessToken != null)
            {
                var pecCoreInterface = new PECCoreInterface(pecCoreApiUrlBase, pecCoreAccessToken);

                var contactResult = pecCoreInterface.GetContact(detail.PEC);
                if (contactResult != null && contactResult.data != null && !String.IsNullOrWhiteSpace(contactResult.data.mail))
                {
                    return contactResult.data.mail;
                }
            }

            return null;
        }

        public override void Reverse()
        {
        }
    }

}