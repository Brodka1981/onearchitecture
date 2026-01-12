using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPSpidAutoRenewRemainderSend : OperationBase<SpidOrderToRenewResult<ServizioAddebitoAutomatico>, SpidOrderToRenewResult<ServizioAddebitoAutomatico>, NullWorkflowOperationValidator<SpidOrderToRenewResult<ServizioAddebitoAutomatico>>>
    {
        const int REMANDERDAYSLIMIT = 15;
        private readonly TECHNO_SERV_ReadModelInterface _technorailReadModelInterface;
        public OPSpidAutoRenewRemainderSend(SpidOrderToRenewResult<ServizioAddebitoAutomatico> parameter) : base(parameter)
        {
            _technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
        }

        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public override void Run()
        {
            var result = Parameter;

            foreach (var item in Parameter.ServiceAutoRenewItems.Where(x => x.AutomaticServiceCharge != null).OrderBy(y => y.IDService).ToList())
            {
                try
                {
                    //Checking condition that prevent auto-renew
                    if ((item.AutomaticServiceCharge.Blocked)
                        || (!item.ExpirationDate.HasValue)
                        || (item.ExistsUnprovisionedRenewOrder)
                        || (!item.CanRenew))
                    {
                        result.RenewItemMessages.Add(new Business.ReadModel.TECHNORAIL.Services.ServiceRenewItemMessage()
                        {
                            Message = String.Format("Remainder cold not be send for ServiceID: {0}. Blocking error:{1}", item.IDService, item.CanRenewLockingMessage),
                            ServiceID = item.IDService
                        });
                        continue;
                    }

                    if (SendRemainderMail(item, (int)Parameter.SpidAutoRenewConfig.ServiceType))
                    {
                        result.RenewItemMessages.Add(new Business.ReadModel.TECHNORAIL.Services.ServiceRenewItemMessage()
                        {
                             Message= String.Format("Send remainder for ServiceID: {0}", item.IDService),
                             ServiceID = item.IDService
                        });
                    }
                }
                catch (Exception ex)
                {
                    var message = String.Format("Errore durante l'invio della mail di avviso rinnovo automatico del servizio [IdServizio:{1}, Errore:{2}]", item.IDCollegamento, ex);
                    result.RenewItemMessages.Add(new Business.ReadModel.TECHNORAIL.Services.ServiceRenewItemMessage()
                    {
                        Message = message,
                        ServiceID = item.IDCollegamento
                    });
                }
            }

            Result = result;

            //Check if errors occurs
            if (Result.RenewItemErrors.Any())
            {
                var error = string.Join(Environment.NewLine, Result.RenewItemErrors.Select(i => string.Format("ServiceID:{0}, Message:{1}", i.ServiceId, i.Message)));
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_AUTORENEW_FAILED, error);
            }            
        }

        private bool SendRemainderMail(SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> autoRenew, int serviceTypeId)
        {
            bool mailOk = false;
            var templateNote = System.Configuration.ConfigurationManager.AppSettings["RinnovoAutomatico.NotaComunicazione"];

            using (var addebitiService = new Services.AutoRenew.AutoRenewServiceHelper())
            {
                var saa = _technorailReadModelInterface.GetServizioAddebitoAutomatico(serviceTypeId, autoRenew.IDService);
                var note = string.Format(templateNote, REMANDERDAYSLIMIT, saa.ServiceID, autoRenew.ExpirationDate.Value.Year);
                var comunicationSent = _technorailReadModelInterface.ExistsSentCommunicationByNote(note);
                // la data deve essere quella del rinnovo e non della scadenza, il rinnovo viene fatto 7 giorni prima
                if (!comunicationSent)
                {
                    addebitiService.NotifyServiceAutoRenewDate(saa.Company, saa.ServiceType, saa.ServiceID, saa.DeviceType, saa.DeviceID, autoRenew.ExpirationDate.Value.AddDays(-7), ServiceReferences.AddebitiService.EmailType.Days_15, note);
                    mailOk = true;
                }
            }

            return mailOk;
        }
    }
}
