using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.WFChangeDataNoAuthOnline.Jobs.CambioDatiPEC;
using System;
using System.Collections.Generic;
using System.Configuration;


namespace Aruba.Workflow.Operator.WFChangeDataNoAuthOnline.Jobs.Communications
{
    public class OPDossierCommunications : OperationBase<bool, Dictionary<Guid?, string>, NullWorkflowOperationValidator<bool>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPDossierCommunications(bool parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);
                int hoursElapsedLastIDSStatusChange;
                if (!int.TryParse(ConfigurationManager.AppSettings["ChangeDataNoAuthOnline.HoursElapsedLastIDSStatusChange"], out hoursElapsedLastIDSStatusChange)){
                    throw new ConfigurationErrorsException($"The required configuration setting 'ChangeDataNoAuthOnline.HoursElapsedLastIDSStatusChange' is missing or invalid.");
                }

                int daysElapsedLastSendingSameComunication;
                if (!int.TryParse(ConfigurationManager.AppSettings["ChangeDataNoAuthOnline.DaysElapsedLastSendingSameComunication"], out daysElapsedLastSendingSameComunication))
                {
                    throw new ConfigurationErrorsException($"The required configuration setting 'ChangeDataNoAuthOnline.DaysElapsedLastSendingSameComunication' is missing or invalid.");
                }

                var listDossier_CommunicationsJOB = procedureInterne_ModelInterface.GetDossiersList_Communications(ChangeDataNoAuthOnlineDossierStatus.Identification_pending, "REM", hoursElapsedLastIDSStatusChange, daysElapsedLastSendingSameComunication);

                Result = new Dictionary<Guid?, string>();

                foreach (var dossier in listDossier_CommunicationsJOB)
                {
                    //  Active 
                    bool notificationWasSent = false;
                    if (dossier.IdsStatus.CompareIdsStatus(ChangeDataNoAuthOnlineIdsStatus.Active))
                    {
                        DossierNotifications.Send_WaitingIdentification(dossier.Email, dossier.Pec,dossier.NewEmail,dossier.MobilePhone,dossier.NewMobilePhone, dossier.IdsIdentificationUrl);
                        notificationWasSent = true;
                    }
                    //  LegalPersonCheckKO OR PreflightLegalPersonCheckKO
                    if (dossier.IdsStatus.CompareIdsStatus(ChangeDataNoAuthOnlineIdsStatus.LegalPersonCheckKO) ||
                        dossier.IdsStatus.CompareIdsStatus(ChangeDataNoAuthOnlineIdsStatus.PreflightLegalPersonCheckKO))
                    {
                        DossierNotifications.Send_WaitingDocumentation(dossier.Email, dossier.Pec, dossier.NewEmail, dossier.MobilePhone, dossier.NewMobilePhone, dossier.IdsIdentificationUrl);
                        notificationWasSent = true;
                    }
                    //  WaitingLegalPersonManualUpload
                    if (dossier.IdsStatus.CompareIdsStatus(ChangeDataNoAuthOnlineIdsStatus.WaitingLegalPersonManualUpload))
                    {
                        DossierNotifications.Send_ProvideNewDocumentationn(dossier.Email, dossier.Pec, dossier.IdsIdentificationUrl);
                        notificationWasSent = true;
                    }
                    //  WaitingDVO
                    if (dossier.IdsStatus.CompareIdsStatus(ChangeDataNoAuthOnlineIdsStatus.WaitingDVO))
                    {
                        DossierNotifications.Send_IdentDvoWaiting(dossier.Email, null);
                        notificationWasSent = true;
                    }

                    if (notificationWasSent)
                    {
                        Result.Add(dossier.DossierGuid, dossier.IdsStatus);
                        procedureInterne_ModelInterface.USP_ChangeDataNoAuthOnline_UpdateChangeDataNotAuthenticatedDossiers(dossier.DossierGuid.ToString(), dossier.IdsStatus);
                    }
                }
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_JOB_COMMUNICATIONS, e.ToString());
            }
        }

        public override void Reverse()
        {
        }

    }
}
