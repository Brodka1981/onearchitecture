using Aruba.Business.ReadModel.Enums;

namespace Aruba.Workflow.ESecurity.ExternalProviders.Exentrica
{
    public class AidpCustomerData
    {
        public AidpCustomerType Type { get; set; }
        public string           Address { get; set; }
        public string           BusinessName { get; set; }
        public string           Country { get; set; }
        public string           Email { get; set; }
        public string           FirstName { get; set; }
        public string           FiscalCode { get; set; }
        public int              Id { get; set; }
        public string           LastName { get; set; }
        public string           Municipality { get; set; }
        public string           MunicipalityCode { get; set; }
        public string           Province { get; set; }
        public string           VatNo { get; set; }
        public string           ZipCode { get; set; }
        public SubjectLegalType TypeInOrder { get; set; }
        public string           RegistryEmail { get; set; }
        public string           RegistryCellNumber { get; set; }
    }
}