using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Services.AutoRenew;
using System;
using System.Linq;
using System.Configuration;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class OPSendReminderAutoRenew : OperationBase<SendReminderAutoRenewRequest, SendReminderAutoRenewResult, NullWorkflowOperationValidator<SendReminderAutoRenewRequest>>, IDisposable
    {
        private readonly DELIVERY_ReadModelInterface _deliveryReadModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface _technorailReadModelInterface;
        private readonly AutoRenewServiceHelper _autoRenewService;
        private readonly int _serviceTypeID = (int)ServiceType.Office365;
        private readonly int _threshold = 15;
        private readonly int _automaticConfigurationOffice = 4;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPSendReminderAutoRenew(SendReminderAutoRenewRequest parameter) : base(parameter)
        {
            _deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            _technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            _autoRenewService = new AutoRenewServiceHelper();
        }

        public override void Run()
        {
            this.Result = new SendReminderAutoRenewResult();

            try
            {
                var serviceStatusIds = new int[] { (int)ServiceStatuses.Active };
                var serviceStatusIdsString = string.Join(",", serviceStatusIds);
                var startDate = DateTime.UtcNow.AddDays(_threshold).Date;
                var endDate = DateTime.UtcNow.AddDays(_threshold + 1).Date.AddMilliseconds(-3);
                var templateNote = ConfigurationManager.AppSettings["RinnovoAutomatico.NotaComunicazione"];
                var expiringServices = _deliveryReadModelInterface.GetOffice365ServiceByServiceStatusIDsByExpiresOnUtc(serviceStatusIdsString, startDate, endDate);
                var automaticConfig = _technorailReadModelInterface.GetAutomaticConfig(_automaticConfigurationOffice);
                var automaticConfigArray = Array.ConvertAll(automaticConfig.DaysToServiceExpiredAndMailsToSend.DaysToServiceExpiredAndMailsToSend.
                        Where(it => it.DayToServiceExpired.HasValue).
                        OrderByDescending(it => it.DayToServiceExpired.Value).ToArray(), it => it.DayToServiceExpired.Value);
                var nextDateAttemptDay = automaticConfigArray.Max();

                foreach (var service in expiringServices)
                {
                    var saa = _technorailReadModelInterface.GetServizioAddebitoAutomatico(_serviceTypeID, service.ServiceID);
                    if (saa != null && saa.Enabled)
                    {
                        this.Result.AutorenewCount++;
                        var note = string.Format(templateNote, _threshold, saa.ServiceID, service.ExpiresOnUtc.Value.Year);
                        var communicationSent = _technorailReadModelInterface.ExistsSentCommunicationByNote(note);

                        if (!communicationSent)
                        {
                            try
                            {
                                _autoRenewService.NotifyServiceAutoRenewDate(saa.Company, saa.ServiceType, saa.ServiceID, saa.DeviceType, saa.DeviceID, service.ExpiresOnUtc.Value.AddDays(-nextDateAttemptDay), ServiceReferences.AddebitiService.EmailType.Days_15, note);
                                this.Result.Success.Add(string.Format("Service AutoRenew notified for ServiceID:{0} (notes:{1})", service.ServiceID, note));
                                this.Result.SuccessCount++;
                            }
                            catch (Exception exx)
                            {
                                this.Result.Errors.Add(exx.ToString());
                                this.Result.ErrorCount++;
                            }
                        }
                        else
                        {
                            this.Result.WarningCount++;
                            this.Result.Warning.Add(string.Format("Communication already sent for ServiceID:{0} (notes:{1})", service.ServiceID, note));
                        }
                    }
                }

                if (this.Result.Errors.Count > 0)
                {
                    throw new ApplicationException(string.Format("{0} errors occurred out of {1} total services processed.", this.Result.Errors.Count, this.Result.AutorenewCount));
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365_REMIND_AUTORENEW, e);
            }
            finally
            {
                if (_autoRenewService != null)
                {
                    try
                    {
                        _autoRenewService.Dispose();
                    }
                    catch { }
                }
            }
        }

        public override void Reverse()
        {
        }

        public void Dispose()
        {
            if (_autoRenewService != null)
            {
                try
                {
                    _autoRenewService.Dispose();
                }
                catch { }
            }
        }
    }
}
