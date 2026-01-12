using System.Collections.Generic;

namespace Aruba.Business.DTO.ESecurity
{
    public class SpidShipmentPIRequest
    {
        public int IDTechnorailState { get; set; }
        public string OperatoreName { get; set; }
        public string Note { get; set; }
        public List<ShipmentOrderPI> OrderToWork { get; set; }
    }

    public class ShipmentOrderPI
    {
        public int IDOrdine { get; set; }
        public string IDMultiOrdine { get; set; }
        public bool Canceled { get; set; }
        public string TrackingNumber { get; set; }
    }
}