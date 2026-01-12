using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PleskTuxCareQueueToProcess
    {
        public int IdCoda { get; set; }
        public Enums.PleskTuxCareQueueOperationTypes TipoOperazione { get; set; }
        public int idLicenza { get; set; }
        public int idLicenzaMadre { get; set; }
        public int idTipoLicenza { get; set; }
        public string CodiceLicenza { get; set; }
        public Enums.PleskTuxCareQueueStatuses Stato { get; set; }
        public DateTime DataInserimento { get; set; }
        public DateTime? DataPresaInCarico { get; set; }
        public DateTime? DataFineElaborazione { get; set; }
        public int DatacenterID { get; set; }
        public int ExternalLicenseID { get; set; }
    }
}
