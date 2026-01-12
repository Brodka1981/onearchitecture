using System;

namespace Aruba.Business.DTO.TECHNORAIL.ESecurity.Spid
{
    public class OrdersToPayResult
    {
        public string Ordine { get; }
        public string Convenzione { get; }
        public decimal Totale { get; }
        public DateTime? DataOrdine { get; }

        public OrdersToPayResult(
            string ordine,
            string convenzione,
            decimal totale,
            DateTime? dataOrdine
            )
        {
            Ordine = ordine;
            Convenzione = convenzione;
            Totale = totale;
            DataOrdine = dataOrdine;
        }
    }
}
