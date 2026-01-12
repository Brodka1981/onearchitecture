using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class AnagraficaExtendedWithServices : Anagrafica
    {
        public bool updateAnagrafica { get; set; }
        public string oldFiscalCode { get; set; }
        public string oldVATNumber { get; set; }
        public string CustomerCode { get; set; }
        public string oldCustomerType { get; set; }
        public bool updateValidazioneFiscale { get; set; }=false;
    }
}
