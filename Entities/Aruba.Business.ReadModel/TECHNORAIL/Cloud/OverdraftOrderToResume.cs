using System;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public sealed class OverdraftOrderToResume
    {
        public int IDConguagliOrdiniCommerciali { get; set; }
        public DateTime Data { get; set; }
        public int UserID { get; set; }
        public DateTime InizioPeriodo { get; set; }
        public DateTime FinePeriodo { get; set; }
        public decimal ImportoConguaglio { get; set; }
        public decimal Eccedenza { get; set; }
        public int? IDOrdineEccedenza { get; set; }
        public decimal? Discount { get; set; }
        public ConguagliOrdiniCommercialiStatuses Status { get; set; }
        public DateTime? LastUpdateOnUtc { get; set; }
        public string LastMessage { get; set; }
        public ConguagliOrdiniCommercialiSources Source { get; set; }
    }
}
