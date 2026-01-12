using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.TECHNORAIL.Services;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class GetOrdersToRenewResult
    {
        public GetOrdersToRenewResult()
        {
            ServiceAutoRenewItems = new List<ServiceAutoRenewItem>();
            RenewItemErrors = new List<ServiceRenewItemMessage>();
            RenewItemMessages = new List<ServiceRenewItemMessage>();
            ServiceAutoRenewConfig = new ServiceAutoRenewConfig();
        }

        public List<ServiceAutoRenewItem> ServiceAutoRenewItems { get; set; }
        public ServiceAutoRenewConfig ServiceAutoRenewConfig { get; set; }
        
        public List<ServiceRenewItemMessage> RenewItemErrors { get; set; }
        public List<ServiceRenewItemMessage> RenewItemMessages { get; set; }
    }

    public class ServiceAutoRenewConfig
    {
        public bool NotifyUserRenewOrder { get; set; }
        public string NomeTabCollegamento { get; set; }
        public ServiceType ServiceType { get; set; }
        public ServiziAddebitiAutomaticiConfig ServiziAddebitiAutomaticiConfig { get; set; }
    }
}
