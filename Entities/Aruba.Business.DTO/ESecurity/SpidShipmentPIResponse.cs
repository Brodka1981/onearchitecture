using System;

namespace Aruba.Business.DTO.ESecurity
{
    public class SpidShipmentPIResponse
    {
        public int IDShipmentElaboration { get; set; }
        public int NumberOfInserted { get; set; }
        public string OperatoreName { get; set; }
        public DateTime DateShipmentWorked { get; set; }

    }
}
