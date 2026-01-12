namespace Aruba.Business.DTO.ExternalServices.Exentrica
{
    public class AidpCustomerData
    {
        public Enums.AidpCustomerType Type { get; }
        public string Address { get; }
        public string BusinessName { get; }
        public string Country { get; }
        public string Email { get; }
        public string FirstName { get; }
        public string FiscalCode { get; }
        public int Id { get; }
        public string LastName { get; }
        public string Municipality { get; }
        public string MunicipalityCode { get; }
        public string Province { get; }
        public string VatNo { get; }
        public string ZipCode { get; }
        public ReadModel.Enums.SubjectLegalType TypeInOrder { get; }
        public string PhoneNumber { get; }

        public AidpCustomerData(
        Enums.AidpCustomerType type,
        string address,
        string businessName,
        string country,
        string email,
        string firstName,
        string fiscalCode,
        int id,
        string lastName,
        string municipality,
        string municipalityCode,
        string province,
        string vatNo,
        string zipCode,
        ReadModel.Enums.SubjectLegalType typeInOrder,
        string phoneNumber
            )
        {
            Type = type;
            Address = address;
            BusinessName = businessName;
            Country = country;
            Email = email;
            FirstName = firstName;
            FiscalCode = fiscalCode;
            Id = id;
            LastName = lastName;
            Municipality = municipality;
            MunicipalityCode = municipalityCode;
            Province = province;
            VatNo = vatNo;
            ZipCode = zipCode;
            TypeInOrder = typeInOrder;
            PhoneNumber = phoneNumber;
        }
    }
}