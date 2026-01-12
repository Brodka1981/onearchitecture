using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class LicensePhase
    {
        public int IdPleskLicense { get; set; }
        public int PhaseNumber { get; set; }
        public string ModelBrokerRequest { get; set; }
        public DateTime DateInsert { get; set; }
        public bool Done { get; set; }
        public DateTime? ProcessingDate { get; set; }
        public string ProcessingMessage { get; set; } = string.Empty;
        public int NumberAttempts { get; set; }

    }
}
