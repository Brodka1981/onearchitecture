using System;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Workflow.Cloud
{
    public class OPAbuseSuspendCloudUser : OperationBase<DTO.SetUserSuspendedAbuseRequest, bool, NullWorkflowOperationValidator<DTO.SetUserSuspendedAbuseRequest>>
    {
        public OPAbuseSuspendCloudUser(DTO.SetUserSuspendedAbuseRequest parameter) : base(parameter) { }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override void Reverse() { /* Do Nothing */ }

        public override void Run()
        {
            try
            {
                var request = this.Parameter;

                var readModel = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
                var model = new TECHNO_CLOUD_ModelInterface(this.UserContext);
                
                var segnalazioni = readModel.GetAbuseCloud(new DTO.GetAbuseCloudRequest() { IDSegnalazione = request.IDSegnalazione });
                if (segnalazioni.TotalItems == 0)
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_SET_USER_SUSPENDED_ID_SEGNALAZIONE_NOT_VALID);

                var segnalazione = segnalazioni.Items.First();

                //Hard suspension
                if (!request.SoftSuspend)
                {
                    //Suspend user    
                    if (segnalazione.UserID.HasValue)
                    {
                        model.SuspendCloudUser(segnalazione.UserID.Value, segnalazione.Operatore, true);
                    }

                    //Update segnalazione
                    segnalazione.IDStatoSegnalazione = (int)CloudAbuseStatus.UserSuspended;
                }
                else
                {
                    segnalazione.IDStatoSegnalazione = (int)CloudAbuseStatus.SoftSuspend;
                }

                //Send notification using AskMe
                Result = !segnalazione.AskmeTicketID.HasValue;

                //Update segnalazione
                model.UpdateAbuseCloud(segnalazione);   
            }
            catch (WorkflowOperationException)
            {
                Result = false;
                throw;
            }
            catch(Exception e)
            {
                Result = false;
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_SET_USER_SUSPENDED_GENERIC, e);
            }
        }
    }
}
