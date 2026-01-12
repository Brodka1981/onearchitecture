using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerDocumentStatus
    {
        public int CustomerDocumentId { get; set; }        
        public CustomerDocumentValidationStatus ValidationStatus { get; set; }
        public DateTime? ExpiringDate { get; set; }
        public DateTime UploadDateOnUtc { get; set; }
        public DateTime? ValidationDateOnUtc { get; set; }
        public bool IsValid { get; set; }
        public CustomerDocumentConservationStatus? ConservationStatus { get; set; }
        public DateTime? ConservationStatusUpdatedDateOnUtc { get; set; }
    }
}
