using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel.DELIVERY.Office365
{
    public class GetOffice365ForQuadratura
    {
        public int? LoginID { get; set; }
        public string UsernameAruba { get; set; }
        public string TenantId { get; set; }
        public string IdSottoscrizione { get; set; }
        public string PacchettoAcquistato { get; set; }
        public DateTime? DataAttivazione { get; set; }
        public DateTime? DataScadenza { get; set; }
        public string DominioPrimario { get; set; }
        public string IdUtenteAmministratore { get; set; }
        public int? NumeroLicenzeAcquistate { get; set; }
        public string StatoSottoscrizione { get; set; }
        public Office365Statuses? ServiceStatusID { get; set; }
        public string DominioCliente { get; set; }
        public bool? RinnovoAutomatico { get; set; }
        public int? DurataRinnovoAutomatico { get; set; }
    }
}