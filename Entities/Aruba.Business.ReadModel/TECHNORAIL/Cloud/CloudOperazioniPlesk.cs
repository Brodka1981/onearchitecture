using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public sealed class CloudOperazioniPlesk
    {
        public int IDCloudOperazioniPlesk { get; set; }
        public int IDTipoLicenza { get; set; }
        public CloudTipoOperazioniPlesk CloudTipoOperazioniPlesk { get; set; }
        public string CodiceLicenza { get; set; }
        public IEnumerable<int> IDTipoLicenzaAddOn { get; set; }
    }
}
