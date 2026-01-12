using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.DTO
{
    public class CreateMandateSddRequest
    {
        public CreateMandateDebtor Debtor { get; set; }
        public bool SkipNotification { get; set; }
        public string AccountHoldersCheckIban { get; set; }

        public class CreateMandateDebtor
        {
            public string BicCode { get; set; }
            public string BuildingNumber { get; set; }
            public string City { get; set; }
            public string CountryCode { get; set; }
            public string FiscalCode { get; set; }
            public string Iban { get; set; }
            public string Id { get; set; }
            public string Name { get; set; }
            public string PostalCode { get; set; }
            public string Province { get; set; }
            public string Street { get; set; }
            public DebtorType Type { get; set; }
        }
    }
}