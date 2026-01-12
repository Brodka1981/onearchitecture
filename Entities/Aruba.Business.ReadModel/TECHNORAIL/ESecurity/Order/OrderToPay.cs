using System;

namespace Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Order
{
    public class OrderToPay
    {
        /// <summary>
        /// Può contenere o un IdOrdine o un IdMultiOrdine
        /// </summary>
        public string IdOrdine { get; set; }
        public string Convenzione { get; set; }
        public decimal Totale { get; set; }
        public bool Processed { get; set; }
        public bool Failed { get; set; }
        public bool Skipped { get; set; }
        public string MessageError { get; set; }
        public DateTime? DataOrdine { get; set; }

    }
}
