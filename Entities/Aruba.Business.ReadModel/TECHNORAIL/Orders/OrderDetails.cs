using System;

namespace Aruba.Business.ReadModel
{
    public class OrderDetails
    {
        public int IDOrdine { get; set; }
        public decimal? IDArticolo { get; set; }
        public decimal? IDAnagrafica { get; set; }
        public int? IDPagamento { get; set; }
        public string TipoPagamento { get; set; }
        public DateTime? DataOrdine { get; set; }
        public DateTime? DataAttivazione { get; set; }
        public DateTime? DataScadenza { get; set; }
        public int? IDRivAna { get; set; }
        public string IpAddress { get; set; }
        public bool? Annullato { get; set; }
        public string TipoConversione { get; set; }
        public string ServizioPrecedente { get; set; }
        public int? IDArticoloConversione { get; set; }
        public bool FlagDateOK { get; set; }
        public DateTime? LastUPDData { get; set; }
        public bool FlagFatturaChiusura { get; set; }
        public bool FlagPerditaCredito { get; set; }
        public int? IDArticoloServizioOrdine { get; set; }
        public int? IDPacchettoOrdinato { get; set; }
        public short IDAliquotaIVA { get; set; }
        public short IDValuta { get; set; }
    }
}
