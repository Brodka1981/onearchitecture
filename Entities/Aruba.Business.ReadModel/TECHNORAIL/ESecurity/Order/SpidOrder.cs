using System;

namespace Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Order
{
    public class SpidOrder
    {
        /// <summary>
        /// Può contenere o un IdOrdine o un IdMultiOrdine
        /// </summary>
        public string IdOrdine { get; set; }
        public string Convenzione { get; set; }
        public decimal Totale { get; set; }
        public DateTime? DataOrdine { get; set; }
        public bool Rinnovo { get; set; }
        public bool Pagato { get; set; }

    }
}
