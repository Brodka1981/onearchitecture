using System;

namespace Aruba.Business.ReadModel
{
    public class GetOffice365OrdersByServiceIDResult
    {
        public int IDOrdine { get; set; }
        public string IdMultiOrdine { get; set; }
        public Nullable<decimal> Importo { get; set; }
        public Nullable<bool> Annullato { get; set; }
        public Nullable<DateTime> DataOrdine { get; set; }
        public Nullable<DateTime> DataEvasione { get; set; }
        public Nullable<DateTime> DataInizioCompetenza { get; set; }
        public Nullable<DateTime> DataFineCompetenza { get; set; }
        public Nullable<DateTime> DataAttivazione { get; set; }
        public Nullable<DateTime> DataScadenza { get; set; }
        public Nullable<int> IDPagamento { get; set; }
        public Nullable<DateTime> DataPagamento { get; set; }
        public Nullable<bool> PagamentoFatturato { get; set; }
        public Nullable<decimal> ImportoPagato { get; set; }
        public Nullable<int> IDTipoPagamenti { get; set; }
        public string TipoPagamento { get; set; }
    }
}
