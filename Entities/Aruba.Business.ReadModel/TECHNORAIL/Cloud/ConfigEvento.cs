using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ConfigEvento
    {
        public string TipoFlusso { get; set; }
        public string TipoUtente { get; set; }
        public int GiorniScadenza { get; set; }
        public string TipoEvento { get; set; }
        public string NomeEvento { get; set; }
        public string Parametri { get; set; }
    }
}
