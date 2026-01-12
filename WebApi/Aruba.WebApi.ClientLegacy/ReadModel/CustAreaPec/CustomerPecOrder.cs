using System;
using System.Collections.Generic;

namespace Aruba.WebApi.ClientLegacy.ReadModel
{
    //public class CustomerPecOrder
    //{
    //    public int IdOrdine { get; set; }
    //    public decimal? IdArticolo_Ordine { get; set; }
    //    public DateTime? DataOrdine { get; set; }
    //    public DateTime? DataScadenzaOrdine { get; set; }
    //    public bool? Annullato { get; set; }
    //    public int? ServiceId { get; set; }
    //    public decimal? Costo { get; set; }
    //    public int? MaxDurata { get; set; }
    //    public bool FlagEvaso { get; set; }
    //    public DateTime? DataEvasione { get; set; }
    //    public int Rinnovo { get; set; }
    //    public int? IdPagamento { get; set; }
    //    public int? IdTipoPagamenti { get; set; }
    //    public int? IdTipoConversione { get; set; }
    //    public int? IdTipoVendita { get; set; }
    //    public int IdAnagrafica { get; set; }
    //    public int? IdStatoServizio { get; set; }
    //    public int? IdDescrizioneStatoServizio { get; set; }
    //}

    public class CustomerPecOrder
    {
        public int IdOrdine { get; set; }
        public decimal? IdArticolo_Ordine { get; set; }
        public DateTime? DataOrdine { get; set; }
        public DateTime? DataScadenzaOrdine { get; set; }
        public bool? Annullato { get; set; }
        public int? ServiceId { get; set; }
        public decimal? Costo { get; set; }
        public int? MaxDurata { get; set; }
        public bool FlagEvaso { get; set; }
        public DateTime? DataEvasione { get; set; }
        public int Rinnovo { get; set; }
        public int? IdPagamento { get; set; }
        public int? IdTipoPagamenti { get; set; }
        public int? IdTipoConversione { get; set; }
        public int? IdTipoVendita { get; set; }
        public int IdAnagrafica { get; set; }
    }

    public class SubConservationServiceData
    {
        public int ServiceID { get; set; }
        public int? IdServiceState { get; set; }
        public string ServiceStateDesc { get; set; }
        public DateTime? ExpireDate { get; set; }
        public List<CustomerPecOrder> Orders { get; set; }
        public int? LoginID { get; set; }
        public string Login { get; set; }

        public string UserName { get; set; }
    }

}
