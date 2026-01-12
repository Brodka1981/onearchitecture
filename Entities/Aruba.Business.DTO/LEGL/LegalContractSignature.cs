namespace Aruba.Business.DTO
{
    public class LegalContractSignature
    {
        public string ContractCode { get; set; }
        public bool IsSigned { get; set; }
        public string Language { get; set; }
        public int Version { get; set; }
    }
}
