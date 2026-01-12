using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.TECHNORAIL.OperatorServiceInfo
{
    public class DedicatedServerInfoRiavii
    {
        public int IdRiavvio { get; set; }
        public int IdTabServizio { get; set; }
        public string NomeTabServizio { get; set; }
        public int? IDArticolo { get; set; }
        public string PosizioneArmadio { get; set; }
        public int? Rack { get; set; }
        public int? PositionInRack { get; set; }
        public string Room { get; set; }
        public int? IslandID { get; set; }
        public int? IslandCode { get; set; }
        public string IslandDescription { get; set; }
        public int? ServerPositionID { get; set; }
        public string RowServePosition { get; set; }
        public int? ServerFarmID { get; set; }
        public int? ServerFarmCode { get; set; }
        public string ServerFarmName { get; set; }
    }
}