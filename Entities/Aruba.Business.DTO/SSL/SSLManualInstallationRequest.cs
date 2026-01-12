using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SSLManualInstallationRequest
    {
        public int Id { get; set; }
        public string Domain { get; set; }
        public string CertificateType { get; set; }
        public string TicketID { get; set; }
        public DateTime? TicketCreationDate { get; set; }
        public DateTime? TicketClosureDate { get; set; }
        public string TicketSourceCode { get; set; }
        public string TicketStatus { get; set; }
        public string Notes { get; set; }
    }
}
