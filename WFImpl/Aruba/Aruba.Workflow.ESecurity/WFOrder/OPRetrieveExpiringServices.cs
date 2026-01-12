using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.WebApi.Client.Notifications;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class OPRetrieveExpiringServices : OperationBase<RenewRemainderSetup,
                                                            List<RenewRemainderResult>,
                                                            NullWorkflowOperationValidator<RenewRemainderSetup>>
    {
        private readonly ISubConservationBL _bl;

        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return false; } }

        public OPRetrieveExpiringServices(ISubConservationBL bl, RenewRemainderSetup parameter) : base(parameter)
        {
            if (bl == null)
                throw new System.ArgumentNullException("ISubConservationBL");

            _bl = bl;
        }

        public override void Reverse() { }

        public override void Run()
        {
            if (Parameter == null
             || Parameter.Intervals == null
             || !Parameter.Intervals.Any()
             )
                return;

            int leftSide, rightSide;
            string overrideStatuses;
            AdditionalInfo addInfo;
            RenewRemainderInterval interval;
            RenewRemainderResult res;
            ISendRemainder remainder;
            IEnumerable<ServiceResult> rem;
            var r = new List<RenewRemainderResult>();

            var list = Parameter.Intervals.OrderBy(d => (d.IsExpired ? 1 : -1) * d.Days).Distinct().ToList();

            for (int i = 0; i < list.Count; i++)
            {

                interval = list[i];

                leftSide = interval.IsExpired ? interval.Days : interval.Days * -1;

                // Get index of right Side of interval
                rightSide = (i + 1) < list.Count ? i + 1 : i;

                // now get number of days based on target "isexpired"
                rightSide = list[rightSide].IsExpired ? list[rightSide].Days : list[rightSide].Days * -1;

                // if is last, then take a next day of end range 
                rightSide = (i == list.Count - 1) ? rightSide + 1 : rightSide;

                if (leftSide < 0 && rightSide > 0)
                    rightSide = 0;

                overrideStatuses = null;

                if (interval.OverrideStatuses != null && interval.OverrideStatuses.Any())
                    overrideStatuses = string.Join(",", interval.OverrideStatuses);

                rem = _bl.GetServicesExpiringInDate(leftSide, rightSide, overrideStatuses);

                if (rem == null || !rem.Any())
                    continue;

                foreach (var s in rem)
                {
                    res = new RenewRemainderResult()
                    {
                        Success = false,
                        ErrorMessage = null,
                        ServiceId = s.ServiceID,
                        AnagraficId = s.CustomerID,
                        OrderId = s.OrderID,
                        Interval = interval.Days,
                        IsExpired = interval.IsExpired,
                    };

                    // check if customer choose stop receiver reminder
                    var listSuspendeReminder = _bl.SuspendedReminderGet(s.ServiceID, 1); // TipiSospensioneComunicazioni - InScadenza (1)

                    if (listSuspendeReminder != null
                      && (
                           (Parameter.PerformPec && listSuspendeReminder.Any(a => a.IDComunicationType.Equals(1) && a.Pec))
                            || listSuspendeReminder.Any(a => a.IDComunicationType.Equals(1) && a.Login)
                         )
                    )
                        res.ErrorMessage = "Has Suspended Reminder";
                    else
                    {
                        remainder = new SubConservationRenewRemainder(res, _bl, Parameter.PerformPec);

                        if (HasRenew(res.ServiceId, res.OrderId))
                            res.ErrorMessage = "exists renew order or has automatic payment active";
                        else
                        {
                            addInfo = remainder.GetAdditionalInfo();

                            if (!NotificationsCaller.IsNotificationSent(ServiceTypes.Conservazione,
                                                                       remainder.GetNotificationType(),
                                                                       addInfo.OrderID,
                                                                       addInfo.ServiceID,
                                                                       addInfo.ContractCode,
                                                                       addInfo.UniqueContextCode
                                                                      )
                            )
                                res.Success = true;
                            else
                                res.ErrorMessage = "notify was sent it";
                        }
                    }

                    r.Add(res);
                }
            }
            Result = new List<RenewRemainderResult>(r);
        }

        private bool HasRenew(int serviceID, int? orderID)
        {
            //Check if there's a renew order.
            //Get all order for sub conservations services.
            //Filter by service id and not the same order.
            var ordersForServiceId = _bl.GetSubConservationOrders(serviceID)
                                        .Where(x => !x.FlagEvaso
                                                 && (!orderID.HasValue || !x.IdOrdine.Equals(orderID.Value))
                                               );

            var autoRenNew = _bl.GetServizioAddebitoAutomatico(serviceID);

            if (autoRenNew != null || ordersForServiceId.Any())
                return true;

            return false;
        }
    }
}
