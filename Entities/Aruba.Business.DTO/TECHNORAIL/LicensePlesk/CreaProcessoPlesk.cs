using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CreaProcessoPlesk
    {
        public int IdMetodoPlesk { get; set; }
        public string ServizioChiamante { get; set; } = string.Empty;
        public string ProcessBrokerRequest { get; set; }
        public int? IdLicenzaPlesk { get; set; }
        
    }
}
