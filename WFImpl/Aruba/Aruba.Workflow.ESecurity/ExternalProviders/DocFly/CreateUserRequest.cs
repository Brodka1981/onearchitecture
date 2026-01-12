using System;

namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly
{
    public class CreateUserRequest
    {
        public string   token { get; set; }
        public string   resellerCode { get; set; }
        public string   riferimentoEsterno { get; set; }
        public string   ragioneSociale { get; set; }
        public string   codiceFiscale { get; set; }
        public string   partitaiva { get; set; }
        public string   pec { get; set; }
        public string   email { get; set; }
        public string   username { get; set; }

        public int      numUtenti { get; set; }
        public int      numArchivi { get; set; }
        public int      numClassi { get; set; }
        public int      numGb { get; set; }

        public DateTime? dataScadenza { get; set; }
        public string   indirizzo { get; set; }
        public string   cap { get; set; }
        public string   comune { get; set; }
        public string   provincia { get; set; }
        public string   stato { get; set; }
        public bool     inviaEmailCredenziali { get; set; }

        public string   respConsNome { get; set; }
        public string   respConsCognome { get; set; }
        public string   respConsCodiceFiscale { get; set; }
        public string   respConsTelefono { get; set; }

        public string respConsSesso { get; set; }
        public DateTime? respConsDataNascita { get; set; }
        public string respConsComuneNascita { get; set; }
        public string respConsProvinciaNascita { get; set; }
        public string respConsStatoNascita { get; set; }
        public string respConsIndirizzoResidenza { get; set; }
        public string respConsCapResidenza { get; set; }
        public string respConsComuneResidenza { get; set; }
        public string respConsProvinciaResidenza { get; set; }
        public string respConsStatoResidenza { get; set; }

        public string respProdNome { get; set; }
        public string respProdCognome { get; set; }
        public string respProdCodiceFiscale { get; set; }
        public string respProdTelefono { get; set; }
        public string respProdPec { get; set; }
        public string respProdEmail { get; set; }
        public string respProdSesso { get; set; }
        public DateTime? respProdDataNascita { get; set; }
        public string respProdProvinciaNascita { get; set; }
        public string respProdStatoNascita { get; set; }
        public string respProdIndirizzoResidenza { get; set; }
        public string respProdCapResidenza { get; set; }
        public string respProdComuneResidenza { get; set; }
        public string respProdProvinciaResidenza { get; set; }
        public string respProdStatoResidenza { get; set; }

        public bool     inizializzaArchivio { get; set; }
        public bool     utenteDaAttivare { get; set; }

        public int      ordineId { get; set; }
        public int      anagraficaId { get; set; }

        public int tipoTitolare { get; set; }
    }
}