using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ValidazioneFiscaleRequest
    {
        public string CodiceFiscale_Old { get; set; }
        public string PartitaIva_Old { get; set; }
        public string CodiceFiscale_New { get; set; }
        public string PartitaIva_New { get; set; }
        public System.DateTime DataValidazioneFiscale { get; set; }
        public string AppChange { get; set; }
        public string LoginChange { get; set; }
    }
}
