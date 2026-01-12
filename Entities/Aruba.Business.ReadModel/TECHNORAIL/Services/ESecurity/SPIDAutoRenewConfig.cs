using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{

    public class SPIDAutoRenewConfig
    {
        public bool NotifyUserRenewOrder { get; set; }
        public string NomeTabCollegamento { get; set; }
        public ServiceType ServiceType { get; set; }
        public ServiziAddebitiAutomaticiConfig ServiziAddebitiAutomaticiConfig { get; set; }
    }
}
