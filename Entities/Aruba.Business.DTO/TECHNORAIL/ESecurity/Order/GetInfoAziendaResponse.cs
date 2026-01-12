namespace Aruba.Business.DTO
{
    public class GetInfoAziendaResponse
    {
        public GetInfoAziendaResponseDetail data { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public int? ErrorCode { get; set; }


    }

    public class GetInfoAziendaResponseDetail
    {
        public string username { get; set; }
        public string otp { get; set; }
        public string resellerCode { get; set; }
        public string riferimentoEsterno { get; set; }
        public string ragioneSociale { get; set; }
        public string codiceFiscale { get; set; }
        public string partitaiva { get; set; }
        public string pec { get; set; }
        public string email { get; set; }
        public string respConsNome { get; set; }
        public string respConsCognome { get; set; }
        public string respConsCodiceFiscale { get; set; }
        public string respConsTelefono { get; set; }
        public string respProdNome { get; set; }
        public string respProdCognome { get; set; }
        public string respProdCodiceFiscale { get; set; }
        public string respProdTelefono { get; set; }
        public string respProdPec { get; set; }
        public string respProdEmail { get; set; }
        public int numUtenti { get; set; }
        public int numArchivi { get; set; }
        public int numClassi { get; set; }
        public int numGb { get; set; }
        public string dataScadenza { get; set; }
        public string indirizzo { get; set; }
        public string cap { get; set; }
        public string comune { get; set; }
        public string provincia { get; set; }
        public string stato { get; set; }
        public int numUtentiAllocati { get; set; }
        public int numArchiviAllocati { get; set; }
        public int numClassiAllocate { get; set; }
        public long numGbAllocatiInByte { get; set; }
        public int statoUtente { get; set; }

        public InfoAttivazioneArchivio infoAttivazioneArchivio { get; set; }

    }

    public class InfoAttivazioneArchivio
    {
        public string email { get; set; }
        public string phone { get; set; }
        public string ordineId { get; set; }
        public string anagraficaId { get; set; }
        public string dataWizard { get; set; }
        public string dataDocumenti { get; set; }
        public string dataMail { get; set; }
        public string dataConservazione { get; set; }
    }

}
