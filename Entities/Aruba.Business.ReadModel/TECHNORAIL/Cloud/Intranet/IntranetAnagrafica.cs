using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class IntranetAnagraficaResult
    {

        /// <summary>
        /// Total number of records
        /// </summary>
        public int TotRec { get; set; }

        /// <summary>
        /// Intranet Anagrafica List
        /// </summary>
        public List<IntranetAnagrafica> IntranetAnagraficaList { get; set; }
    }

    public class IntranetAnagrafica
    {
        public IntranetAnagrafica(USP_Cloud_GetAnagraficaIntranet_Result c)
        {
            UserID = c.UserID;
            Name = c.Nome;
            Surname = c.CogomeRS;
            VatNumber = c.PartitaIva;
            TaxCode = c.CodiceFiscale;
            Email = c.Email;
            Country = c.Nazione;
            Login = c.UserName;
            BusinessName = c.RagioneSociale;
        }

        public int? UserID { get; private set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string VatNumber { get; set; }
        public string TaxCode { get; set; }
        public string Email { get; set; }
        public string Country { get; set; }
        public string Login { get; set; }
        public string BusinessName { get; set; }
    }

}