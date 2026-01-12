using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CustomerTitolareDataRequest
    {
        private string fiscalCode;
        private string vatNumber;
        private string idRiv;

        /// <summary>
        /// Se passato vuoto corrisponde alla richiesta di un titolare straniero e si assume FiscalCode = VatNumber
        /// </summary>
        public string FiscalCode
        {
            get { return fiscalCode.ToUpperInvariantSmart(); }
            set { fiscalCode = value; }
        }

        /// <summary>
        /// Se valorizzato a NULL corrisponde alla richiesta di un titolare senza VatNumber (VatNumber = NULL o VatNumber = '')
        /// Se passato vuoto, la ricerca viene fatta solo sulla base de Codice Fiscale
        /// </summary>
        public string VatNumber
        {
            get { return vatNumber.ToUpperInvariantSmart(); }
            set { vatNumber = value; }
        }

        public string IdRiv
        {
            get { return String.IsNullOrEmpty(idRiv) ? "Aruba" : idRiv; }
            set { idRiv = value; }
        }
    }
}
