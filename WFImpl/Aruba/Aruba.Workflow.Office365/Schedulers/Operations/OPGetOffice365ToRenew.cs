using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.TECHNORAIL.Services;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class OPGetOffice365ToRenew : OperationBase<OrderToRenew, GetOrdersToRenewResult, NullWorkflowOperationValidator<OrderToRenew>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private const int _serviziAddebitiAutomaticiConfigId = (int)ServiziAddebitiAutomaticiConfig.Office365;
        private Business.DTO.COMM.ServiziAddebitiAutomaticiConfig _automaticServiceConfig;
        private readonly TECHNO_SERV_ReadModelInterface _technorailReadModelInterface;
        private readonly DELIVERY_ReadModelInterface _deliveryReadModelInterface;

        public OPGetOffice365ToRenew(OrderToRenew parameter) : base(parameter)
        {
            this._technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            this._deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }
        
        public override void Run()
        {
            this.Result = new GetOrdersToRenewResult();

            var ordersToRenew = new GetOrdersToRenewResult()
            {
                RenewItemErrors = new List<ServiceRenewItemMessage>(),
                ServiceAutoRenewItems = new List<ServiceAutoRenewItem>()
            };

            var officeServices = new List<GetOffice365ServiceByServiceIDResult>();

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
                            expirationMinDate = lastDateRenewalCompleted.Value;
                            expirationMaxDate = DateTime.Now.AddDays(-1).Date;
                            
                            var innerServicesList = _deliveryReadModelInterface.GetOffice365ServiceByServiceStatusIDsByExpiresOnUtc(string.Join(",", serviceStatusIds), expirationMinDate, expirationMaxDate);
                            officeServices.AddRange(innerServicesList);
                        }
                    }

                    expirationMinDate = expirationMaxDate = DateTime.Now.AddDays(dayToExpire);
                    var outerServicesList = _deliveryReadModelInterface.GetOffice365ServiceByServiceStatusIDsByExpiresOnUtc(string.Join(",", serviceStatusIds), expirationMinDate, expirationMaxDate);
                    officeServices.AddRange(outerServicesList);
                }

                var converted = officeServices.Select(s => ConvertToOffice365ServiceRenewItem(s));
                ordersToRenew.ServiceAutoRenewItems = converted.ToList();
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_ORDER_OFFICE365_RENEW_FAILED, e);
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

            this.Result = ordersToRenew;
        }

        private ServiceAutoRenewItem ConvertToOffice365ServiceRenewItem(GetOffice365ServiceByServiceIDResult item)
        {
            var result = new ServiceAutoRenewItem()
            {
                CompanyId = item.CompanyID,
                Duration = item.Duration,
                ExpirationDate = item.ExpiresOnUtc,
                IDCollegamento = item.ServiceID,
                IDOrdine = item.OrderID.HasValue ? item.OrderID.Value : 0,
                IDService = item.ServiceID,
                UserId = item.LoginID.Value,
                Quantity = item.NumberOfSeats,
                ProductCode = item.ProductCode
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
            throw new NotImplementedException();
        }
    }
}