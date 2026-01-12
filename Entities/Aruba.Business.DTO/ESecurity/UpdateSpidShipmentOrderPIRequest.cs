using System.Collections.Generic;

namespace Aruba.Business.DTO.ESecurity
{
    public class UpdateSpidShipmentOrderPIRequest
    {
        public List<UpdateSpidShipmentOrderPI> OrderToUpdate;
    }

    public class UpdateSpidShipmentOrderPI
    {
        public int IDShip { get; set; }
        public int IDShipOrder { get; set; }
        public int IDTechnorailState { get; set; }
        public int IDOrder { get; set; }
        public string IDMultiOrder { get; set; }
        public bool Canceled { get; set; }
        public string TrackingNumber { get; set; }
    }

}
