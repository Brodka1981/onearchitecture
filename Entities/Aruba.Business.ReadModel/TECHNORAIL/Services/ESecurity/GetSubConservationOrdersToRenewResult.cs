using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.TECHNORAIL.Services;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class GetSubConservationOrdersToRenewResult<T>
    {
        public GetSubConservationOrdersToRenewResult()
        {
            ServiceAutoRenewItems = new List<SubConservationServiceAutoRenewItem<T>>();
            RenewItemErrors = new List<ServiceRenewItemMessage>();
            RenewItemMessages = new List<ServiceRenewItemMessage>();
            ServiceAutoRenewConfig = new SubConservationServiceAutoRenewConfig();
        }

        public List<SubConservationServiceAutoRenewItem<T>> ServiceAutoRenewItems { get; set; }
        public SubConservationServiceAutoRenewConfig ServiceAutoRenewConfig { get; set; }
        public List<ServiceRenewItemMessage> RenewItemErrors { get; set; }
        public List<ServiceRenewItemMessage> RenewItemMessages { get; set; }
    }

    public class SubConservationServiceAutoRenewConfig
    {
        public bool NotifyUserRenewOrder { get; set; }
        public string NomeTabCollegamento { get; set; }
        public ServiceType ServiceType { get; set; }
        public ServiziAddebitiAutomaticiConfig ServiziAddebitiAutomaticiConfig { get; set; }
    }
}
