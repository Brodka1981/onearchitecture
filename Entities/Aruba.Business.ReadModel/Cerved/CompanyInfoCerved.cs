using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Cerved
{
    public class CompanyInfoCerved
    {
        public string Timestamp { get; set; }
        public int CompaniesTotalNumber { get; set; }
        public int PeopleTotalNumber { get; set; }
        public List<Companies> Companies { get; set; }
        public List<People> People { get; set; }

    }

    public class Companies
    {
        public MasterData MasterData { get; set; }
        public ActivityData ActivityData { get; set; }
        public CompanyForm CompanyForm { get; set; }

    }

    public class People
    {
        public MasterData MasterData { get; set; }
    }

    public class MasterData
    {
        public string BirthDate { get; set; }
        public string SubjectId { get; set; }
        public string Name { get; set; }
        public string TaxCode { get; set; }
        public string VatNumber { get; set; }
        public Address Address { get; set; }
    }

    public class Address
    {
        public string Description { get; set; }
        public string PostalCode { get; set; }
        public string CityCode { get; set; }
        public string CityDescription { get; set; }
        public string IstatCityCode { get; set; }
        public string ProvinceCode { get; }
        public string ProvinceDescription { get; set; }
    }

    public class PaData
    {
        public bool PaSubject { get; set; }
        public bool PaSupplier { get; set; }
        public bool PaOwned { get; set; }

    }

    public class ActivityData
    {
        public string AtecoCode { get; set; }
        public string Ateco { get; set; }
        public string InfocamereAtecoCode { get; set; }
        public string InfocamereAteco { get; set; }
        public string ActivityStatusCode { get; set; }
        public bool OperationalFlag { get; set; }
        public string ReaCode { get; set; }
        public NoReaData NoReaData { get; set; }
        public CompanyForm CompanyForm { get; set; }
    }

    public class NoReaData
    {
        public string FormCode { get; set; }
        public string FormDescription { get; set; }
    }

    public class CompanyForm
    {
        public string Code { get; set; }
        public string Description { get; set; }
        public string CompanyFormClass { get; set; }
    }
}
