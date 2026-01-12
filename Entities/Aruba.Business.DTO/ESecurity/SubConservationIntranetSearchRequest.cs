using System;

namespace Aruba.Business.DTO.ESecurity
{
    public class SubConservationIntranetSearchRequest
    {
        public bool? OttieniTotale { get; set; }
        public int? Pagina { get; set; }
        public int? Dimensione { get; set; }
        public bool? IsGetOrderDetails { get; set; }
        public bool? Rinnovo { get; set; }
        public int? IDTipoVendita { get; set; }
        public bool? Evaso { get; set; }
        public bool? Pagato { get; set; }
        public bool? IncludiAnnullati { get; set; }
        public int? IDStato { get; set; }
        public int? IDOrdine { get; set; }
        public string Login { get; set; }
        public string Nome { get; set; }
        public string Cognome { get; set; }
        public string CodiceFiscale { get; set; }
        public string PartitaIva { get; set; }
        public string Email { get; set; }
        public DateTime? DataOrdineInizio { get; set; }
        public DateTime? DataOrdineFine { get; set; }
        public DateTime? DataScadenzaInizio { get; set; }
        public DateTime? DataScadenzaFine { get; set; }
        public int? LimiteAnagraficaRisultati { get; set; }
    }
}
