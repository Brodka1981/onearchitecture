using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerDocumentToCancelProcess
    {
        public int CustomerDocumentId { get; set; }        
        public string PdvId { get; set; }
        public string PdaId { get; set; }
        public CustomerDocumentConservationStatus? ConservationStatus { get; set; }
        public DateTime? ConservationStatusUpdatedDateOnUtc { get; set; }
        public int ServiceId { get; set; }
        public ServiceType ServiceType { get; set; }        
    }
}
