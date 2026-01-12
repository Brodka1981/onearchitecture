using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class StopGoItemToProcessOnRadius
    {
        public int StopGoId { get; set; }
        public int ServiceId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public StopGoRadiusOperation RadiusOperation { get; set; }
        public string OFServiceId { get; set; }
        public string RadiusProfileCode { get; set; }
        public DateTime? CancellationDate { get; set; }
    }
}
