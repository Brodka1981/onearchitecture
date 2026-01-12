using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ConservationDocumentStateInfo
    {
        public string Status { get; set; }
        public DateTime PaymentDate { get; set; }
        public DateTime ConservationDate { get; set; }
        public string PdaNoderef { get; set; }
        public string PdaName { get; set; }
        public string ErrorLog { get; set; } = string.Empty;
        
    }
}
