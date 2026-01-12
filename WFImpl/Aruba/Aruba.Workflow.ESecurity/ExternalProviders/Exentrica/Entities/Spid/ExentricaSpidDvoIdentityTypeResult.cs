namespace Aruba.Workflow.ESecurity.ExternalProviders.Exentrica.Entities
{
    public class ExentricaSpidDvoIdentityTypeResult
    {
        public int Id { get; set; }
        public string Codice { get; set; }
        public string Descrizione { get; set; }
        public bool Reusable { get; set; }
        public bool Reconfirm { get; set; }
        public string CodiceEnum { get; set; }
    }
}