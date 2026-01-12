using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class CommercialContractFromSAP_Request
    {
        public int modalita { get; set; }
        public string xCorrelationId {get; set;}
        public int? idContratto { get; set; }
        public string login { get; set; }//modificato
        public int idLogin { get; set; }//aggiunto
        public int idAnagrafica	 { get; set; }
        public string cloudUserName { get; set; }
        public string codiceContratto { get; set; }
        public string sapCode { get; set; }
        public string versioneContratto { get; set; }
        public DateTime? dataContratto { get; set; }//modificato
        public DateTime? dataInizioCompetenza { get; set; }
        public DateTime? dataScadenzaContratto { get; set; }
        public int? mesiDurataContratto { get; set; }
        public bool? rinnovoTacito { get; set; }//aggiunto
        public int? durataRinnovoTacito { get; set; }//aggiunto
        public int? migratedContractId { get; set; }//interno
        public List<ServizioContrattoDettaglio> serviziContratto { get; set; }
        public List<TestiContrattoDettaglio> testi { get; set; }
        public List<NoteContrattoDettaglio> note { get; set; }
        public List<DocumentiContrattoDettaglio> documenti { get; set; }

    }
    public class ServizioContrattoDettaglio
    {
        public string tipoAttivita { get; set; } //aggiunta
        public int idArticolo { get; set; }
        public int posizioneSAP { get; set; }
        public string descrizione { get; set; }
        public decimal? prezzoUnaTantum { get; set; }
        public decimal? prezzoMensile { get; set; }
        public int quantita { get; set; }
        public bool prezziSulDettaglioPresenti { get; set; }
        public DateTime? dataInizioValidita { get; set; }//aggiunta
        public DateTime? dataFineValidita { get; set; }//aggiunta
        public string contrattoDiRiferimento { get; set; }//aggiunta
        public int? posizioneContrattoDiRiferimento { get; set; }//aggiunta
        public int tipoServizio { get; set; }
        public int? idPacchetto { get; set; }
        public int? idArticoloOrdine { get; set; }
        public int? idArticoloItem { get; set; }
        public int? idOSA { get; set; }
        public string tipoMateriale { get; set; }
        public string codiceMaterialeSAP { get; set; }
        public List<ConfigurazioneMateriale> configurazioneMaterialeSAP { get; set; }
        
        public List<ItemDettaglio> items { get; set; }
    }
    public class ItemDettaglio
    {
        public string tipoAttivita { get; set; }
        public int idArticolo { get; set; }
        public int posizioneSAP { get; set; }
        public string descrizione { get; set; }
        public int quantita { get; set; }
        public decimal? prezzoUnaTantum { get; set; }
        public decimal? prezzoMensile { get; set; }
        public DateTime? dataInizioValidita { get; set; }//aggiunta
        public DateTime? dataFineValidita { get; set; }//aggiunta
        public string contrattoDiRiferimento { get; set; }//aggiunta
        public int? posizioneContrattoDiRiferimento { get; set; }//aggiunta
        public int? idPacchetto { get; set; }
        public int? idArticoloOrdine { get; set; }
        public int? idArticoloItem { get; set; }
        public int? idOSA { get; set; }
        public string tipoMateriale { get; set; }
        public string codiceMaterialeSAP { get; set; }
        public List<ConfigurazioneMateriale> configurazioneMaterialeSAP { get; set; }

    }
    public class TestiContrattoDettaglio
    {
        public string idTesto { get; set; }
        public string numeroPosizione { get; set; }
        public string progressivoTesto { get; set; }
        public string testo { get; set; }
    }
    public class NoteContrattoDettaglio
    {
        public string progressivoNota { get; set; }
        public string utente { get; set; }
        public string timestamp { get; set; }
        public string progressivoTesto { get; set; }
        public string testo { get; set; }
    }
    public class DocumentiContrattoDettaglio
    {
        public string id { get; set; }
        public string fileName { get; set; }
        public string internalFileName { get; set; }
        public DateTime? uploadDate { get; set; }
    }
    public class ConfigurazioneMateriale
    {
        public string caratteristica { get; set; }
        public string valore { get; set; }
    }
    public class ServicesActivity
    {
        public List<DTO.ServizioContrattoDettaglio> serviceToInsert { get; set; }
        public List<DTO.ServizioContrattoDettaglio> serviceToUpdate { get; set; }
        public List<DTO.ServizioContrattoDettaglio> serviceToDowngrade { get; set; }
        public List<DTO.ServizioContrattoDettaglio> serviceToEvade { get; set; }
        public List<DTO.ServizioContrattoDettaglio> serviceToDowngradePerService { get; set; }
        public bool isToUpdate { get; set; }
        public bool isToEvade { get; set; }
    }
    public class NotaGrouped
    {
        public string progressivoNota { get; set; }
        public string testoNota { get; set; }
        public bool isNew { get; set; }
        public string utente { get; set; }
        public DateTime timestamp { get; set; }
    }
}
