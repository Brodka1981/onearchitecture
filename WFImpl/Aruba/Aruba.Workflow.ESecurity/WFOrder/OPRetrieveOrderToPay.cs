using Aruba.Business.DTO.ESecurity;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Client.Notifications;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity
{
    public class OPRetrieveOrderToPay : OperationBase<PaymentReminderSetUp, List<ESecurityPaymentReminder>, NullWorkflowOperationValidator<PaymentReminderSetUp>>
    {
        private readonly ISpidBusinessLayer _spidBusinessLayer;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        public override void Reverse() { }

        public OPRetrieveOrderToPay(PaymentReminderSetUp parameter, ISpidBusinessLayer spidBusiness) : base(parameter)
        {
            if (spidBusiness == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(nameof(OPRetrieveOrderToPay), nameof(ISpidBusinessLayer)));

            _spidBusinessLayer = spidBusiness;
        }

        public override void Run()
        {
            //Switch based on values of table COMM_ProductCategories.
            switch (Parameter.ProductCategoryCode)
            {
                case "SUB-CONSERVATION":
                    Result = RetrieveSubConservationPaymentReminders();
                    break;
                case "SPID":
                    Result = RetrieveSpidPaymentReminders();
                    break;
                default:
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_PAYMENTREMINDER_INVALID_PRODUCTCATEGORYCODE, string.Format("PRODUCTCATEGORYCODE:{0}", Parameter.ProductCategoryCode));
            }
        }

        private List<ESecurityPaymentReminder> RetrieveSubConservationPaymentReminders()
        {
            var reminders = new List<ESecurityPaymentReminder>();
            var readModel = new TECHNO_PEC_ReadModelInterface(UserContext);

            foreach (var sendInterval in Parameter.SendIntervals)
            {
                var partialReminders = readModel.GetSubConservationPaymentReminder(sendInterval, (int)Parameter.ReminderType);

                foreach (var partialReminder in partialReminders.GroupBy(o => new { o.OrderId, o.DaysFromOrder }))
                {
                    if (!NotificationsCaller.IsNotificationSent(
                            ServiceTypes.Conservazione,
                            NotificationTypes.SollecitoPag,
                            orderId: partialReminder.Key.OrderId.ToString(),
                            uniqueContextCode: string.Format("DAYS_FROM_ORDER:{0}", partialReminder.Key.DaysFromOrder)))
                        reminders.AddRange(partialReminder.ToList());
                }
            }

            return reminders;
        }

        private List<ESecurityPaymentReminder> RetrieveSpidPaymentReminders()
        {
            var reminders = new List<ESecurityPaymentReminder>();

            var renew = !Parameter.ReminderType.Equals(OrderType.FirstOrder);

            var notificationType = renew ? NotificationTypes.SollecitoPagRinnovoUpgrade
                                         : NotificationTypes.SollecitoPag;

            foreach (var sendInterval in Parameter.SendIntervals)
            {
                var partialReminders = _spidBusinessLayer.GetSpidPaymentReminder(sendInterval, renew);

                foreach (var partialReminder in partialReminders)
                {
                    if (!NotificationsCaller.IsNotificationSent(
                        ServiceTypes.SPID,
                        notificationType,
                        uniqueContextCode: string.Format("OID:{0}_DAYS:{1}", partialReminder.OrderId, partialReminder.DaysFromOrder))
                    )
                        reminders.Add(partialReminder);
                }
            }

            return reminders;
        }
    }
}
