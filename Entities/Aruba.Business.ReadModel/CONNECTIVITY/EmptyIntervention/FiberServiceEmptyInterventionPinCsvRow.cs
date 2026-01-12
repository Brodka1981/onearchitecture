using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceEmptyInterventionPinCsvRow
    {
        public string DataIntervento { get; set; }
        public string WorkOrder { get; set; }
        public string PIN { get; set; }
        public string TipoEvento { get; set; }
        public string Causale { get; set; }
        public string Stato { get; set; }
        public string GeneratoDa { get; set; }
        public string NoteOperatore { get; set; }
        public string DataOrdineIAV { get; set; }
        public int? OrdineIAV { get; set; }
    }
}
