using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO.CompanyDirectory
{
    public class CompanyDirectoryResponse
    {
        [JsonProperty("common")]
        public CommonData Common { get; set; }

        [JsonProperty("ipa")]
        public IpaData Ipa { get; set; }

        [JsonProperty("runts")]
        public RuntsData Runts { get; set; }

        [JsonProperty("cerved")]
        public CervedData Cerved { get; set; }
    }

    public class CommonData
    {
        [JsonProperty("companies")]
        public List<CommonCompany> Companies { get; set; }

        [JsonProperty("source")]
        public SourceData Source { get; set; }
    }

    public class CommonCompany
    {
        [JsonProperty("fiscalCode")]
        public string FiscalCode { get; set; }

        [JsonProperty("subjectName")]
        public string SubjectName { get; set; }

        [JsonProperty("legalRepresentativeName")]
        public string LegalRepresentativeName { get; set; }

        [JsonProperty("legalRepresentativeSurname")]
        public string LegalRepresentativeSurname { get; set; }
    }

    public class SourceData
    {
        [JsonProperty("dataset")]
        public string Dataset { get; set; }

        [JsonProperty("datasetDate")]
        public DateTime? DatasetDate { get; set; }

        [JsonProperty("checksum")]
        public string Checksum { get; set; }
    }

    public class IpaData
    {
        [JsonProperty("id")]
        public int? Id { get; set; }

        [JsonProperty("ipaChecksum")]
        public string IpaChecksum { get; set; }

        [JsonProperty("ipaCode")]
        public string IpaCode { get; set; }

        [JsonProperty("denomination")]
        public string Denomination { get; set; }

        [JsonProperty("fiscalCode")]
        public string FiscalCode { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("categoryCode")]
        public string CategoryCode { get; set; }

        [JsonProperty("juridicalCode")]
        public string JuridicalCode { get; set; }

        [JsonProperty("atecoCode")]
        public string AtecoCode { get; set; }

        [JsonProperty("isBeingLiquidated")]
        public bool? IsBeingLiquidated { get; set; }

        [JsonProperty("miurCode")]
        public string MiurCode { get; set; }

        [JsonProperty("istatCode")]
        public string IstatCode { get; set; }

        [JsonProperty("acronym")]
        public string Acronym { get; set; }

        [JsonProperty("legalRepName")]
        public string LegalRepName { get; set; }

        [JsonProperty("legalRepSurname")]
        public string LegalRepSurname { get; set; }

        [JsonProperty("legalRepTitle")]
        public string LegalRepTitle { get; set; }

        [JsonProperty("istatCityCode")]
        public string IstatCityCode { get; set; }

        [JsonProperty("cadastralCityCode")]
        public string CadastralCityCode { get; set; }

        [JsonProperty("cityZipCode")]
        public string CityZipCode { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("mail1")]
        public string Mail1 { get; set; }

        [JsonProperty("mail1Type")]
        public string Mail1Type { get; set; }

        [JsonProperty("mail2")]
        public string Mail2 { get; set; }

        [JsonProperty("mail2Type")]
        public string Mail2Type { get; set; }

        [JsonProperty("mail3")]
        public string Mail3 { get; set; }

        [JsonProperty("mail3Type")]
        public string Mail3Type { get; set; }

        [JsonProperty("mail4")]
        public string Mail4 { get; set; }

        [JsonProperty("mail4Type")]
        public string Mail4Type { get; set; }

        [JsonProperty("mail5")]
        public string Mail5 { get; set; }

        [JsonProperty("mail5Type")]
        public string Mail5Type { get; set; }

        [JsonProperty("webSite")]
        public string WebSite { get; set; }

        [JsonProperty("facebookUrl")]
        public string FacebookUrl { get; set; }

        [JsonProperty("linkedinUrl")]
        public string LinkedinUrl { get; set; }

        [JsonProperty("twitterUrl")]
        public string TwitterUrl { get; set; }

        [JsonProperty("youtubeUrl")]
        public string YoutubeUrl { get; set; }

        [JsonProperty("lastUpdate")]
        public DateTime? LastUpdate { get; set; }
    }

    public class RuntsData
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("runtsChecksum")]
        public string RuntsChecksum { get; set; }

        [JsonProperty("fiscalCode")]
        public string FiscalCode { get; set; }

        [JsonProperty("denomination")]
        public string Denomination { get; set; }

        [JsonProperty("repertoire")]
        public string Repertoire { get; set; }

        [JsonProperty("section")]
        public string Section { get; set; }

        [JsonProperty("legalRepSurname")]
        public string LegalRepSurname { get; set; }

        [JsonProperty("legalRepName")]
        public string LegalRepName { get; set; }

        [JsonProperty("network")]
        public string Network { get; set; }

        [JsonProperty("registeredOfficeCity")]
        public string RegisteredOfficeCity { get; set; }

        [JsonProperty("registeredOfficeProvince")]
        public string RegisteredOfficeProvince { get; set; }

        [JsonProperty("fivePerThousand")]
        public string FivePerThousand { get; set; }

        [JsonProperty("registrationDate")]
        public DateTime? RegistrationDate { get; set; }
    }

    public class CervedData
    {
        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("companiesTotalNumber")]
        public int? CompaniesTotalNumber { get; set; }

        [JsonProperty("peopleTotalNumber")]
        public int? PeopleTotalNumber { get; set; }

        [JsonProperty("companies")]
        public List<CervedCompany> Companies { get; set; }

        [JsonProperty("people")]
        public List<CervedPerson> People { get; set; }
    }

    public class CervedCompany
    {
        [JsonProperty("masterData")]
        public CervedMasterData MasterData { get; set; }

        [JsonProperty("activityData")]
        public CervedActivityData ActivityData { get; set; }

        [JsonProperty("paData")]
        public CervedPaData PaData { get; set; }
    }

    public class CervedMasterData
    {
        [JsonProperty("subjectId")]
        public string SubjectId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("taxCode")]
        public string TaxCode { get; set; }

        [JsonProperty("vatNumber")]
        public string VatNumber { get; set; }

        [JsonProperty("address")]
        public CervedAddress Address { get; set; }
    }

    public class CervedAddress
    {
        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("postalCode")]
        public string PostalCode { get; set; }

        [JsonProperty("cityCode")]
        public string CityCode { get; set; }

        [JsonProperty("cityDescription")]
        public string CityDescription { get; set; }

        [JsonProperty("istatCityCode")]
        public string IstatCityCode { get; set; }

        [JsonProperty("provinceCode")]
        public string ProvinceCode { get; set; }

        [JsonProperty("provinceDescription")]
        public string ProvinceDescription { get; set; }
    }

    public class CervedActivityData
    {
        [JsonProperty("atecoCode")]
        public string AtecoCode { get; set; }

        [JsonProperty("ateco")]
        public string Ateco { get; set; }

        [JsonProperty("infocamereAtecoCode")]
        public string InfocamereAtecoCode { get; set; }

        [JsonProperty("infocamereAteco")]
        public string InfocamereAteco { get; set; }

        [JsonProperty("activityStatusCode")]
        public string ActivityStatusCode { get; set; }

        [JsonProperty("operationalFlag")]
        public bool? OperationalFlag { get; set; }

        [JsonProperty("reaCode")]
        public string ReaCode { get; set; }

        [JsonProperty("noReaData")]
        public CervedNoReaData NoReaData { get; set; }

        [JsonProperty("companyForm")]
        public CervedCompanyForm CompanyForm { get; set; }
    }

    public class CervedNoReaData
    {
        [JsonProperty("formCode")]
        public string FormCode { get; set; }

        [JsonProperty("formDescription")]
        public string FormDescription { get; set; }
    }

    public class CervedCompanyForm
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("companyFormClass")]
        public string CompanyFormClass { get; set; }
    }

    public class CervedPaData
    {
        [JsonProperty("paSubject")]
        public bool? PaSubject { get; set; }

        [JsonProperty("paSupplier")]
        public bool? PaSupplier { get; set; }

        [JsonProperty("paOwned")]
        public bool? PaOwned { get; set; }
    }

    public class CervedPerson
    {
        [JsonProperty("masterData")]
        public CervedPersonMasterData MasterData { get; set; }
    }

    public class CervedPersonMasterData
    {
        [JsonProperty("birthDate")]
        public string BirthDate { get; set; }

        [JsonProperty("subjectId")]
        public string SubjectId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("surname")]
        public string Surname { get; set; }

        [JsonProperty("taxCode")]
        public string TaxCode { get; set; }

        [JsonProperty("address")]
        public CervedAddress Address { get; set; }
    }
}
