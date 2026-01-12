
namespace Aruba.Business.DTO.ESecurity
{
    public class DocFlyAllineaAnagraficaResponse
    {
        public bool Succeeded { get; set; }
        public string ErrorMessage { get; set; }
        public int? ErrorCode { get; set; }
        public string DatiAnagrafica { get; set; }
        public int? ServiceId { get; set; }
    }
}
