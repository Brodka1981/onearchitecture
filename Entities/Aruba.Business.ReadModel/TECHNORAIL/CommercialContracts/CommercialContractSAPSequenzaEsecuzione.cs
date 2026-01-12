using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractSAPSequenzaEsecuzione
    {
        public int IDEsecuzione { get; set; }
        public int IDRichiesta { get; set; }
        public int IDSequenza { get; set; }
        public string NomeSequenza { get; set; }
        public string ParametriRisposta { get; set; }
        public DateTime DataInizio { get; set; }
        public DateTime? DataAggiornamento { get; set; }
        public bool Eseguita { get; set; }
        public string MessaggioElaborazione { get; set; }
        public int NumeroTentativi { get; set; }
    }
}
