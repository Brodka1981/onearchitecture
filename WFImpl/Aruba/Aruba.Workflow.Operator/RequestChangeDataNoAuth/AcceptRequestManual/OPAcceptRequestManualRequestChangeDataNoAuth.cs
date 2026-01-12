using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Workflow.Operator.RequestChangeDataNoAuth.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPAcceptRequestManualRequestChangeDataNoAuth : OperationBase<DTO.RequestChangeDataNoAuthAcceptRequestManual, bool, NullWorkflowOperationValidator<DTO.RequestChangeDataNoAuthAcceptRequestManual>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPAcceptRequestManualRequestChangeDataNoAuth(DTO.RequestChangeDataNoAuthAcceptRequestManual parameter) : base(parameter) { }
        
        public override void Run()
        {
            var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);
            var procedureInterne_ReadModelInterface = new ProcedureInterne_ReadModelInterface(UserContext);
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);

            try
            {
                //Accetta manualmente una richiesta.                
                procedureInterne_ModelInterface.BeginTransaction();

                var detail = procedureInterne_ReadModelInterface.RequestChangeDataNoAuth_GetRequestDetail(Parameter.RequestId);

                if (detail == null)
                {                    
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.REQUEST_NOT_FOUND.AddPar(Parameter.RequestId.ToString()));
                }

                if (detail.State != ReadModel.Enums.RequestChangeDataNoAuthState.InProgress)
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_NOT_ALLOWED_IN_STATE.AddPar((int)detail.State));
                }
                else if (detail.OperatorMod != Parameter.Operator || detail.OperatorModCompany != Parameter.OperatorCompany)
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_NOT_ALLOWED_FOR_OPERATOR.AddPar(Parameter.OperatorCompany, Parameter.Operator));
                }else if(Parameter.CustomerId <= 0 || !detail.Customers.Any(c => c.CustomerId == Parameter.CustomerId))
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.CUSTOMERID_NOT_PROVIDED);                    
                }
                else if (detail.Attachments == null || !detail.Attachments.Any())
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ATTACHMENTS_NOTFOUND);
                }

                //Aggiorna lo stato della richiesta a "Accepted".
                procedureInterne_ModelInterface.RequestChangeDataNoAuth_SetState(new RequestChangeDataNoAuthSetState()
                {
                    RequestId = Parameter.RequestId,
                    State = DTO.Enums.RequestChangeDataNoAuthState.ManuallyAccepted
                });

                //Salva i documenti in conservazione e Cancella i documenti temporanei salvati sullo storage
                var docUtils = new RequestChangeDataNoAuthUtils(procedureInterne_ModelInterface);
                docUtils.UploadInDocFly(detail);

                //Invia le email al nuovo indirizzo specificato in richiesta   
                var newEmail = detail.Email;
                string oldEmail = string.Empty;

                if (!string.IsNullOrWhiteSpace(Parameter.OldEmail))
                {
                    oldEmail = Parameter.OldEmail;
                }                    

                var usernameList = string.Empty;

                if(detail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.ArubaLogin)
                {
                    if (detail.Customers != null)
                    {
                        foreach (var customer in detail.Customers.Where(c=> c.CustomerId == Parameter.CustomerId))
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
                }
                else if (detail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.Supervisore360Consumer || detail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.Supervisore360Partner)
                {
                    usernameList = detail.UserName;
                }
                else
                {
                    usernameList = detail.PEC;
                }


                //Notifications
                if (!string.IsNullOrWhiteSpace(newEmail))
                {
                    var recipients = new List<NTF.Recipient>
                    {
                        new NTF.Recipient(newEmail, NTF.AddressTypes.Mail)
                    };

                    if (detail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.ArubaLogin)
                    {
                        var parameters = new List<NTF.Parameter>
                        {
                             new NTF.Parameter("IDRICHIESTA", detail.PracticeId),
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
                    else if (detail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.Supervisore360Consumer || detail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.Supervisore360Partner)
                    {
                        var parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("IDRICHIESTA", detail.PracticeId),
                            new NTF.Parameter("NOME", detail.FirstName),
                            new NTF.Parameter("USERNAMESUPERVISORE", usernameList),
                            new NTF.Parameter("COGNOMEORRAGIONESOCIALE", detail.UserType == RequestChangeDataNoAuthUserType.Company ? detail.BusinessName : detail.LastName)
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
                                new NTF.Parameter("IDRICHIESTA", detail.PracticeId),
                                new NTF.Parameter("NOMECASELLA", detail.PEC),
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

                if (!string.IsNullOrWhiteSpace(oldEmail) && detail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.ArubaLogin)
                {
                    var recipients = new List<NTF.Recipient>
                        {
                            new NTF.Recipient(oldEmail, NTF.AddressTypes.Mail)
                        };

                    var parameters = new List<NTF.Parameter>
                        {
                               new NTF.Parameter("IDRICHIESTA", detail.PracticeId)
                        };

                    NTF.NotificationsCaller.SendNotification(
                        serviceType: NTF.ServiceTypes.ChangeDataNoAuth,
                        notificationType: NTF.NotificationTypes.AccettazioneRichiestaVecchiaEmail,
                        recipients: recipients,
                        parameters: parameters,
                        languageIsoCode: "it"
                    );


                }

                
                procedureInterne_ModelInterface.CommitTransaction();
                Result = true;                
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                procedureInterne_ModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_ACCEPT_REQUEST_MANUAL.AddPar(e.ToString()));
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