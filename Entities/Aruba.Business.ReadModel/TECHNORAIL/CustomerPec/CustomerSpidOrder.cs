using System;

namespace Aruba.Business.ReadModel
{
    public class CustomerSpidOrder
    {
        public int IdOrdine { get; set; }
        public string IdMultiOrdine { get; set; }
        public decimal? IdArticolo_Ordine { get; set; }
        public int? IdArticoloItems { get; set; }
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
        public DateTime? DataScadenzaServizio { get; set; }
        public int? IdStatoServizio { get; set; }
        public string DescrizioneStato { get; set; }
        public string CodiceConvenzione { get; set; }
        public int? ConventionType { get; set; }
        public int? IdItems { get; set; }
    }
}
