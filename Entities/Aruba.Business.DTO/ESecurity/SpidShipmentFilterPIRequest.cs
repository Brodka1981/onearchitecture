using System;

namespace Aruba.Business.DTO.ESecurity
{
    public class SpidShipmentFilterPIRequest
    {
        public int? IDShip { get; set; }
        public int? IDShipOrder { get; set; }
        public int? IDOrder { get; set; }
        public string IDMultiOrder { get; set; }
        public int? IDState { get; set; }
        public bool? Canceled { get; set; }
        public string Tracking { get; set; }
        public DateTime? DateInserimentoStart { get; set; }
        public DateTime? DateInserimentoFinish { get; set; }
        public DateTime? DateOrdineStart { get; set; }
        public DateTime? DateOrdineFinish { get; set; }
    }
}
