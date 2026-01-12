using Aruba.Business.DTO.Enums;


namespace Aruba.Business.DTO
{
    public class InvoiceDataService
    {
        public int IdService { get; set; }
        public InvoiceServiceType ServiceType { get; set; }
        public string ServiceDescription { get; set; }
        public string CommercialContractCode { get; set; }
    }
}
