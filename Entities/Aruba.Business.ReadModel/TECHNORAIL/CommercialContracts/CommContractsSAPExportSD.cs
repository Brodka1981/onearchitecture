using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommContractsSAPExportSD 
    {
        public string SistemaIntegrato { get; set; }
        public string Attivita { get; set; }
        public string TipoDocumento { get; set; }
        public string Organizzazionecommerciale { get; set; }
        public string Canaledistributivo { get; set; }
        public string Settoremerceologico { get; set; }
        public string CodiceEsternoBP { get; set; }
        public string IDLogin { get; set; }
        public string ARU { get; set; }
        public string CodiceContratto { get; set; }
        public string idContratto { get; set; }
        public string idVersioneContratto { get; set; }
        public string DataContratto { get; set; }
        public string DataDecorrenza { get; set; }
        public string DataScadenza { get; set; }
        public string mesiDurataContratto { get; set; }//string
        public string autoRinnovabile { get; set; }
        public string mesiDurataRinnovo { get; set; }
        public string idTerminiPagamento { get; set; }
        public string idTerminiPagamentoOneTime { get; set; }
        public string idTipoFatturazione { get; set; }
        public string commitment { get; set; }// string 
        public string ValutaContratto { get; set; }
        public string emailBP { get; set; }
        public string TelefonoBP { get; set; }
        public string TimestampInvio { get; set; }
        public string TimestampModifica { get; set; }
        public string CodiceOfferta { get; set; }
        public string PurchaseOrder { get; set; }
        public string CodiceCIG { get; set; }
        public string CodiceOffertaCorrente { get; set; }

        public List<PosizioneN> Posizioni  {get; set;}
        public List<TestataTesto> Testi { get; set; }
        public List<TestataNote>Note{ get; set; }
        public List<TestataDocumenti> Documenti{ get; set; }
    }

 

    public class PosizioneN
{
        public string Tipooperazione { get; set; }
        public string Posizione { get; set; }
        public string PosizioneParent { get; set; }
        public string PosizioneRiferimento { get; set; }
        public string CodiceMateriale { get; set; }
        public string CodiceMaterialePrecedente { get; set; }
        public string IdPacchetto { get; set; }//string package_id null per sconti
        public string IdArticoloOrdine { get; set; }//string order_article_id null per sconti
        public string IdArticoloItem { get; set; }//string item_article_id null per sconti
        public string IdOSA { get; set; }//string null
        public string Descrizione { get; set; }
        public string NuovoRinnovo  {get; set;}
        public string UnaTantumRicorsivo  { get; set; }
        public string FineValidita { get; set; }
        public string Iniziovalidita { get; set; }
        public string QuantitaContratto { get; set; }
        public string Unitadimisuradiriferimento { get; set; }
        public string PrezzoNettoUnitarioUnaTantum { get; set; } //string
        public string ResiduodafatturareUnaTantum { get; set; } //string
        public string PrezzoNettoUnitarioricorsivo { get; set; }//string
        public string ResiduodafatturareRicorsivo { get; set; }//string
        public string RatedafatturareRicorsivo { get; set; }
        public string prezziSulDettaglioPresenti { get; set; }
        public string Divisore { get; set; }
        public string tipoServizio { get; set; }
        public List<PosizioneCaratteristiche> Caratteristiche{ get; set; }
    }
    public class PosizioneCaratteristiche
    {
        public string Caratteristica { get; set; }
        public string Valorecaratteristica { get; set; }
    }
    public class TestataTesto
    {
        public string IDTesto { get; set; }
        public string NumeroPosizione { get; set; }
        public string Progressivotesto { get; set; }
        public string Testo { get; set; }
    }
    public class TestataNote
    {
        public string ProgressivoNota { get; set; }
        public string Utente { get; set; }
        public string Timestamp { get; set; }
        public string Progressivotesto { get; set; }
        public string Testo { get; set; }

    }
    public  class TestataDocumenti{
    public string ID { get; set; } // string
    public string Filename { get; set; }
    public string InternalFilename { get; set; }
    public string UploadDate { get; set; }
    

    }

}
