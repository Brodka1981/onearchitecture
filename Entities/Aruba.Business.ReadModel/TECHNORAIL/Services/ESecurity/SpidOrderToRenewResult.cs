using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.TECHNORAIL.Services;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class SpidOrderToRenewResult<T>
    {
        public List<SpidServiceAutoRenewItem<T>> ServiceAutoRenewItems { get; set; }

        public List<ServiceRenewItemError> RenewItemErrors { get; set; }

        public List<ServiceRenewItemMessage> RenewItemMessages { get; set; }

        public SPIDAutoRenewConfig SpidAutoRenewConfig { get; set; }

        public SpidOrderToRenewResult()
        {
            ServiceAutoRenewItems = new List<SpidServiceAutoRenewItem<T>>();
            RenewItemErrors = new List<ServiceRenewItemError>();
            RenewItemMessages = new List<ServiceRenewItemMessage>();
            SpidAutoRenewConfig = new SPIDAutoRenewConfig()
            {
                ServiziAddebitiAutomaticiConfig = ServiziAddebitiAutomaticiConfig.SPID,
                ServiceType = ServiceType.SPID,
                NomeTabCollegamento = "Arubadelivery.SPIDServices",
            };
        }

    }

}
