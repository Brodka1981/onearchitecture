using Aruba.Business.ReadModel;
using Aruba.Business.DTO.ESecurity.Result;

namespace Aruba.Business.DTO
{
    public class OPImportSpidCustomerResponse : BaseResult
    {
        public bool NewCustomerCreated { get; set; }
        public bool NewLoginCreated { get; set; }
        public bool MailCredentialsSended { get; set; }
        public CustomerResult CustomerData { get; set; }

    }

}
