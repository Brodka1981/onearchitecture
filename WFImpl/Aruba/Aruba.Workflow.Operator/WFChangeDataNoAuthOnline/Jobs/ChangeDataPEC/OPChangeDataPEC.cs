using Aruba.Business.DTO.ProcedureInterne.ChangeDataNoAuthOnline.TransactionsOperation;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;


namespace Aruba.Workflow.Operator.WFChangeDataNoAuthOnline.Jobs.CambioDatiPEC
{
    public class OPChangeDataPEC : OperationBase<bool, List<ResponseChangePEC_Dossier>, NullWorkflowOperationValidator<bool>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPChangeDataPEC(bool parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);

                //  if CambiaDatiPEC 
                var listDossier_to_process = procedureInterne_ModelInterface.RequestChangeDataNoAuthOnline_ChangePEC();

                Result = listDossier_to_process;

                //  item1 mean Dossier
                foreach (var dossier in listDossier_to_process)
                {
                    if (!dossier.StatusChanged)
                    {
                        continue;
                    }

                    DossierNotifications.Send_SuccessOldContact(dossier.OldEmail, dossier.PEC);

                    if (dossier.EmailChanged)
                    {
                        string newContacts = dossier.EmailChanged ? $"Email: {dossier.NewEmail}<br/>" : string.Empty;
                        newContacts += dossier.MobileChanged ? $"Cellulare: {dossier.NewMobile}<br/>" : string.Empty;
                        newContacts += dossier.OtpChanged ? $"Numero seriale OTP: {dossier.OtpSerialNumber}" : string.Empty;

                        DossierNotifications.Send_SuccessNewContact(dossier.NewEmail, dossier.PEC, newContacts, "PEC");
                    }
                }
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_CAMBIO_DATI_PEC_DOSSIER.AddPar(e.Message, e.ToString()));
            }
        }

        public override void Reverse()
        {
        }


    }
}
