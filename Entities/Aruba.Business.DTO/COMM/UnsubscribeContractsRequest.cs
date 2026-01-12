using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class UnsubscribeContractsRequest
    {
        public string CodiceTipoInformativa { get; set; }
        public string IDAnagraficaHashed { get; set; }
        public string IPAddress { get; set; }
    }
}