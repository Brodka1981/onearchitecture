using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.MyDatacenter.SqlQueryResults
{
    public class GetOrdersForMyDatacenter_QueryResult
    {
        public string IdMultiOrdine { get; set; }
        public int IdOrdine { get; set; }
        public DateTime? DataOrdine { get; set; }
        public decimal? IdAnagrafica { get; set; }
        public int? IDPagamento { get; set; }
        public int ServiceType { get; set; }
        public string ArticleIDs { get; set; }
        public int? Status { get; set; }
        public decimal? TotalCosto { get; set; }
        public decimal? TotalCostWithVat { get; set; }
        public string OrderDescription { get; set; }
        public decimal? TotalDiscounts { get; set; }
        public bool? IsAutoRecharged { get; set; }

    }
}
