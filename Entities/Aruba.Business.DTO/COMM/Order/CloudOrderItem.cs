using System;

namespace Aruba.Business.DTO
{
    public class CloudOrderItem
    {
        public int IDItems { get; set; }
        public int? IDOrdine { get; set; }
        public int? IDArticolo { get; set; }
        public int? IDAreaVendita { get; set; }
        public int? IDAnagFat { get; set; }
        public int? CodiceAnagrafico { get; set; }
        public string Descrizione { get; set; }
        public decimal? CostoUnitario { get; set; }
        public decimal? Costo { get; set; }
        public decimal? CostoFuturo { get; set; }
        public bool? FlagArticoloRinnovo { get; set; }
        public int Durata { get; set; }
        public int Quantita { get; set; }
        public bool FlagDisdetto { get; set; }
        public bool FlagEvaso { get; set; }
        public DateTime? DataEvasione { get; set; }
        public DateTime? DataInizioCompetenza { get; set; }
        public DateTime? DataFineCompetenza { get; set; }
        public int Rinnovo { get; set; }
        public int? IDStatusArticoli { get; set; }
        public int? IDCollegamento { get; set; }
        public string NomeTabCollegamento { get; set; }
        public int? IDPagamento { get; set; }
        public int? IDTipoPagamenti { get; set; }
        public bool FlagFatturaChiusura { get; set; }
        public short? TipoModifica { get; set; }
        public int? IDTipoConversione { get; set; }
        public int? IDTipoVendita { get; set; }
        public int? IDOffertaVendita { get; set; }
        public bool FlagPerditaCredito { get; set; }
        public int? IDPacchettoOrdinato { get; set; }
    }
}