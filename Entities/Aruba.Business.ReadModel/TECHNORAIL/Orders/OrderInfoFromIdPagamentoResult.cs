
namespace Aruba.Business.ReadModel
{
    public class OrderInfoFromIdPagamentoResult
    {
        public int IDOrdine { get; set; }
        public int? IDArticolo { get; set; }
        public int? IDTipoPagamenti { get; set; }
        public bool? Annullato { get; set; }
        public decimal? Costo { get; set; }
    }
}
