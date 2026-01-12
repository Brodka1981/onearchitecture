using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerDocumentForConservation
    {
        public int CustomerDocumentId { get; set; }        
        public CustomerDocumentValidationStatus ValidationStatus { get; set; }
        public CustomerDocumentConservationStatus? ConservationStatus { get; set; }
        public CustomerDocumentType DocumentType { get; set; }
        public SecureString Name { get; set; }
        public SecureString Surname { get; set; }
        public SecureString Number { get; set; }
        public string Username { get; set; }
        public DateTime? ExpiringDate { get; set; }
        public string PdvId { get; set; }
        public string PdaId { get; set; }
        public int LoginId  { get; set; }       

    }


}
