using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.TECHNORAIL.Services;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity.SubConservation
{
    public class OPGetSubConservationAutoRenew : OperationBase<GetSubConservationOrdersToRenewResult<ServizioAddebitoAutomatico>, GetSubConservationOrdersToRenewResult<ServizioAddebitoAutomatico>, NullWorkflowOperationValidator<GetSubConservationOrdersToRenewResult<ServizioAddebitoAutomatico>>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private const int _serviziAddebitiAutomaticiConfigId = (int)ServiziAddebitiAutomaticiConfig.ConservazioneSostitutiva;
        private const int _serviceTypeId = (int)ServiceType.ConservazioneSostitutiva;
        private Business.DTO.COMM.ServiziAddebitiAutomaticiConfig _automaticServiceConfig;
        private readonly TECHNO_SERV_ReadModelInterface _technorailReadModelInterface;
        private readonly DELIVERY_ReadModelInterface _deliveryReadModelInterface;

        public OPGetSubConservationAutoRenew(GetSubConservationOrdersToRenewResult<ServizioAddebitoAutomatico> parameter) : base(parameter)
        {
            _technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            _deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            var ordersToRenew = Parameter;
            var subConsServices = new List<GetSubConservationServiceByServiceIDResult>();

            try
            {
                var daysToExpire = GetDaysToExpireConfig();
                DateTime expirationMinDate = default(DateTime);
                DateTime expirationMaxDate = default(DateTime);

                var serviceStatusIds = new int[] { (int)ServiceStatuses.Active };

                foreach (var dayToExpire in daysToExpire)
                {
                    if (dayToExpire == daysToExpire[0])
                    {
                        var lastDateRenewalCompleted = GetLastDateAllCompleteExecution();
                        if (lastDateRenewalCompleted != null)
                        {
                            int yesterDay = -1;
                            expirationMinDate = lastDateRenewalCompleted.Value;
                            expirationMaxDate = DateTime.Now.AddDays(yesterDay).Date;

                            var innerServicesList = _deliveryReadModelInterface.GetSubConservationServiceByServiceStatusIDsByExpiresOnUtc(string.Join(",", serviceStatusIds), expirationMinDate, expirationMaxDate, yesterDay);
                            subConsServices.AddRange(innerServicesList);
                        }
                    }

                    expirationMinDate = expirationMaxDate = DateTime.Now.AddDays(dayToExpire).Date;
                    var outerServicesList = _deliveryReadModelInterface.GetSubConservationServiceByServiceStatusIDsByExpiresOnUtc(string.Join(",", serviceStatusIds), expirationMinDate, expirationMaxDate, dayToExpire);
                    subConsServices.AddRange(outerServicesList);
                }

                int dayToExpire4Reminder = OPRenewSubConservationOrder.GetReminderDays();
                expirationMinDate = expirationMaxDate = DateTime.Now.AddDays(dayToExpire4Reminder).Date;
                var reminderServicesList = _deliveryReadModelInterface.GetSubConservationServiceByServiceStatusIDsByExpiresOnUtc(string.Join(",", serviceStatusIds), expirationMinDate, expirationMaxDate, dayToExpire4Reminder);
                subConsServices.AddRange(reminderServicesList);

                var converted = subConsServices.Select(s => ConvertToSubConservationServiceRenewItem(s)).ToList();
                ordersToRenew.ServiceAutoRenewItems = converted;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_ORDER_RENEW_FAILED, e);
            }

            var logins = _technorailReadModelInterface.GetLoginNameByLoginIds(ordersToRenew.ServiceAutoRenewItems.Select(x => x.UserId).ToList());

            //assing results
            ordersToRenew.ServiceAutoRenewItems.ForEach(x =>
            {
                var getLoginNameByLoginIdsResult = logins.FirstOrDefault(y => y.LoginId == x.UserId);
                if (getLoginNameByLoginIdsResult != null)
                {
                    x.IDAnagrafica = getLoginNameByLoginIdsResult.IdAnagrafica;
                    x.Login = getLoginNameByLoginIdsResult.Login;
                }
            });

            var AutomaticServiceChargeList = _technorailReadModelInterface.GetServizioAddebitoAutomaticoByIDServices(_serviceTypeId, string.Join(",", ordersToRenew.ServiceAutoRenewItems.Select(x => x.IDService.ToString()).ToArray()));
            ordersToRenew.ServiceAutoRenewItems.ForEach(item =>
            {
                var AutomaticServiceCharge = AutomaticServiceChargeList.FirstOrDefault(y => y.ServiceID == item.IDService);
                item.AutomaticServiceCharge = AutomaticServiceCharge;
            });

            var UnprovisionedOrderList = _technorailReadModelInterface.GetUnprovisionedOrdersByIDServices(ordersToRenew.ServiceAutoRenewConfig.NomeTabCollegamento, string.Join(",", ordersToRenew.ServiceAutoRenewItems.Select(x => x.IDService.ToString()).ToArray()));
            ordersToRenew.ServiceAutoRenewItems.ForEach(item =>
            {
                var UnprovisionedOrder = UnprovisionedOrderList.FirstOrDefault(y => y.ServiceID == item.IDService);
                if (UnprovisionedOrder != null)
                    item.ExistsUnprovisionedRenewOrder = true;
            });

            var NotPayedServiceRenewOrderList = _technorailReadModelInterface.GetNotPayedServiceRenewOrdersByIDServices(ordersToRenew.ServiceAutoRenewConfig.NomeTabCollegamento, _serviceTypeId, string.Join(",", ordersToRenew.ServiceAutoRenewItems.Select(x => x.IDService.ToString()).ToArray()));
            ordersToRenew.ServiceAutoRenewItems.ForEach(item =>
            {
                var NotPayedServiceRenewOrder = NotPayedServiceRenewOrderList.FirstOrDefault(y => y.ServiceID == item.IDService);
                if (NotPayedServiceRenewOrder != null)
                {
                    item.HasOrderRenew = NotPayedServiceRenewOrder.HasOrderRenew > 0;
                    item.ExistingRenewalOrderId = NotPayedServiceRenewOrder.IdOrdine;
                }
            });
            // Remove all Orders from list that doesn't have a duration because annullato are deleted
            List<SubConservationServiceAutoRenewItem<ServizioAddebitoAutomatico>> orderToRemove = new List<SubConservationServiceAutoRenewItem<ServizioAddebitoAutomatico>>();
            var OrderList = _technorailReadModelInterface.GetOrdersByIDServices(string.Join(",", ordersToRenew.ServiceAutoRenewItems.Select(x => x.IDService.ToString()).ToArray()));
            ordersToRenew.ServiceAutoRenewItems.ForEach(item =>
            {
                var Order = OrderList.FirstOrDefault(y => y.ServiceID == item.IDService);
                if (Order != null)
                    item.Duration = Order.Durata / 12;
                else
                    orderToRemove.Add(item);
            });
            ordersToRenew.ServiceAutoRenewItems = ordersToRenew.ServiceAutoRenewItems.FindAll(g => !orderToRemove.Contains(g));
            this.Result = ordersToRenew;
        }

        private SubConservationServiceAutoRenewItem<ServizioAddebitoAutomatico> ConvertToSubConservationServiceRenewItem(GetSubConservationServiceByServiceIDResult item)
        {
            var result = new SubConservationServiceAutoRenewItem<ServizioAddebitoAutomatico>()
            {
                CompanyId = item.CompanyID,
                Duration = item.Duration,
                ExpirationDate = item.ExpiresOnUtc,
                IDCollegamento = item.ServiceID,
                IDOrdine = item.OrderID ?? 0,
                IDService = item.ServiceID,
                UserId = item.LoginID.Value,
                Quantity = item.NumberOfSeats,
                ProductCode = item.ProductCode,
                AutomaticServiceCharge = null,
                DaysToServiceExpiration = item.DaysToExpire
            };

            return result;
        }

        private int[] GetDaysToExpireConfig()
        {
            var serviziAddebitiAutomaticiConfig = GetServiziAddebitiAutomaticiConfig();
            return Array.ConvertAll(serviziAddebitiAutomaticiConfig.DaysToServiceExpiredAndMailsToSend.DaysToServiceExpiredAndMailsToSend.
                        Where(it => it.DayToServiceExpired.HasValue).
                        OrderByDescending(it => it.DayToServiceExpired.Value).ToArray(), it => it.DayToServiceExpired.Value);
        }

        private DateTime? GetLastDateAllCompleteExecution()
        {
            var serviziAddebitiAutomaticiConfig = GetServiziAddebitiAutomaticiConfig();
            return serviziAddebitiAutomaticiConfig.LastDateAllCompleteExecution;
        }

        private Business.DTO.COMM.ServiziAddebitiAutomaticiConfig GetServiziAddebitiAutomaticiConfig()
        {
            if (_automaticServiceConfig == null)
            {
                _automaticServiceConfig = _technorailReadModelInterface.GetAutomaticConfig(_serviziAddebitiAutomaticiConfigId);
            }

            return _automaticServiceConfig;
        }

        public override void Reverse()
        {
            throw new System.NotImplementedException();
        }
    }
}