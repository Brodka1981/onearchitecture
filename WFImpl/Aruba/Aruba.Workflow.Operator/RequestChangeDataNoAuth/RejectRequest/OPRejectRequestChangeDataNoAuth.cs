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
using NTF = Aruba.WebApi.Client.Notifications;
using Aruba.Workflow.Operator.RequestChangeDataNoAuth.Common;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Helpers;
using System.Drawing;
using Aruba.Interfaces.Helpers.KeyCloak;

namespace Aruba.Workflow.Operator
{
    public class OPRejectRequestChangeDataNoAuth : OperationBase<DTO.RequestChangeDataNoAuthRejected, bool, NullWorkflowOperationValidator<DTO.RequestChangeDataNoAuthRejected>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPRejectRequestChangeDataNoAuth(DTO.RequestChangeDataNoAuthRejected parameter) : base(parameter) { }

        public override void Run()
        {
            var procedureInterneModelInterface = new ProcedureInterne_ModelInterface(UserContext);
            var procedureInterne_ReadModelInterface = new ProcedureInterne_ReadModelInterface(UserContext);

            try
            {
                procedureInterneModelInterface.BeginTransaction();

                var utils = new RequestChangeDataNoAuthUtils(procedureInterneModelInterface);

                var detail = procedureInterne_ReadModelInterface.RequestChangeDataNoAuth_GetRequestDetail(Parameter.RequestId);

                if (detail.State != ReadModel.Enums.RequestChangeDataNoAuthState.InProgress)
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_NOT_ALLOWED_IN_STATE.AddPar((int)detail.State));
                }
                else if (detail.OperatorMod != Parameter.Operator || detail.OperatorModCompany != Parameter.OperatorCompany)
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_NOT_ALLOWED_FOR_OPERATOR.AddPar(Parameter.OperatorCompany, Parameter.Operator));
                }

                //Rifiuta una richiesta con il motivo passato in input, da salvare nella richiesta.
                //Accetta in input la ragione del rifiuto(standard o custom)
                //Aggiorna lo stato della richiesta a "Accepted", salvando la ragione
                procedureInterneModelInterface.RequestChangeDataNoAuth_SetRequestRejected(Parameter);

                //Salva i documenti in conservazione
                utils.UploadInDocFly(detail, true);

                //Recupero della email attuale da utilizzare per l'invio della email di rifiuto pratica nel caso in cui la pratica
                //non contenga una richiesta di sostituzione email ma solo la modifica del telefono o l'associazione di un nuovo OTP.
                string actualEmail = GetPecActualEmailContact(detail);

                //Invia la mail al nuovo indirizzo (se presente) e al vecchio.
                if (!String.IsNullOrWhiteSpace(detail.Email) || !String.IsNullOrWhiteSpace(actualEmail))
                {
                    var usernameList = string.Empty;
                    if (detail.Customers != null)
                    {
                        foreach (var customer in detail.Customers)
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

                    var recipients = new List<NTF.Recipient>();

                    if (!String.IsNullOrWhiteSpace(detail.Email))
                    {
                        recipients.Add(new NTF.Recipient(detail.Email, NTF.AddressTypes.Mail));
                    }

                    if (!String.IsNullOrWhiteSpace(actualEmail))
                    {
                        recipients.Add(new NTF.Recipient(actualEmail, NTF.AddressTypes.Mail));
                    }

                    if (detail.RequestType == ReadModel.Enums.RequestChangeDataNoAuthType.ArubaLogin)
                    {
                        var parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("IDRICHIESTA", detail.PracticeId),
                            new NTF.Parameter("LISTAUSERNAME", usernameList),
                            new NTF.Parameter("MOTIVORIFIUTO", Parameter.ReasonRefusal)
                        };

                        NTF.NotificationsCaller.SendNotification(
                            serviceType: NTF.ServiceTypes.ChangeDataNoAuth,
                            notificationType: NTF.NotificationTypes.RifiutoRichiesta,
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
                            new NTF.Parameter("USERNAMESUPERVISORE", detail.UserName),
                            new NTF.Parameter("MOTIVORIFIUTO", Parameter.ReasonRefusal),
                            new NTF.Parameter("COGNOMEORRAGIONESOCIALE", detail.UserType == RequestChangeDataNoAuthUserType.Company ? detail.BusinessName : detail.LastName),
                            new NTF.Parameter("NOME", detail.FirstName)
                        };

                        NTF.NotificationsCaller.SendNotification(
                            serviceType: NTF.ServiceTypes.Supervisore360,
                            notificationType: NTF.NotificationTypes.RifiutoRichiesta,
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
                            new NTF.Parameter("MOTIVORIFIUTO", Parameter.ReasonRefusal)
                        };

                        NTF.NotificationsCaller.SendNotification(
                            serviceType: NTF.ServiceTypes.ChangeDataNoAuthPEC,
                            notificationType: NTF.NotificationTypes.RifiutoRichiesta,
                            recipients: recipients,
                            parameters: parameters,
                            languageIsoCode: "it"
                        );
                    }

                }

                if (detail.RequestType != ReadModel.Enums.RequestChangeDataNoAuthType.ArubaLogin)
                {
                    utils.InsertPECNote(detail.PEC, string.Format("Richiesta cambio dati contatto casella {0} rifiutata: {1}.", detail.PracticeId, detail.ReasonRefusal), detail.OperatorMod);
                }

                Result = true;
                procedureInterneModelInterface.CommitTransaction();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                procedureInterneModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_REJECT_REQUEST.AddPar(e.Message));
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