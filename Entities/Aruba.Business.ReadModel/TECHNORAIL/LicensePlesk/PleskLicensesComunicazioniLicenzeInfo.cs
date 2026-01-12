using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PleskLicensesComunicazioniLicenzeInfo
    {
        public int IDComunicazione { get; set; }
        public int IDServizio { get; set; }
        public string TabServizio { get; set; }
        public int IDLicenza { get; set; }
        public int IDOrdine { get; set; }
        public string EmailCliente { get; set; }
        public string LanguageISOCode { get; set; }
        public string ServiceTypeCode { get; set; }
        public string NotificationTypeCode { get; set; }
        public string Oggetto { get; set; }
        public string Contenuto { get; set; }
        public DateTime DataInvioOnUtc { get; set; }
        public string UniqueContextCode { get; set; }
        public bool StatoInvio { get; set; }
        public string ErroreInvio { get; set; }
    }
}
