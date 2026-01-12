using System;
using System.Configuration;
using System.Linq;
using System.Collections.Generic;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Interfaces.Model;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.DTO.Enums;

using System.Threading.Tasks.Dataflow;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Threading;
using System.Collections;
using System.IO;
using NTF = Aruba.WebApi.Client.Notifications;
using Aruba.Workflow.Operator.RequestChangeDataNoAuth.Common;
using System.Net;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Workflow.Operator
{
    public class OPAcceptRequestAutoRequestChangeDataNoAuth : OperationBase<DTO.RequestChangeDataNoAuthAcceptRequestAuto, bool, NullWorkflowOperationValidator<DTO.RequestChangeDataNoAuthAcceptRequestAuto>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPAcceptRequestAutoRequestChangeDataNoAuth(DTO.RequestChangeDataNoAuthAcceptRequestAuto parameter) : base(parameter) { }

        public override void Run()
        {
            var procedureInterne_ReadModelInterface = new ProcedureInterne_ReadModelInterface(UserContext);
            var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);

            try
            {
                ServiceReferences.ServiceManager.SetApplicationTls();

                string newEmail = string.Empty;
                string oldEmail = string.Empty;
                procedureInterne_ModelInterface.BeginTransaction();

                var utils = new RequestChangeDataNoAuthUtils(procedureInterne_ModelInterface);

                var requestDetail = procedureInterne_ReadModelInterface.RequestChangeDataNoAuth_GetRequestDetail(Parameter.RequestId);

                if (requestDetail == null)
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.REQUEST_NOT_FOUND.AddPar(Parameter.RequestId.ToString()));
                }

                if (requestDetail.State != ReadModel.Enums.RequestChangeDataNoAuthState.InProgress)
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_NOT_ALLOWED_IN_STATE.AddPar((int)requestDetail.State));
                }
                else if (requestDetail.OperatorMod != Parameter.Operator || requestDetail.OperatorModCompany != Parameter.OperatorCompany)
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_NOT_ALLOWED_FOR_OPERATOR.AddPar(Parameter.OperatorCompany, Parameter.Operator));
                }

                newEmail = requestDetail.Email;

                if (requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.ArubaLogin)
                {
                    //--------------- Aruba Login -----------------------

                    if (requestDetail.Customers.Count > 1)
                    {
                        throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.CUSTOMER_NOT_UNIQUE.AddPar(requestDetail.PracticeId));
                    }

                    //Aggiorna i dati anagrafici dell'anagrafica su Technorail.
                    var customerId = requestDetail.Customers.FirstOrDefault().CustomerId;

                    //Get actual Model
                    var customerToModify = custReadModelInterface.GetCustomerToModifyModel(customerId);
                    oldEmail = customerToModify.ContactData.Email;

                    if (requestDetail.UserType == ReadModel.Enums.RequestChangeDataNoAuthUserType.Private && requestDetail.FiscalCode.ToUpperInvariant() != customerToModify.ContactData.FiscalCode.ToUpperInvariant())
                    {
                        throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.CUSTOMER_DATA_ERROR.AddPar("FiscalCode of request not equals to Anagraphic datas"));
                    }
                    else if (requestDetail.UserType != ReadModel.Enums.RequestChangeDataNoAuthUserType.Private && requestDetail.VatNumber.ToUpperInvariant() != customerToModify.ContactData.VatNumber1.ToUpperInvariant())
                    {
                        throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.CUSTOMER_DATA_ERROR.AddPar("VatNumber of request not equals to Anagraphic datas"));
                    }
                    else if (requestDetail.Customers == null || requestDetail.Customers.Count < 1)
                    {
                        throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.CUSTOMER_DATA_ERROR.AddPar("No Anagraphic datas found for this request"));
                    }
                    else if (requestDetail.Attachments == null || !requestDetail.Attachments.Any())
                    {
                        throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ATTACHMENTS_NOTFOUND);
                    }
                    else
                    {
                        //Apply mods     
                        if (requestDetail.UserType == ReadModel.Enums.RequestChangeDataNoAuthUserType.Private)
                        {
                            customerToModify.ContactData.MobilePhoneNumber = new DTO.PhoneNumber() { Number = requestDetail.MobilePhoneNumber };
                            customerToModify.ContactData.Email = requestDetail.Email;
                            customerToModify.ContactData.CountryCode = requestDetail.CountryCode;
                            customerToModify.ContactData.ProvinceCode = requestDetail.ProvinceCode;
                            customerToModify.ContactData.City = requestDetail.City;
                            customerToModify.ContactData.StreetAddress = requestDetail.Address;
                            customerToModify.ContactData.ZipCode = requestDetail.ZipCode;
                        }
                        else
                        {
                            customerToModify.ContactData.MobilePhoneNumber = new DTO.PhoneNumber() { Number = requestDetail.MobilePhoneNumber };
                            customerToModify.ContactData.Email = requestDetail.Email;
                            if (customerToModify.ContactData.SubjectLegalTypeID != (int)DTO.Enums.SubjectLegalType.Freelance && !string.IsNullOrWhiteSpace(requestDetail.BusinessName))
                            {
                                customerToModify.ContactData.BusinessName = requestDetail.BusinessName;
                            }
                        }

                        customerToModify.IsInternalProcedure = true;
                        customerToModify.UpdateNotEditableFields = true;
                        customerToModify.RequestAppName = "ContactDataChange";

                        //Salva i dati passati in input in anagrafica e nello storico anagrafiche(includendo anche i dati su operatore e ID richiesta)
                        var resultUpdate = ExecuteWorkflow<DTO.CustomerInternal>("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFCustomer.WFUpdateCustomer", customerToModify, false);
                        if (!resultUpdate.Success)
                        {
                            throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.CUSTOMER_UPDATE_ERROR.AddPar(resultUpdate.ResultMessage));
                        }

                    }
                }
                else if ((requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.Supervisore360Consumer || requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.Supervisore360Partner))
                {
                    //-------------------- Supervisore360 ---------------------------      
                    oldEmail = utils.SetSupervisore360Contacts(requestDetail.UserName, requestDetail.Email, requestDetail.MobilePhoneNumber);
                }
                else
                {
                    //-------------------- PEC ---------------------------                    
                    //Aggiorna i dati di contatto(email / cell) su DB PEC(PEC Core)

                    oldEmail = utils.GetOldMailAndSetPecCoreContacts(requestDetail.PEC, requestDetail.Email, requestDetail.MobilePhoneNumber);
                    
                    if(requestDetail.OTPDisplaySerialNumber != null)
                    {
                        procedureInterne_ModelInterface.AssocNewOtpDisplay(requestDetail.PEC, true, "DISPLAY", requestDetail.OTPDisplaySerialNumber);
                    }
                 
                }

                //Aggiorna lo stato della richiesta a "Accepted"
                procedureInterne_ModelInterface.RequestChangeDataNoAuth_SetState(new RequestChangeDataNoAuthSetState()
                {
                    RequestId = Parameter.RequestId,
                    State = DTO.Enums.RequestChangeDataNoAuthState.Accepted
                });

                //Salva i documenti in conservazione e Cancella i documenti temporanei salvati sullo storage                
                utils.UploadInDocFly(requestDetail);

                //Invia le email al nuovo indirizzo specificato in richiesta   
                var usernameList = string.Empty;
                if (requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.ArubaLogin)
                {
                    //Aruba
                    if (requestDetail.Customers != null)
                    {
                        foreach (var customer in requestDetail.Customers)
                        {
                            if (customer.Logins != null)
                            {
                                foreach (var login in customer.Logins)
                                {
                                    usernameList += login.Login + " ";
                                }
                            }
                        }
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.CUSTOMER_NOT_FOUND);
                    }
                }
                else if (requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.Supervisore360Consumer || requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.Supervisore360Partner)
                {
                    // SUPERVISORE360
                    usernameList = requestDetail.UserName;
                }
                else
                {
                    //PEC
                    usernameList = requestDetail.PEC;
                }


                // Notifications
                if (!string.IsNullOrWhiteSpace(newEmail))
                {
                    var recipients = new List<NTF.Recipient>
                    {
                        new NTF.Recipient(newEmail, NTF.AddressTypes.Mail)
                    };

                    if (requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.ArubaLogin)
                    {
                        var parameters = new List<NTF.Parameter>
                        {
                                new NTF.Parameter("IDRICHIESTA", requestDetail.PracticeId),
                                new NTF.Parameter("LISTAUSERNAME", usernameList),
                                new NTF.Parameter("OPTIONALTEXT", Parameter.OptionalTextMail)
                        };

                        NTF.NotificationsCaller.SendNotification(
                            serviceType: NTF.ServiceTypes.ChangeDataNoAuth,
                            notificationType: NTF.NotificationTypes.AccettazioneRichiestaNuovaEmail,
                            recipients: recipients,
                            parameters: parameters,
                            languageIsoCode: "it"
                        );
                    }
                    else if (requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.Supervisore360Consumer || requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.Supervisore360Partner)
                    {
                        var parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("IDRICHIESTA", requestDetail.PracticeId),
                            new NTF.Parameter("NOME", requestDetail.FirstName),
                            new NTF.Parameter("USERNAMESUPERVISORE", usernameList),
                            new NTF.Parameter("COGNOMEORRAGIONESOCIALE", requestDetail.UserType == RequestChangeDataNoAuthUserType.Company ? requestDetail.BusinessName : requestDetail.LastName)
                        };

                        NTF.NotificationsCaller.SendNotification(
                            serviceType: NTF.ServiceTypes.Supervisore360,
                            notificationType: NTF.NotificationTypes.AccettazioneRichiestaNuovaEmail,
                            recipients: recipients,
                            parameters: parameters,
                            languageIsoCode: "it"
                        );
                    }
                    else
                    {
                        var parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("IDRICHIESTA", requestDetail.PracticeId),
                            new NTF.Parameter("NOMECASELLA", requestDetail.PEC),
                            new NTF.Parameter("OPTIONALTEXT", Parameter.OptionalTextMail)

                        };

                        NTF.NotificationsCaller.SendNotification(
                            serviceType: NTF.ServiceTypes.ChangeDataNoAuthPEC,
                            notificationType: NTF.NotificationTypes.AccettazioneRichiestaNuovaEmail,
                            recipients: recipients,
                            parameters: parameters,
                            languageIsoCode: "it"
                        );
                    }

                }

                //Invia la mail al vecchio indirizzo associato all'anagrafica nel caso in cui il nuovo indirizzo mail sia diverso dal vecchio 
                if (!string.IsNullOrWhiteSpace(oldEmail) && requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.ArubaLogin)
                {
                    var recipients = new List<NTF.Recipient>
                    {
                        new NTF.Recipient(oldEmail, NTF.AddressTypes.Mail)
                    };


                    var parameters = new List<NTF.Parameter> {
                          new NTF.Parameter("IDRICHIESTA", requestDetail.PracticeId)
                    };


                    NTF.NotificationsCaller.SendNotification(
                        serviceType: NTF.ServiceTypes.ChangeDataNoAuth,
                        notificationType: NTF.NotificationTypes.AccettazioneRichiestaVecchiaEmail,
                        recipients: recipients,
                        parameters: parameters,
                        languageIsoCode: "it"
                    );

                }
                else if (!string.IsNullOrWhiteSpace(oldEmail) && (requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.Supervisore360Consumer || requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.Supervisore360Partner))
                {
                    var recipients = new List<NTF.Recipient>
                    {
                        new NTF.Recipient(oldEmail, NTF.AddressTypes.Mail)
                    };

                    var parameters = new List<NTF.Parameter> {
                        new NTF.Parameter("IDRICHIESTA", requestDetail.PracticeId),
                        new NTF.Parameter("COGNOMEORRAGIONESOCIALE", requestDetail.UserType == RequestChangeDataNoAuthUserType.Company ? requestDetail.BusinessName : requestDetail.LastName),
                        new NTF.Parameter("NOME", requestDetail.FirstName),
                        new NTF.Parameter("USERNAMESUPERVISORE", requestDetail.UserName)
                    };

                    NTF.NotificationsCaller.SendNotification(
                        serviceType: NTF.ServiceTypes.Supervisore360,
                        notificationType: NTF.NotificationTypes.AccettazioneRichiestaVecchiaEmail,
                        recipients: recipients,
                        parameters: parameters,
                        languageIsoCode: "it"
                    );
                }
                //Invia la mail al vecchio indirizzo associato all'anagrafica appena aggiornata solo per PEC.                                        
                else if (!string.IsNullOrWhiteSpace(oldEmail) &&
                    (requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.PECConsumer ||
                    requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.PECPartner || 
                    requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.PecActalis))
                {
                    var recipients = new List<NTF.Recipient>
                    {
                        new NTF.Recipient(oldEmail, NTF.AddressTypes.Mail)
                    };


                    var parameters = new List<NTF.Parameter> { };

                    NTF.NotificationsCaller.SendNotification(
                        serviceType: NTF.ServiceTypes.ChangeDataNoAuthPEC,
                        notificationType: NTF.NotificationTypes.AccettazioneRichiestaVecchiaEmail,
                        recipients: recipients,
                        parameters: parameters,
                        languageIsoCode: "it"
                    );
                }
                //Insert Note PEC
                if (requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.PECConsumer || 
                    requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.PECPartner ||
                    requestDetail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.PecActalis)
                {
                    utils.InsertPECNote(requestDetail.PEC, string.Format("Richiesta cambio dati contatto casella {0} accettata.", requestDetail.PracticeId), requestDetail.OperatorMod);
                }

                procedureInterne_ModelInterface.CommitTransaction();
                Result = true;
            }
            //catch (WorkflowOperationException)
            //{
            //    procedureInterne_ModelInterface.RollbackTransaction();
            //    throw;
            //}
            catch (Exception e)
            {
                procedureInterne_ModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_ACCEPT_REQUEST_AUTO.AddPar(e.ToString()));
            }
        }

        private byte[] GetAttachmentClearContent(ReadModel.RequestChangeDataNoAuthAttachment attachment)
        {
            var cryptedContent = File.ReadAllBytes(attachment.PathShare);
            var clearContent = new SecureBinary(cryptedContent, true);
            return clearContent.GetClearValue();
        }

        public override void Reverse()
        {
        }
    }

}