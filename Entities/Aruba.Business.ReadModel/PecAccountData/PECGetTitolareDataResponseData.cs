using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.PecAccountData
{
    public class PECTitolareData
    {
        public string CodiceFiscale { get; set; }
        public string AssignedTo { get; set; }
        public string Cognome { get; set; }
        public string Provincia { get; set; }
        public string PartitaIva { get; set; }
        public string IDRiferimentoEsterno { get; set; }
        public string Nome { get; set; }
        public string Loc { get; set; }
        public string Nazione { get; set; }
        public string Indirizzo { get; set; }
        public string Email { get; set; }
        public string RagioneSociale { get; set; }
        public string Cap { get; set; }
        public string FormaGiuridica { get; set; }
        public string Telefono { get; set; }
        public string Cellulare { get; set; }
        public string IDTitolare { get; set; }
        public string Fax { get; set; }
    }
    public class PECTitolareDataResponseCode
    {
        /// <summary>
        /// 0 for success, any for errors cases
        /// </summary>
        public string code { get; set; }
        public string message { get; set; }

        /// <summary>
        /// 0 for success or volatile errors, 1 for persistance errors (DB connection faults, etc.)
        /// </summary>
        public string errcodeblock { get; set; }
    }

    public class PECGetTitolareDataResponse
    {
        public PECTitolareData data { get; set; }
        public PECTitolareDataResponseCode error { get; set; }
    }
}
