using System.Collections.Generic;

namespace Aruba.Business.DTO
{

    public class RequestCreateTransaction
    {
        public List<object> Constraints { get; set; }
        public string IdentificationSubjectType { get; set; }
        public IdentificationSubjectInfo IdentificationSubjectInfo { get; set; }
        public byte[] File { get; set; }
        public string CallbackUrl { get; set; }
        public List<IdentificationMethod> IdentificationMethod { get; set; }
        public bool DataStorageMandatory { get; set; }
        public string SaleChannel { get; set; }
        public string ResponseType { get; set; }

    }
}