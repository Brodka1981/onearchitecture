using System;


namespace Aruba.Business.ReadModel
{
    public class InfoOfOrder
    {
        public int IDOrdine { get; set; }
        public DateTime? DataEvasione { get; set; }
        public DateTime? DataInizioCompetenza { get; set; }
        public DateTime? DataFineCompetenza { get; set; }
        public decimal? PercentualeIVA { get; set; }
    }
}
