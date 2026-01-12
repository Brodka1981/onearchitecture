using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractSAPRequestInfo
    {
        public int IDRichiesta { get; set; }
        public string xCorrelationId { get; set; }
        public int IDOperazione { get; set; }
        public int IDContratto { get; set; }
        public int IDVersione { get; set; }
        public string CodiceContratto { get; set; }
        public string SAPCode { get; set; }
        public int IDLogin { get; set; }
        public int IDAnagrafica { get; set; }
        public string RagioneSociale { get; set; }
        public int IDStatoRichiesta { get; set; }
        public string ErroreRichiesta { get; set; }
        public DateTime DataRichiesta { get; set; }
        public DateTime? DataInizioElaborazione { get; set; }
        public DateTime? DataAggiornamentoElaborazione { get; set; }
        public int CodiceOperazione { get; set; }
        public string Operazione { get; set; }
        public int? MaxTentativi { get; set; }
        public string StatoRichiesta { get; set; }
        public int? IDSequenza { get; set; }
        public string NomeSequenza { get; set; }
        public DateTime? DataInizio { get; set; }
        public DateTime? DataAggiornamento { get; set; }
        public bool Eseguita { get; set; }
        public string MessaggioElaborazione { get; set; }
        public int NumeroTentativiEseguiti { get; set; }
        public int? NumeroTentativiRestanti { get; set; }        
        public bool EsitoInviato { get; set; }
        public string ErroreInvioEsito { get; set; }
        public DateTime? DataInvioEsito { get; set; }
        public int NumeroTentativiInvioEsito { get; set; }
        public string Login { get; set; }

    }
}
