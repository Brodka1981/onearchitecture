
using System.Collections.Generic;

namespace Aruba.Business.DTO.ESecurity
{
    public class DocFlyAllineaAnagraficaRequest
    {
        public string token { get; set; }
        public List<string> ListUsers { get; set; }
        public string username { get; set; }
        public string ResellerCode { get; set; }
        public string Nome { get; set; }
        public string RagioneSociale { get; set; }
        public string CodiceFiscale { get; set; }
        public string Telefono { get; set; }
        public string Indirizzo { get; set; }
        public string Cap { get; set; }
        public string Comune { get; set; }
        public string Provincia { get; set; }
        public string Stato { get; set; }
        public string Pec { get; set; }
        public string Email { get; set; }
        public string RespConsNome { get; set; }
        public string RespConsCognome { get; set; }
        public string RespConsCodiceFiscale { get; set; }
        public string RespConsTelefono { get; set; }
        public string RespProdNome { get; set; }
        public string RespProdCognome { get; set; }
        public string RespProdCodiceFiscale { get; set; }
        public string RespProdTelefono { get; set; }
        public string RespProdPec { get; set; }
        public string RespProdEmail { get; set; }
    }
}
