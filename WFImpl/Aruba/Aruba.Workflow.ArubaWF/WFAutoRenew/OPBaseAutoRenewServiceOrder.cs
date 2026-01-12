using Aruba.Business.DTO.COMM;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.TECHNORAIL.Services;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using System;
using System.Globalization;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.WFAutoRenew
{
    public abstract class OPBaseAutoRenewServiceOrder<Tin, Tout, Tvalidator> : OperationBase<Tin, Tout, Tvalidator>
        where Tvalidator : WorkflowOperationValidatorBase<Tin>, new()
        where Tout : GetOrdersToRenewResult
    {        
        protected ServiziAddebitiAutomaticiConfig AutomaticServiceConfig;
        protected TECHNO_SERV_ReadModelInterface TechnorailReadModelInterface = null;
        protected TECHNO_SERV_ModelInterface TechnorailModelInterface = null;
        
        public OPBaseAutoRenewServiceOrder(Tin parameter)
            : base(parameter)
        {
        }

        protected TECHNO_SERV_ReadModelInterface Get_TECHNORAIL_ReadModelInterface()
        {
            if (TechnorailReadModelInterface == null)
                TechnorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            return TechnorailReadModelInterface;
        }

        protected TECHNO_SERV_ModelInterface Get_TECHNORAIL_ModelInterface()
        {
            if (TechnorailModelInterface == null)
                TechnorailModelInterface = new TECHNO_SERV_ModelInterface(UserContext);

            return TechnorailModelInterface;
        }

        protected ServiziAddebitiAutomaticiConfig GetServiziAddebitiAutomaticiConfig(int automaticConfigId)
        {
            if (AutomaticServiceConfig == null)
            {
                var technorailReadModel = Get_TECHNORAIL_ReadModelInterface();
                AutomaticServiceConfig = technorailReadModel.GetAutomaticConfig(automaticConfigId);
            }

            return AutomaticServiceConfig;
        }
        
        protected int[] GetDaysToExpireConfig(int automaticConfigId)
        {
            var serviziAddebitiAutomaticiConfig = GetServiziAddebitiAutomaticiConfig(automaticConfigId);
            return Array.ConvertAll(serviziAddebitiAutomaticiConfig.DaysToServiceExpiredAndMailsToSend.DaysToServiceExpiredAndMailsToSend.
                        Where(it => it.DayToServiceExpired.HasValue).
                        OrderByDescending(it => it.DayToServiceExpired.Value).ToArray(), it => it.DayToServiceExpired.Value);
        }

        protected decimal? CalculateOrderTotalPrice(int orderId)
        {
            decimal result;

            var serviceManager = new ServiceReferences.ServiceManager();
            using (var service = serviceManager.GetGestionePagamentiService())
            {
                var technorailReadModel = Get_TECHNORAIL_ReadModelInterface();
                var itemsId = technorailReadModel.GetItemsIdByOrderId(orderId);

                var serviceResult = service.CalcalaImportoServizio(orderId.ToString(NumberFormatInfo.InvariantInfo), string.Join(",", itemsId), string.Empty);
                if (!string.IsNullOrWhiteSpace(serviceResult.ErrorDescription))
                {
                    throw new ApplicationException(string.Format("Error in CalcalaImportoServizio{2}Description:{0}{2}Code{1}", serviceResult.ErrorDescription, serviceResult.ErrorNumber, Environment.NewLine));
                }
                var serviceValue = serviceResult.returnValue;

                if (!string.IsNullOrEmpty(serviceValue) && decimal.TryParse(serviceValue.Replace(',', '.'), NumberStyles.Currency, NumberFormatInfo.InvariantInfo, out result))
                {
                    return result;
                }
            }

            return null;
        }

        protected void SetItemMessage(ServiceAutoRenewItem item, string message)
        {
            item.Messages.Add(message);
        }

        protected void SaveRenewError(ServiceAutoRenewItem item, string message)
        {
            SetItemMessage(item, message);

            Result.RenewItemErrors.Add(new ServiceRenewItemError()
            {
                Message = message,
                ServiceId = item.IDCollegamento
            });
        }

        public string GetMachineIP()
        {
            var dnsHostName = System.Net.Dns.GetHostName();
            var ipList = System.Net.Dns.GetHostEntry(dnsHostName).AddressList;
            foreach (var ip in ipList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            return string.Empty;
        }

        public override void Run()
        {
            throw new NotImplementedException();
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}