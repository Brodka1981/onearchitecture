using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.AUTH;
using Aruba.Business.ReadModel.Blacklist;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.ReverseDNS;
using Aruba.Business.ReadModel.TECHNORAIL.MyDatacenter.SqlQueryResults;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Common.CloudDcs;
using Aruba.Managment.DAL.FullDAL;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;
using Aruba.ServiceReferences.TechnorailSec;
using Aruba.Technorail.DAL;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;

using readModel = Aruba.Business.ReadModel;

namespace Aruba.Interfaces.ReadModel
{
    public class CUST_ReadModelInterface : ModelInterfaceBase
    {
        private ArubaCommSysReadDAL dalCommSys = new ArubaCommSysReadDAL();

        private ArubaRegistryReadDAL dalRegistry = new ArubaRegistryReadDAL();
        private ArubaNotificationReadDAL dalNotification = new ArubaNotificationReadDAL();
        private ArubaTechnorailDAL technorail = new ArubaTechnorailDAL();
        private ArubaDeliveryFullDAL dalDelivery = new ArubaDeliveryFullDAL();
        private static List<Company> Companies;
        private static List<Country> Countries;
        private static object CitiesCacheLock = new object();
        private static readonly ConcurrentDictionary<int, string> _companyCodes = new ConcurrentDictionary<int, string>();

        public CUST_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {
            InitializeCache(dalCommSys);
        }

        private static void InitializeCache(ArubaCommSysReadDAL dalCommSys)
        {
            if (Companies == null)
            {
                Companies = dalCommSys.Context.GetCompanies(null).Select(comp => new Company()
                {
                    CompanyCode = comp.SubjectCode,
                    Name = comp.BusinessName,
                    Status = comp.Status,
                    StatusId = comp.StatusId
                }).ToList();
            }

            LoadCountries(dalCommSys);
        }

        public static void ReloadCacheCountries()
        {
            LoadCountries(new ArubaCommSysReadDAL(), true);
        }

        private static void LoadCountries(ArubaCommSysReadDAL dalCommSys, bool force = false)
        {
            if (Countries == null || force)
            {
                lock (CitiesCacheLock)
                {
                    if (Countries == null || force)
                    {
                        var countries = dalCommSys.Context.GetCountries(null).Select(p => new Country()
                        {
                            CountryID = p.CountryID,
                            NameEnglish = p.NameEnglish,
                            IsoCode = p.IsoCode,
                            PhonePrefix = p.PhonePrefix,
                            Provinces = new List<Province>(),
                            Cities = new List<City>(),
                            ITFCCode = p.ITFCCode,
                            IsEU = p.IsEU
                        }).OrderBy(x => x.NameEnglish).ToList();

                        var countriesByIds = countries.ToDictionary(p => p.CountryID);

                        var cities = dalCommSys.Context.GetCities(null).Select(p => new City()
                        {
                            NameEnglish = p.NameEnglish,
                            CountryID = p.CountryID,
                            Code = p.Code,
                            ProvinceID = p.ProvinceID,
                            CityID = p.CityID
                        }).OrderBy(x => x.NameEnglish).ToList();

                        var provinces = dalCommSys.Context.GetProvinces(null).Select(p => new Province()
                        {
                            CountryID = p.CountryID,
                            NameEnglish = p.NameEnglish,
                            Code = p.Code,
                            ProvinceID = p.ProvinceID,
                        }).OrderBy(x => x.NameEnglish).ToList();

                        foreach (var province in provinces)
                        {
                            countriesByIds[province.CountryID].Provinces.Add(province);
                        }

                        foreach (var city in cities)
                        {
                            countriesByIds[city.CountryID.Value].Cities.Add(city);
                        }

                        Countries = countries;
                    }
                }
            }
        }

        public Company GetCompanyByCode(string companyCode)
        {
            return Companies.Where(comp => comp.CompanyCode == companyCode).First();
        }

        public List<Company> GetCompanies()
        {
            return Companies.Where(comp => comp.CompanyCode == UserContext.CompanyCode).ToList();
        }

        public City GetCityByName(string name)
        {
            return dalCommSys.Context.GetCityByName(name).Select(p => new City()
            {
                CityID = p.CityID,
                Code = p.Code,
                CountryID = p.CountryID,
                NameEnglish = p.NameEnglish,
                ProvinceID = p.ProvinceID
            }).FirstOrDefault();
        }

        public City GetCityByCode(string code)
        {
            return dalCommSys.Context.GetCityByCode(code).Select(p => new City()
            {
                CityID = p.CityID,
                Code = p.Code,
                CountryID = p.CountryID,
                NameEnglish = p.NameEnglish,
                ProvinceID = p.ProvinceID
            }).FirstOrDefault();
        }

        public List<Country> GetCountries(string isoCodes, bool includeChildren, bool forceReload = false)
        {
            LoadCountries(dalCommSys, forceReload);
            var countries = new List<Country>();
            lock (CitiesCacheLock)
            {
                countries = Helper.DeepCopyObject<List<Country>>(Countries);
            }

            if (!string.IsNullOrWhiteSpace(isoCodes))
            {
                countries = countries.Where(c => isoCodes.Split(',').Contains(c.IsoCode)).ToList();
            }

            if (!includeChildren)
            {
                foreach (var country in countries)
                {
                    country.Provinces = null;
                    country.Cities = null;
                }
            }

            return countries;
        }



        public bool? IsCountryInEU(string isoCode)
        {
            var country = GetCountries(isoCode, false);
            if (country != null)
            {
                return country.FirstOrDefault().IsEU;
            }
            return null;
        }

        public string GetPrefixForIsoCode(string isoCode)
        {
            if (string.IsNullOrWhiteSpace(isoCode))
                return null;

            var country = GetCountries(isoCode, false);
            if (country != null)
            {
                return country.FirstOrDefault().PhonePrefix;
            }
            return null;
        }

        public bool IsAnyCountry(string countryCode)
        {
            if (String.IsNullOrEmpty(countryCode))
                return false;

            var outputParameter = new System.Data.Entity.Core.Objects.ObjectParameter("IsExists", typeof(bool));
            dalCommSys.Context.IsAnyCountry(countryCode, outputParameter);
            return (bool)outputParameter.Value;
        }

        public bool IsCityMappedWithProvinceAndCountry(string cityCode, string provinceCode, string countryCode)
        {
            if (String.IsNullOrEmpty(cityCode) || String.IsNullOrEmpty(provinceCode) || String.IsNullOrEmpty(countryCode))
                return false;

            var outputParameter = new System.Data.Entity.Core.Objects.ObjectParameter("IsExists", typeof(bool));
            dalCommSys.Context.IsCityMappedWithProvinceAndCountry(cityCode, provinceCode, countryCode, outputParameter);
            return (bool)outputParameter.Value;
        }

        public bool IsProvinceMappedWithCountry(string provinceCode, string countryCode)
        {
            if (String.IsNullOrEmpty(provinceCode) || String.IsNullOrEmpty(countryCode))
                return false;

            var outputParameter = new System.Data.Entity.Core.Objects.ObjectParameter("IsExists", typeof(bool));
            dalCommSys.Context.IsProvinceMappedWithCountry(provinceCode, countryCode, outputParameter);
            return (bool)outputParameter.Value;
        }

        public bool CheckAnagraficaHasFullPersonalData(string login)
        {
            var ret = technorail.ArubaTechnorailContext.USP_Anagrafica_CheckAnagraficaHasFullPersonalData(login).FirstOrDefault();
            return ret == 1;
        }

        public string GetCompanyBillingProviderType(string companyCode)
        {
            return dalCommSys.Context.GetCompanyBillingProviderType(companyCode).SingleOrDefault();
        }

        public List<string> GetPhonePrefixes()
        {
            return dalCommSys.Context.GetPhonePrefixes().ToList();
        }

        public PhoneNumber GetPhoneNumberFromString(string phoneNumberString, string phonePrefixFromCountryCode)
        {
            if (!string.IsNullOrWhiteSpace(phoneNumberString))
            {
                List<string> phonePrefixes = GetPhonePrefixes();
                return ParsePhoneNumber(phoneNumberString, phonePrefixes, phonePrefixFromCountryCode);
            }
            return null;
        }

        public CustomerInfo GetCustomer(string login, string customerCode)
        {
            CustomerInfo r;
            if (CompatibilityLevel == enCompatibilityLevel.NewArch)
            {
                r = GetCustomerNewArch(login, customerCode);
            }
            else
            {
                r = GetCustomerOldArch(null, login, customerCode.ToIntNull());
            }
            //TODO Giacomo: Rimuovere righe sotto.
            //if (r != null && r.ContactData != null)
            //  r.ContactData.Email = "teststaging@staff.aruba.it";
            return r;
        }

        public DTO.CustomerInternal GetCustomerToModifyModel(int customerId)
        {
            var customer = GetCustomer(null, customerId.ToString());

            var internalCustomerEntity = new DTO.CustomerInternal()
            {
                IsInternalProcedure = true,
                CompanyCode = customer.CompanyCode,
                CustomerCode = customer.CustomerCode,
                BrandCode = customer.BrandCode,
                ContactData = new DTO.CustomerContactData()
                {
                    SubjectLegalTypeID = (int)customer.ContactData.SubjectLegalTypeID,
                    CertifiedEmail = customer.ContactData.CertifiedEmail,
                    City = customer.ContactData.City,
                    CityCode = customer.ContactData.CityCode,
                    CountryCode = customer.ContactData.CountryCode,
                    BirthDate = customer.ContactData.BirthDate != null ? customer.ContactData.BirthDate.GetValueOrDefault() : new DateTime(1800, 1, 1),
                    BirthCity = customer.ContactData.BirthCity,
                    BirthCityCode = customer.ContactData.BirthCityCode,
                    BirthCountryCode = customer.ContactData.BirthCountryCode,
                    BirthProvince = customer.ContactData.BirthProvince,
                    BirthProvinceCode = customer.ContactData.BirthProvinceCode,
                    BusinessName = customer.ContactData.BusinessName,
                    FirstName = customer.ContactData.FirstName,
                    LastName = customer.ContactData.LastName,
                    VatNumber2 = customer.ContactData.VatNumber2,
                    DocumentTypeID = customer.ContactData.DocumentTypeID ?? 0,
                    Email = customer.ContactData.Email,
                    Facebook = customer.ContactData.Facebook,
                    FaxNumber = customer.ContactData.FaxNumber != null ? new DTO.PhoneNumber() { Number = customer.ContactData.FaxNumber.Number, Prefix = customer.ContactData.FaxNumber.Prefix } : new DTO.PhoneNumber(),
                    Gender = customer.ContactData.Gender,
                    IdentificationDocumentCertificationAuthority = customer.ContactData.IdentificationDocumentCertificationAuthority,
                    IdentificationDocumentNumber = customer.ContactData.IdentificationDocumentNumber,
                    IdentificationDocumentValidFromDate = customer.ContactData.IdentificationDocumentValidFromDate,
                    MobilePhoneNumber = customer.ContactData.MobilePhoneNumber != null ? new DTO.PhoneNumber() { Number = customer.ContactData.MobilePhoneNumber.Number, Prefix = customer.ContactData.MobilePhoneNumber.Prefix } : new DTO.PhoneNumber(),
                    PhoneNumber = customer.ContactData.PhoneNumber != null ? new DTO.PhoneNumber() { Number = customer.ContactData.PhoneNumber.Number, Prefix = customer.ContactData.PhoneNumber.Prefix } : new DTO.PhoneNumber(),
                    Province = customer.ContactData.Province,
                    ProvinceCode = customer.ContactData.ProvinceCode,
                    SecondaryEmail = customer.ContactData.SecondaryEmail,
                    Skype = customer.ContactData.Skype,
                    StreetAddress = customer.ContactData.StreetAddress,
                    StreetNumber = customer.ContactData.StreetNumber,
                    Twitter = customer.ContactData.Twitter,
                    ZipCode = customer.ContactData.ZipCode,
                    FiscalCode = customer.ContactData.FiscalCode,
                    VatNumber1 = customer.ContactData.VatNumber1
                }
            };
            internalCustomerEntity.CommLanguage = customer.CommLanguage;
            return internalCustomerEntity;
        }

        public CustomerInfoContactData GetOrderSubjectIdentity(string orderCode, int identityTypeID)
        {
            return dalCommSys.Context.GetOrderIdentity(identityTypeID, orderCode).Select(ide => new CustomerInfoContactData()
            {
                CustomerIdentityID = ide.SubjectIdentityID,
                SubjectLegalTypeID = ide.SubjectIdentityLegalTypeId,
                IdentityType = (CustomerIdentityType)ide.SubjectIdentityTypeId,
                InstanceNumber = ide.IdentityInstanceNumber,
                AnagraphicCode = "TODO",
                BirthCity = ide.BirthCity,
                BirthCityCode = ide.BirthCityCode,
                BirthCountryCode = ide.BirthCountryCode,
                BirthDate = ide.BirthDate,
                BirthProvince = ide.BirthProvince,
                BirthProvinceCode = ide.BirthProvinceCode,
                BusinessName = ide.BusinessName,
                CertifiedEmail = ide.CertifiedEmail,
                City = ide.City,
                CityCode = ide.CityCode,
                ClientCode = null,
                ClientCodeArubaDomains = null,
                CountryCode = ide.CountryCode,
                DocumentTypeID = null,
                Email = ide.Email,
                Facebook = ide.Facebook,
                FaxNumber = PhoneNumber.GetPhoneNumberFromString(ide.FaxNumber),
                FirstName = ide.FirstName,
                FiscalCode = ide.FiscalCode,
                FlagReseller = null,
                Gender = ide.Gender != null ? ide.Gender.ToCharArray().FirstOrDefault() : (char?)null,
                IdentificationDocumentCertificationAuthority = null,
                IdentificationDocumentNumber = null,
                IdentificationDocumentValidFromDate = null,
                Imported = null,
                LastName = ide.LastName,
                MobilePhoneNumber = PhoneNumber.GetPhoneNumberFromString(ide.MobilePhoneNumber),
                PassPartoutCode = null,
                PhoneNumber = PhoneNumber.GetPhoneNumberFromString(ide.PhoneNumber),
                Province = ide.Province,
                ProvinceCode = ide.ProvinceCode,
                SecondaryEmail = ide.SecondaryEmail,
                Skype = ide.Skype,
                StreetAddress = ide.StreetAddress,
                StreetNumber = ide.StreetNumber.ToString(),
                Twitter = ide.Twitter,
                VatNumber1 = ide.VatNumber1,
                VatNumber2 = ide.VatNumber2,
                ZipCode = ide.ZipCode,
            }).Single();
        }

        public CustomerInfo GetCustomer(string companyCode, string login, string customerCode, readModel.enums.InvoiceServiceType? serviceType = null)
        {
            CustomerInfo r = null;
            if (CompatibilityLevel == enCompatibilityLevel.NewArch)
            {
                r = GetCustomerNewArch(login, customerCode, companyCode);
            }
            else
            {
                r = GetCustomerOldArch(companyCode, login, customerCode.ToIntNull(), serviceType);
            }
            //TODO Giacomo: Rimuovere righe sotto.
            //if (r != null && r.ContactData != null)
            //  r.ContactData.Email = "teststaging@staff.aruba.it";
            return r;
        }

        public bool ValidateUserNameRemindToken(string token, int validityHours)
        {
            return dalRegistry.Context.ValidateUsernameRemindToken(token, validityHours).FirstOrDefault().GetValueOrDefault();
        }

        public UsernameRequestParameter GetUsernameRequestParameter(string token)
        {
            var request = dalRegistry.Context.LoadUserNameRequestParameter(token).FirstOrDefault();

            return new UsernameRequestParameter()
            {
                Type = request.SearchType,
                Value = request.SearchValue,
            };
        }

        private CustomerInfo GetCustomerNewArch(string login, string customerCode, string companyCode = null)
        {
            if (string.IsNullOrEmpty(login) && customerCode == null)
            {
                throw new ArgumentException("Specify at least one between login and id.");
            }
            else if (!string.IsNullOrEmpty(login) && customerCode == null)
            {
                if (companyCode == null)
                    companyCode = UserContext.CompanyCode;

                customerCode = GetCustomerCodeByLogin(companyCode, login);

                if (customerCode == null)
                {
                    throw new ArgumentException("Username not exists");
                }
            }

            //Call the SP
            var listBase = dalCommSys.Context.GetCustomerDetail(customerCode, true).ToList();

            if (listBase != null && listBase.Any())
            {
                //Get list of Customers Master
                var listCustomers = listBase.Select(cust => new CustomerInfo()
                {
                    CompanyCode = cust.CompanyCode,
                    BrandCode = cust.BrandCode,
                    BrandName = cust.BrandName,
                    //CustomerID = cust.SubjectId,
                    CustomerCode = cust.SubjectCode,
                    //CustomerTypeID = cust.CustomerTypeID,
                    //Login = cust.UserName,
                    HasDefaultPriceList = cust.HasDefaultPriceList ?? false,
                    PriceListCode = cust.PriceListCode,
                    PriceListName = cust.PriceListName,
                }).GroupBy(x => x.CustomerCode)
                  .Select(x => x.First()).ToList();

                listCustomers.ForEach(cust => cust.Usernames = listBase.Where(c => c.SubjectCode == cust.CustomerCode).Select(c => c.User_Username).ToList());

                //Fill ContactData
                listCustomers.ForEach(cust => cust.ContactData =
                    listBase.Where(c => c.SubjectCode == cust.CustomerCode && c.Ide_IdentityTypeId == (int)CustomerIdentityType.Main).Select(ide => new CustomerInfoContactData()
                    {
                        CustomerIdentityID = ide.Ide_IdentityID,
                        SubjectLegalTypeID = ide.Ide_SubjectLegalType,
                        IdentityType = (CustomerIdentityType)ide.Ide_IdentityTypeId,
                        InstanceNumber = ide.IdentityInstanceNumber,
                        AnagraphicCode = ide.SubjectCode,
                        BirthCity = ide.Ide_BirthCity,
                        BirthCityCode = ide.Ide_BirthCityCode,
                        BirthCountryCode = ide.Ide_BirthCountryCode,
                        BirthDate = ide.Ide_BirthDate,
                        BirthProvince = ide.Ide_BirthProvince,
                        BirthProvinceCode = ide.Ide_BirthProvinceCode,
                        BusinessName = ide.Ide_BusinessName,
                        CertifiedEmail = ide.Ide_CertifiedEmail,
                        City = ide.Ide_City,
                        CityCode = ide.Ide_CityCode,
                        ClientCode = null,
                        ClientCodeArubaDomains = null,
                        CountryCode = ide.Ide_CountryCode,
                        DocumentTypeID = null,
                        Email = ide.Ide_Email,
                        Facebook = ide.Ide_Facebook,
                        FaxNumber = PhoneNumber.GetPhoneNumberFromString(ide.Ide_FaxNumber),
                        FirstName = ide.Ide_FirstName,
                        FiscalCode = ide.Ide_FiscalCode,
                        FlagReseller = null,
                        Gender = ide.Ide_Gender != null ? ide.Ide_Gender.ToCharArray().FirstOrDefault() : (char?)null,
                        IdentificationDocumentCertificationAuthority = null,
                        IdentificationDocumentNumber = null,
                        IdentificationDocumentValidFromDate = null,
                        Imported = null,
                        LastName = ide.Ide_LastName,
                        MobilePhoneNumber = PhoneNumber.GetPhoneNumberFromString(ide.Ide_MobilePhoneNumber),
                        PassPartoutCode = null,
                        PhoneNumber = PhoneNumber.GetPhoneNumberFromString(ide.Ide_PhoneNumber),
                        Province = ide.Ide_Province,
                        ProvinceCode = ide.Ide_ProvinceCode,
                        SecondaryEmail = ide.Ide_SecondaryEmail,
                        Skype = ide.Ide_Skype,
                        StreetAddress = ide.Ide_StreetAddress,
                        StreetNumber = ide.Ide_StreetNumber.ToString(),
                        Twitter = ide.Ide_Twitter,
                        VatNumber1 = ide.Ide_VatNumber1,
                        VatNumber2 = ide.Ide_VatNumber2,
                        ZipCode = ide.Ide_ZipCode,
                        Notes = listBase.Where(not => not.SubjectCode == cust.CustomerCode).Select(not => new CustomerInfoNote()
                        {
                            CustomerID = not.Not_CustomerId.GetValueOrDefault(),
                            Date = not.Not_DateNote.GetValueOrDefault(),
                            Text = not.Not_TextNote
                        }).ToList()
                    }).FirstOrDefault());

                //Fill LegaleRepresentative
                listCustomers.ForEach(cust => cust.LegaleRepresentative =
                    listBase.Where(c => c.SubjectCode == cust.CustomerCode && c.Ide_IdentityTypeId == (int)CustomerIdentityType.LegalRappresentative).Select(ide => new CustomerInfoContactData()
                    {
                        CustomerIdentityID = ide.Ide_IdentityID,
                        SubjectLegalTypeID = ide.Ide_SubjectLegalType,
                        IdentityType = (CustomerIdentityType)ide.Ide_IdentityTypeId,
                        InstanceNumber = ide.IdentityInstanceNumber,
                        AnagraphicCode = ide.SubjectCode,
                        BirthCity = ide.Ide_BirthCity,
                        BirthCityCode = ide.Ide_BirthCityCode,
                        BirthCountryCode = ide.Ide_BirthCountryCode,
                        BirthDate = ide.Ide_BirthDate,
                        BirthProvince = ide.Ide_BirthProvince,
                        BirthProvinceCode = ide.Ide_BirthProvinceCode,
                        BusinessName = ide.Ide_BusinessName,
                        CertifiedEmail = ide.Ide_CertifiedEmail,
                        City = ide.Ide_City,
                        CityCode = ide.Ide_CityCode,
                        ClientCode = null,
                        ClientCodeArubaDomains = null,
                        CountryCode = ide.Ide_CountryCode,
                        DocumentTypeID = null,
                        Email = ide.Ide_Email,
                        Facebook = ide.Ide_Facebook,
                        FaxNumber = PhoneNumber.GetPhoneNumberFromString(ide.Ide_FaxNumber),
                        FirstName = ide.Ide_FirstName,
                        FiscalCode = ide.Ide_FiscalCode,
                        FlagReseller = null,
                        Gender = ide.Ide_Gender != null ? ide.Ide_Gender.ToCharArray().FirstOrDefault() : (char?)null,
                        IdentificationDocumentCertificationAuthority = null,
                        IdentificationDocumentNumber = null,
                        IdentificationDocumentValidFromDate = null,
                        Imported = null,
                        LastName = ide.Ide_LastName,
                        MobilePhoneNumber = PhoneNumber.GetPhoneNumberFromString(ide.Ide_MobilePhoneNumber),
                        PassPartoutCode = null,
                        PhoneNumber = PhoneNumber.GetPhoneNumberFromString(ide.Ide_PhoneNumber),
                        Province = ide.Ide_Province,
                        ProvinceCode = ide.Ide_ProvinceCode,
                        SecondaryEmail = ide.Ide_SecondaryEmail,
                        Skype = ide.Ide_Skype,
                        StreetAddress = ide.Ide_StreetAddress,
                        StreetNumber = ide.Ide_StreetNumber.ToString(),
                        Twitter = ide.Ide_Twitter,
                        VatNumber1 = ide.Ide_VatNumber1,
                        VatNumber2 = ide.Ide_VatNumber2,
                        ZipCode = ide.Ide_ZipCode,
                        Notes = null,
                    }).FirstOrDefault());

                listCustomers.ForEach(cust => cust.Addresses =
                    listBase.Where(c => c.SubjectCode == cust.CustomerCode &&
                        (c.Ide_IdentityTypeId != (int)CustomerIdentityType.Main &&
                        c.Ide_IdentityTypeId != (int)CustomerIdentityType.LegalRappresentative))
                        .Select(ide => new CustomerInfoContactData()
                        {
                            CustomerIdentityID = ide.Ide_IdentityID,
                            SubjectLegalTypeID = ide.Ide_SubjectLegalType,
                            IdentityType = (CustomerIdentityType)ide.Ide_IdentityTypeId,
                            InstanceNumber = ide.IdentityInstanceNumber,
                            AnagraphicCode = ide.SubjectCode,
                            BirthCity = ide.Ide_BirthCity,
                            BirthCityCode = ide.Ide_BirthCityCode,
                            BirthCountryCode = ide.Ide_BirthCountryCode,
                            BirthDate = ide.Ide_BirthDate,
                            BirthProvince = ide.Ide_BirthProvince,
                            BirthProvinceCode = ide.Ide_BirthProvinceCode,
                            BusinessName = ide.Ide_BusinessName,
                            CertifiedEmail = ide.Ide_CertifiedEmail,
                            City = ide.Ide_City,
                            CityCode = ide.Ide_CityCode,
                            ClientCode = null,
                            ClientCodeArubaDomains = null,
                            CountryCode = ide.Ide_CountryCode,
                            DocumentTypeID = null,
                            Email = ide.Ide_Email,
                            Facebook = ide.Ide_Facebook,
                            FaxNumber = PhoneNumber.GetPhoneNumberFromString(ide.Ide_FaxNumber),
                            FirstName = ide.Ide_FirstName,
                            FiscalCode = ide.Ide_FiscalCode,
                            FlagReseller = null,
                            Gender = ide.Ide_Gender != null ? ide.Ide_Gender.ToCharArray().FirstOrDefault() : (char?)null,
                            IdentificationDocumentCertificationAuthority = null,
                            IdentificationDocumentNumber = null,
                            IdentificationDocumentValidFromDate = null,
                            Imported = null,
                            LastName = ide.Ide_LastName,
                            MobilePhoneNumber = PhoneNumber.GetPhoneNumberFromString(ide.Ide_MobilePhoneNumber),
                            PassPartoutCode = null,
                            PhoneNumber = PhoneNumber.GetPhoneNumberFromString(ide.Ide_PhoneNumber),
                            Province = ide.Ide_Province,
                            ProvinceCode = ide.Ide_ProvinceCode,
                            SecondaryEmail = ide.Ide_SecondaryEmail,
                            Skype = ide.Ide_Skype,
                            StreetAddress = ide.Ide_StreetAddress,
                            StreetNumber = ide.Ide_StreetNumber.ToString(),
                            Twitter = ide.Ide_Twitter,
                            VatNumber1 = ide.Ide_VatNumber1,
                            VatNumber2 = ide.Ide_VatNumber2,
                            ZipCode = ide.Ide_ZipCode,
                            Notes = null,
                        }).ToList());

                return listCustomers.FirstOrDefault();
            }
            else
            {
                return null;
            }
        }

        public AnagraficaExtended GetAnagraficaExtendedByIDAnagrafica(int IDAnagrafica)
        {
            var anagraficaBasic = technorail.ArubaTechnorailContext.USP_Anagrafica_GetAnagraficaByIDAnagrafica(IDAnagrafica).Select(anagrafica => new Anagrafica
            {
                Abi = anagrafica.Abi,
                Cab = anagrafica.Cab,
                Cap = anagrafica.Cap,
                Cell = anagrafica.Cell,
                CodCliente = anagrafica.CodCliente.HasValue ? (int?)Convert.ToInt32(anagrafica.CodCliente.Value) : null,
                CodClienteDominiAruba = anagrafica.CodClienteDominiAruba,
                CodFisPi = anagrafica.CodFisPi,
                CodiceAnagrafico = anagrafica.CodiceAnagrafico,
                CodiceFiscale = anagrafica.CodiceFiscale,
                CodicePasspartout = anagrafica.CodicePasspartout,
                CognomeRs = anagrafica.CognomeRs,
                Comune = anagrafica.Comune,
                ContoCorrente = anagrafica.ContoCorrente,
                Email = anagrafica.Email,
                Fax = anagrafica.Fax,
                FlagAzPr = anagrafica.FlagAzPr,
                FlagRivenditore = anagrafica.FlagRivenditore,
                IDAnagrafica = anagrafica.IDAnagrafica,
                IDTipoUtenteAnagrafica = anagrafica.IDTipoUtenteAnagrafica,
                Importato = anagrafica.Importato.HasValue ? (int?)Convert.ToInt32(anagrafica.Importato.Value) : null,
                Indirizzo = anagrafica.Indirizzo,
                Nome = anagrafica.Nome,
                NomeBanca = anagrafica.NomeBanca,
                Note = anagrafica.Note,
                NumeroDocumento = anagrafica.NumeroDocumento,
                PartitaIva = anagrafica.PartitaIva,
                Password = anagrafica.Password,
                PasswordDominiAruba = anagrafica.PasswordDominiAruba,
                Provincia = anagrafica.Pr,
                Realm = anagrafica.Realm,
                Stato = anagrafica.Stato,
                Telefono = anagrafica.Tel,
                TipoDocumento = anagrafica.TipoDocumento,
                UserName = anagrafica.UserName,
                UserPass = anagrafica.UserPass
            }).OrderByDescending(x => x.IDAnagrafica).FirstOrDefault();

            if (anagraficaBasic == null)
            {
                return null;
            }

            var anagraficaDetails = technorail.ArubaTechnorailContext.USP_Anagrafica_GetAnagraficaDatiAggiuntiviByIDAnagrafica(IDAnagrafica).Select(anagraficaDatiAggiuntivi => new AnagraficaDatiAggiuntivi
            {
                Cognome = anagraficaDatiAggiuntivi.Cognome,
                ComuneNascita = anagraficaDatiAggiuntivi.ComuneNascita,
                DataNascita = anagraficaDatiAggiuntivi.DataNascita,
                DataRilascioDocumento = anagraficaDatiAggiuntivi.DataRilascioDocumento,
                Email = anagraficaDatiAggiuntivi.Email,
                EmailCertificata = anagraficaDatiAggiuntivi.EmailCertificata,
                EnteRilascioDocumento = anagraficaDatiAggiuntivi.EnteRilascioDocumento,
                Facebook = anagraficaDatiAggiuntivi.Facebook,
                IDAnagrafica = anagraficaDatiAggiuntivi.IDAnagrafica,
                IDAnagraficaDatiAggiuntivi = anagraficaDatiAggiuntivi.IDAnagraficaDatiAggiuntivi,
                IDAnagraficaDocumenti = anagraficaDatiAggiuntivi.IDAnagraficaDocumenti,
                NumeroDocumento = anagraficaDatiAggiuntivi.NumeroDocumento,
                ProvinciaNascita = anagraficaDatiAggiuntivi.ProvinciaNascita,
                Sesso = !String.IsNullOrWhiteSpace(anagraficaDatiAggiuntivi.Sesso) ? (char?)anagraficaDatiAggiuntivi.Sesso[0] : null,
                Skype = anagraficaDatiAggiuntivi.Skype,
                StatoNascita = anagraficaDatiAggiuntivi.StatoNascita,
                Twitter = anagraficaDatiAggiuntivi.Twitter,
                CommLanguage = anagraficaDatiAggiuntivi.CommLanguage,
                FlagEsenteIva = anagraficaDatiAggiuntivi.FlagEsenteIva,
                FlagPivaNonDisponibile = anagraficaDatiAggiuntivi.FlagPivaNonDisponibile
            }).OrderByDescending(x => x.IDAnagraficaDatiAggiuntivi).FirstOrDefault();

            return new AnagraficaExtended
            {
                Anagrafica = anagraficaBasic,
                DatiAggiuntivi = anagraficaDetails
            };
        }

        public AnagraficaExtended GetAnagraficaExtendedByCodiceFiscale(string codiceFiscale, string stato)
        {
            var anagraficaBasic = technorail.ArubaTechnorailContext.USP_NewArch_GetAnagraficaByCodiceFiscale(codiceFiscale, stato).Select(anagrafica => new Anagrafica
            {
                Abi = anagrafica.Abi,
                Cab = anagrafica.Cab,
                Cap = anagrafica.Cap,
                Cell = anagrafica.Cell,
                CodCliente = anagrafica.CodCliente.HasValue ? (int?)Convert.ToInt32(anagrafica.CodCliente.Value) : null,
                CodClienteDominiAruba = anagrafica.CodClienteDominiAruba,
                CodFisPi = anagrafica.CodFisPi,
                CodiceAnagrafico = anagrafica.CodiceAnagrafico,
                CodiceFiscale = anagrafica.CodiceFiscale,
                CodicePasspartout = anagrafica.CodicePasspartout,
                CognomeRs = anagrafica.CognomeRs,
                Comune = anagrafica.Comune,
                ContoCorrente = anagrafica.ContoCorrente,
                Email = anagrafica.Email,
                Fax = anagrafica.Fax,
                FlagAzPr = anagrafica.FlagAzPr,
                FlagRivenditore = anagrafica.FlagRivenditore,
                IDAnagrafica = anagrafica.IDAnagrafica,
                IDTipoUtenteAnagrafica = anagrafica.IDTipoUtenteAnagrafica,
                Importato = anagrafica.Importato.HasValue ? (int?)Convert.ToInt32(anagrafica.Importato.Value) : null,
                Indirizzo = anagrafica.Indirizzo,
                Nome = anagrafica.Nome,
                NomeBanca = anagrafica.NomeBanca,
                Note = anagrafica.Note,
                NumeroDocumento = anagrafica.NumeroDocumento,
                PartitaIva = anagrafica.PartitaIva,
                Password = anagrafica.Password,
                PasswordDominiAruba = anagrafica.PasswordDominiAruba,
                Provincia = anagrafica.Pr,
                Realm = anagrafica.Realm,
                Stato = anagrafica.Stato,
                Telefono = anagrafica.Tel,
                TipoDocumento = anagrafica.TipoDocumento,
                UserName = anagrafica.UserName,
                UserPass = anagrafica.UserPass,
            }).SingleOrDefault();

            if (anagraficaBasic == null)
            {
                return null;
            }

            var anagraficaDetails = technorail.ArubaTechnorailContext.USP_Anagrafica_GetAnagraficaDatiAggiuntiviByIDAnagrafica(anagraficaBasic.IDAnagrafica).Select(anagraficaDatiAggiuntivi => new AnagraficaDatiAggiuntivi
            {
                Cognome = anagraficaDatiAggiuntivi.Cognome,
                ComuneNascita = anagraficaDatiAggiuntivi.ComuneNascita,
                DataNascita = anagraficaDatiAggiuntivi.DataNascita,
                DataRilascioDocumento = anagraficaDatiAggiuntivi.DataRilascioDocumento,
                Email = anagraficaDatiAggiuntivi.Email,
                EmailCertificata = anagraficaDatiAggiuntivi.EmailCertificata,
                EnteRilascioDocumento = anagraficaDatiAggiuntivi.EnteRilascioDocumento,
                Facebook = anagraficaDatiAggiuntivi.Facebook,
                IDAnagrafica = anagraficaDatiAggiuntivi.IDAnagrafica,
                IDAnagraficaDatiAggiuntivi = anagraficaDatiAggiuntivi.IDAnagraficaDatiAggiuntivi,
                IDAnagraficaDocumenti = anagraficaDatiAggiuntivi.IDAnagraficaDocumenti,
                NumeroDocumento = anagraficaDatiAggiuntivi.NumeroDocumento,
                ProvinciaNascita = anagraficaDatiAggiuntivi.ProvinciaNascita,
                Sesso = !String.IsNullOrWhiteSpace(anagraficaDatiAggiuntivi.Sesso) ? (char?)anagraficaDatiAggiuntivi.Sesso[0] : null,
                Skype = anagraficaDatiAggiuntivi.Skype,
                StatoNascita = anagraficaDatiAggiuntivi.StatoNascita,
                Twitter = anagraficaDatiAggiuntivi.Twitter,
                CommLanguage = anagraficaDatiAggiuntivi.CommLanguage
            }).SingleOrDefault();

            return new AnagraficaExtended
            {
                Anagrafica = anagraficaBasic,
                DatiAggiuntivi = anagraficaDetails
            };
        }

        public AnagraficaExtended GetAnagraficaExtendedByPartitaIva(string partitaIva, string stato = null)
        {
            var anagraficaBasic = technorail.ArubaTechnorailContext.USP_NewArch_GetAnagraficaByPartitaIva(partitaIva, stato).Select(anagrafica => new Anagrafica
            {
                Abi = anagrafica.Abi,
                Cab = anagrafica.Cab,
                Cap = anagrafica.Cap,
                Cell = anagrafica.Cell,
                CodCliente = anagrafica.CodCliente.HasValue ? (int?)Convert.ToInt32(anagrafica.CodCliente.Value) : null,
                CodClienteDominiAruba = anagrafica.CodClienteDominiAruba,
                CodFisPi = anagrafica.CodFisPi,
                CodiceAnagrafico = anagrafica.CodiceAnagrafico,
                CodiceFiscale = anagrafica.CodiceFiscale,
                CodicePasspartout = anagrafica.CodicePasspartout,
                CognomeRs = anagrafica.CognomeRs,
                Comune = anagrafica.Comune,
                ContoCorrente = anagrafica.ContoCorrente,
                Email = anagrafica.Email,
                Fax = anagrafica.Fax,
                FlagAzPr = anagrafica.FlagAzPr,
                FlagRivenditore = anagrafica.FlagRivenditore,
                IDAnagrafica = anagrafica.IDAnagrafica,
                IDTipoUtenteAnagrafica = anagrafica.IDTipoUtenteAnagrafica,
                Importato = anagrafica.Importato.HasValue ? (int?)Convert.ToInt32(anagrafica.Importato.Value) : null,
                Indirizzo = anagrafica.Indirizzo,
                Nome = anagrafica.Nome,
                NomeBanca = anagrafica.NomeBanca,
                Note = anagrafica.Note,
                NumeroDocumento = anagrafica.NumeroDocumento,
                PartitaIva = anagrafica.PartitaIva,
                Password = anagrafica.Password,
                PasswordDominiAruba = anagrafica.PasswordDominiAruba,
                Provincia = anagrafica.Pr,
                Realm = anagrafica.Realm,
                Stato = anagrafica.Stato,
                Telefono = anagrafica.Tel,
                TipoDocumento = anagrafica.TipoDocumento,
                UserName = anagrafica.UserName,
                UserPass = anagrafica.UserPass,
            }).SingleOrDefault();

            if (anagraficaBasic == null)
            {
                return null;
            }

            var anagraficaDetails = technorail.ArubaTechnorailContext.USP_Anagrafica_GetAnagraficaDatiAggiuntiviByIDAnagrafica(anagraficaBasic.IDAnagrafica).Select(anagraficaDatiAggiuntivi => new AnagraficaDatiAggiuntivi
            {
                Cognome = anagraficaDatiAggiuntivi.Cognome,
                ComuneNascita = anagraficaDatiAggiuntivi.ComuneNascita,
                DataNascita = anagraficaDatiAggiuntivi.DataNascita,
                DataRilascioDocumento = anagraficaDatiAggiuntivi.DataRilascioDocumento,
                Email = anagraficaDatiAggiuntivi.Email,
                EmailCertificata = anagraficaDatiAggiuntivi.EmailCertificata,
                EnteRilascioDocumento = anagraficaDatiAggiuntivi.EnteRilascioDocumento,
                Facebook = anagraficaDatiAggiuntivi.Facebook,
                IDAnagrafica = anagraficaDatiAggiuntivi.IDAnagrafica,
                IDAnagraficaDatiAggiuntivi = anagraficaDatiAggiuntivi.IDAnagraficaDatiAggiuntivi,
                IDAnagraficaDocumenti = anagraficaDatiAggiuntivi.IDAnagraficaDocumenti,
                NumeroDocumento = anagraficaDatiAggiuntivi.NumeroDocumento,
                ProvinciaNascita = anagraficaDatiAggiuntivi.ProvinciaNascita,
                Sesso = !String.IsNullOrWhiteSpace(anagraficaDatiAggiuntivi.Sesso) ? (char?)anagraficaDatiAggiuntivi.Sesso[0] : null,
                Skype = anagraficaDatiAggiuntivi.Skype,
                StatoNascita = anagraficaDatiAggiuntivi.StatoNascita,
                Twitter = anagraficaDatiAggiuntivi.Twitter,
                CommLanguage = anagraficaDatiAggiuntivi.CommLanguage
            }).SingleOrDefault();

            return new AnagraficaExtended
            {
                Anagrafica = anagraficaBasic,
                DatiAggiuntivi = anagraficaDetails
            };
        }

        public AnagraficaExtended GetLegalRepresentativeAnagraficaExtendedByCompanyIDAnagrafica(int IDAnagrafica)
        {
            var anagraficaBasic = technorail.ArubaTechnorailContext.USP_Anagrafica_GetAnagraficaLegalRepresentativeByIDAnagrafica(IDAnagrafica).Select(anagrafica => new Anagrafica
            {
                Abi = anagrafica.Abi,
                Cab = anagrafica.Cab,
                Cap = anagrafica.Cap,
                Cell = anagrafica.Cell,
                CodCliente = anagrafica.CodCliente.HasValue ? (int?)Convert.ToInt32(anagrafica.CodCliente.Value) : null,
                CodClienteDominiAruba = anagrafica.CodClienteDominiAruba,
                CodFisPi = anagrafica.CodFisPi,
                CodiceAnagrafico = anagrafica.CodiceAnagrafico,
                CodiceFiscale = anagrafica.CodiceFiscale,
                CodicePasspartout = anagrafica.CodicePasspartout,
                CognomeRs = anagrafica.CognomeRs,
                Comune = anagrafica.Comune,
                ContoCorrente = anagrafica.ContoCorrente,
                Email = anagrafica.Email,
                Fax = anagrafica.Fax,
                FlagAzPr = anagrafica.FlagAzPr,
                FlagRivenditore = anagrafica.FlagRivenditore,
                IDAnagrafica = anagrafica.IDAnagrafica,
                IDTipoUtenteAnagrafica = anagrafica.IDTipoUtenteAnagrafica,
                Importato = anagrafica.Importato.HasValue ? (int?)Convert.ToInt32(anagrafica.Importato.Value) : null,
                Indirizzo = anagrafica.Indirizzo,
                Nome = anagrafica.Nome,
                NomeBanca = anagrafica.NomeBanca,
                Note = anagrafica.Note,
                NumeroDocumento = anagrafica.NumeroDocumento,
                PartitaIva = anagrafica.PartitaIva,
                Password = anagrafica.Password,
                PasswordDominiAruba = anagrafica.PasswordDominiAruba,
                Provincia = anagrafica.Pr,
                Realm = anagrafica.Realm,
                Stato = anagrafica.Stato,
                Telefono = anagrafica.Tel,
                TipoDocumento = anagrafica.TipoDocumento,
                UserName = anagrafica.UserName,
                UserPass = anagrafica.UserPass
            }).SingleOrDefault();

            if (anagraficaBasic == null)
            {
                return null;
            }

            var anagraficaDetails = technorail.ArubaTechnorailContext.USP_Anagrafica_GetAnagraficaDatiAggiuntiviLegalRepresentativeByIDAnagrafica(IDAnagrafica).Select(anagraficaDatiAggiuntivi => new AnagraficaDatiAggiuntivi
            {
                Cognome = anagraficaDatiAggiuntivi.Cognome,
                ComuneNascita = anagraficaDatiAggiuntivi.ComuneNascita,
                DataNascita = anagraficaDatiAggiuntivi.DataNascita,
                DataRilascioDocumento = anagraficaDatiAggiuntivi.DataRilascioDocumento,
                Email = anagraficaDatiAggiuntivi.Email,
                EmailCertificata = anagraficaDatiAggiuntivi.EmailCertificata,
                EnteRilascioDocumento = anagraficaDatiAggiuntivi.EnteRilascioDocumento,
                Facebook = anagraficaDatiAggiuntivi.Facebook,
                IDAnagrafica = anagraficaDatiAggiuntivi.IDAnagrafica,
                IDAnagraficaDatiAggiuntivi = anagraficaDatiAggiuntivi.IDAnagraficaDatiAggiuntivi,
                IDAnagraficaDocumenti = anagraficaDatiAggiuntivi.IDAnagraficaDocumenti,
                NumeroDocumento = anagraficaDatiAggiuntivi.NumeroDocumento,
                ProvinciaNascita = anagraficaDatiAggiuntivi.ProvinciaNascita,
                Sesso = !String.IsNullOrWhiteSpace(anagraficaDatiAggiuntivi.Sesso) ? (char?)anagraficaDatiAggiuntivi.Sesso[0] : null,
                Skype = anagraficaDatiAggiuntivi.Skype,
                StatoNascita = anagraficaDatiAggiuntivi.StatoNascita,
                Twitter = anagraficaDatiAggiuntivi.Twitter
            }).SingleOrDefault();

            return new AnagraficaExtended
            {
                Anagrafica = anagraficaBasic,
                DatiAggiuntivi = anagraficaDetails
            };
        }

        public CustomerInfo GetCustomerOldArchByFiscalCode(string fiscalCode, string companyCode, string stato)
        {
            if (string.IsNullOrWhiteSpace(fiscalCode))
                throw new ArgumentException("Invalid fiscal code.");

            if (companyCode == null)
                companyCode = UserContext.CompanyCode;

            var responseDatiAnagrafica = GetAnagraficaExtendedByCodiceFiscale(fiscalCode, stato);

            if (responseDatiAnagrafica == null)
                return null;

            var customerInfo = new CustomerInfo()
            {
                CompanyCode = companyCode,
                CustomerCode = responseDatiAnagrafica.Anagrafica.IDAnagrafica.ToString(),
                Usernames = new List<string>() { }
            };

            MapAnagraficaExtendedToCustomerInfo(responseDatiAnagrafica, customerInfo);

            if (customerInfo.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Company_Business)
            {
                var legalRepresentativeResponse = GetLegalRepresentativeAnagraficaExtendedByCompanyIDAnagrafica(responseDatiAnagrafica.Anagrafica.IDAnagrafica);

                if (legalRepresentativeResponse != null)
                {
                    customerInfo.LegaleRepresentative =
                        MapAnagraficaExtendedToCustomerInfoContactData(legalRepresentativeResponse);
                }
            }

            return customerInfo;
        }

        public CustomerInfo GetCustomerOldArchByVatNumber(string vatNumber, string companyCode, string countryCode = null)
        {
            if (string.IsNullOrWhiteSpace(vatNumber))
                throw new ArgumentException("Invalid vatNumber.");

            if (companyCode == null)
                companyCode = UserContext.CompanyCode;

            var responseDatiAnagrafica = GetAnagraficaExtendedByPartitaIva(vatNumber, countryCode);

            if (responseDatiAnagrafica == null)
                return null;

            var customerInfo = new CustomerInfo()
            {
                CompanyCode = companyCode,
                CustomerCode = responseDatiAnagrafica.Anagrafica.IDAnagrafica.ToString(),
                Usernames = new List<string>() { }
            };

            MapAnagraficaExtendedToCustomerInfo(responseDatiAnagrafica, customerInfo);

            if (customerInfo.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Company_Business)
            {
                var legalRepresentativeResponse = GetLegalRepresentativeAnagraficaExtendedByCompanyIDAnagrafica(responseDatiAnagrafica.Anagrafica.IDAnagrafica);

                if (legalRepresentativeResponse != null)
                {
                    customerInfo.LegaleRepresentative =
                        MapAnagraficaExtendedToCustomerInfoContactData(legalRepresentativeResponse);
                }
            }

            return customerInfo;
        }

        private CustomerInfo GetCustomerOldArch(string companyCode, string login, int? id, readModel.enums.InvoiceServiceType? serviceType = null)
        {
            if (id == 0)
                id = null;

            if (login == null && id == null)
                throw new ArgumentException("Specify at least one between login and id.");

            if (companyCode == null)
                companyCode = UserContext != null ? UserContext.CompanyCode : "ARUBA"; //TODO: Togliere IIF?

            int idAnag = 0;
            string actualLogin = null;

            if (login != null)
            {
                var idAnagrafica = technorail.ArubaTechnorailContext.USP_Anagrafica_GetIDAnagraficaByLogin(login).SingleOrDefault();
                if (!idAnagrafica.HasValue)
                    return null;

                idAnag = idAnagrafica.Value;
                actualLogin = login;
            }
            else
            {
                idAnag = id.Value;
            }

            var responseDatiAnagrafica = GetAnagraficaExtendedByIDAnagrafica(idAnag);
            if (responseDatiAnagrafica == null)
                return null;

            // Optional check if ID is specified
            // The problem is that for 1 anagrafica there are N logins, thus we need the real login
            if (id != null && responseDatiAnagrafica.Anagrafica.IDAnagrafica != id.Value)
                return null;

            var customerInfo = new CustomerInfo()
            {
                CompanyCode = companyCode,
                CustomerCode = responseDatiAnagrafica.Anagrafica.IDAnagrafica.ToString(),
                //Login = actualLogin,
                Usernames = new List<string>() { actualLogin },
                CommLanguage = responseDatiAnagrafica.DatiAggiuntivi != null ? responseDatiAnagrafica.DatiAggiuntivi.CommLanguage : null,
                IsVatFree = responseDatiAnagrafica.DatiAggiuntivi != null ? responseDatiAnagrafica.DatiAggiuntivi.FlagEsenteIva : null,
                IsVatNumberNotAvailable = responseDatiAnagrafica.DatiAggiuntivi != null ? responseDatiAnagrafica.DatiAggiuntivi.FlagPivaNonDisponibile : null,
            };

            MapAnagraficaExtendedToCustomerInfo(responseDatiAnagrafica, customerInfo);

            if (customerInfo.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Company_Business)
            {
                var legalRepresentativeResponse = GetLegalRepresentativeAnagraficaExtendedByCompanyIDAnagrafica(responseDatiAnagrafica.Anagrafica.IDAnagrafica);

                if (legalRepresentativeResponse != null)
                {
                    customerInfo.LegaleRepresentative =
                        MapAnagraficaExtendedToCustomerInfoContactData(legalRepresentativeResponse);
                }
            }

            if (serviceType.HasValue)
            {
                //Get Invoice data
                var invoiceReadModelInterface = new INVOICE_ReadModelInterface(UserContext);
                var invoiceData = invoiceReadModelInterface.GetMainInvoicingData(login, UserContext.CompanyID, serviceType.Value, null, true);
                customerInfo.InvoiceData = MapInvoiceDataToCustomerInfoContactData(invoiceData);
            }

            return customerInfo;
        }

        public GetCustomersResult GetCustomers(bool countOnly, string sortBy, string sortMode, int? currentPage, int? pageSize,
            int? customerTypeID = null,
            string companyCode = null, string brandCode = null, string userName = null,
            DateTime? registerDateMin = null, DateTime? registerDateMax = null,
            string firstName = null, string lastName = null, string businessName = null,
            string fiscalCode = null, string vatNumber = null,
            string countryCode = null, string provinceCode = null, string cityCode = null, string cityName = null,
            string streetAddress = null, string zipCode = null,
            string phoneNumber = null, string mobilePhoneNumber = null, string email = null,
            string priceListCode = null, string customerCode = null, bool? onlyActive = null)
        {
            var result = new GetCustomersResult();
            var totRec = new ObjectParameter("TotRec", typeof(int));

            var listBase = dalCommSys.Context.GetCustomers(countOnly, customerTypeID,
                                            companyCode, brandCode, userName,
                                            registerDateMin, registerDateMax,
                                            firstName, lastName, businessName,
                                            fiscalCode, vatNumber,
                                            countryCode, provinceCode, cityCode, cityName,
                                            streetAddress, zipCode,
                                            phoneNumber, mobilePhoneNumber, email,
                                            sortBy, sortMode, currentPage, pageSize,
                                            priceListCode, customerCode, onlyActive, totRec).ToList();

            if (listBase != null && listBase.Any())
            {
                result.CurrentPage = currentPage;
                result.TotRec = (int)totRec.Value;
                result.Customers = listBase.Select(cust => new CustomerResult()
                {
                    BrandCode = cust.BrandCode,
                    BrandName = cust.BrandName,
                    CompanyCode = cust.CompanyCode,
                    CompanyName = cust.CompanyName, //GetCompanyById(cust.CompanyId).Name,
                    CustomerBusinessName = cust.BusinessName,
                    CustomerFirstName = cust.FirstName,
                    //CustomerID = cust.CustomerId,
                    CustomerCode = cust.CustomerCode,
                    CustomerLastName = cust.LastName,
                    SubjectLegalTypeID = (SubjectLegalType)cust.CustomerTypeID,
                    Email = cust.Email,
                    FaxNumber = PhoneNumber.GetPhoneNumberFromString(cust.FaxNumber),
                    FiscalCode = cust.FiscalCode,
                    MobilePhoneNumber = PhoneNumber.GetPhoneNumberFromString(cust.MobilePhoneNumber),
                    PhoneNumber = PhoneNumber.GetPhoneNumberFromString(cust.PhoneNumber),
                    SecondaryEmail = cust.SecondaryEmail,
                    UserName = cust.UserName,
                    VatNumber1 = cust.VatNumber1,
                    VatNumber2 = cust.VatNumber2,
                    HasDefaultPriceList = cust.HasDefaultPriceList ?? false,
                    PriceListCode = cust.PriceListCode,
                    PriceListName = cust.PriceListName,
                    IsCloudRetailer = false
                }).ToList();
            }
            else
            {
                result.CurrentPage = currentPage;
                result.TotRec = 0;
            }

            return result;
        }

        public IEnumerable<string> SearchCustomers(string email, string fiscalCode, string vatNumber)
        {
            var result = new List<string>();
            result = dalCommSys.Context.SearchCustomers(fiscalCode, vatNumber, email).ToList();
            return result;
        }

        #region internals

        public static int? GetSubjectLegalTypeID(Anagrafica anagrafica, AnagraficaDatiAggiuntivi datiAgg)
        {
            var cognomedatiAgg = "";
            bool? flagPivaNonDisponibile = null;

            if (datiAgg != null)
            {
                cognomedatiAgg = datiAgg.Cognome;
                flagPivaNonDisponibile = datiAgg.FlagPivaNonDisponibile;
            }

            if (anagrafica.IDTipoUtenteAnagrafica.HasValue)
            {
                return anagrafica.IDTipoUtenteAnagrafica.Value;
            }
            SubjectLegalType? customerTypeID;
            if (anagrafica.Stato != null && anagrafica.Stato.ToUpperInvariant() == "IT")
            {
                if (String.IsNullOrWhiteSpace(anagrafica.PartitaIva) && flagPivaNonDisponibile != true)
                {
                    customerTypeID = SubjectLegalType.Individual;
                }
                else if (!String.IsNullOrWhiteSpace(anagrafica.Nome) &&       //Nome
                         !String.IsNullOrWhiteSpace(cognomedatiAgg) &&        //Cognome
                         !String.IsNullOrWhiteSpace(anagrafica.CognomeRs))    //Ragione sociale
                {
                    customerTypeID = SubjectLegalType.IndividualBusiness;
                }
                else if (!String.IsNullOrWhiteSpace(anagrafica.Nome) &&       //Nome
                          String.IsNullOrWhiteSpace(cognomedatiAgg) &&        //questo campo deve essere Nullo
                         !String.IsNullOrWhiteSpace(anagrafica.CognomeRs))    //Cognome
                {
                    customerTypeID = SubjectLegalType.Freelance;
                }
                else if (String.IsNullOrWhiteSpace(anagrafica.Nome) &&       //Nome nullo
                          String.IsNullOrWhiteSpace(cognomedatiAgg) &&        //questo campo deve essere Nullo
                         !String.IsNullOrWhiteSpace(anagrafica.CognomeRs) &&   //Cognome
                         !String.IsNullOrWhiteSpace(anagrafica.CodiceFiscale) && // CF
                         anagrafica.CodiceFiscale.Length == 16) // CF di 16
                {
                    customerTypeID = SubjectLegalType.IndividualBusiness;
                }
                else
                {
                    // Cannot determine the type
                    customerTypeID = SubjectLegalType.Company_Business;
                }
            }
            else
            {
                if (String.IsNullOrWhiteSpace(anagrafica.PartitaIva) && flagPivaNonDisponibile != true)
                {
                    customerTypeID = SubjectLegalType.Individual;
                }
                else if (!String.IsNullOrWhiteSpace(anagrafica.CodiceFiscale))
                {
                    customerTypeID = SubjectLegalType.Freelance;
                }
                else
                {
                    customerTypeID = SubjectLegalType.Company_Business;
                }
            }
            return (int?)customerTypeID;
        }

        /// <summary>
        /// Get the first 6 characters of the fiscal code
        /// </summary>
        /// <param name="name"></param>
        /// <param name="surname"></param>
        /// <returns></returns>
        public static string GetNameSurnameFiscalCodePart(string name, string surname)
        {
            string strVocali = "";
            string strConsonanti = "";
            string strCodFis = "";

            // RICAVO IL COGNOME (123)
            foreach (char c in surname.ToUpper().ToCharArray())
            {
                if (("AEIOU").IndexOf(c) != -1)
                    strVocali += c.ToString();
                else if (("BCDFGHJKLMNPQRSTVWXYZ").IndexOf(c) != -1)
                    strConsonanti += c.ToString();
            }

            if (strConsonanti.Length < 3)
            {
                if (strVocali.Length < 3)
                {
                    while (strVocali.Length < 3)
                    { strVocali += "X"; }
                }
                strConsonanti += strVocali.Substring(0, 3 - strConsonanti.Length);
            }

            if (strConsonanti.Length < 3)
                strConsonanti += ("XXX").Substring(0, 3 - strConsonanti.Length);

            strCodFis = strConsonanti.Substring(0, 3);

            //
            // RICAVO IL NOME (456)
            //
            strVocali = "";
            strConsonanti = "";
            foreach (char c in name.ToUpper().ToCharArray())
            {
                if (("AEIOU").IndexOf(c) != -1)
                    strVocali += c.ToString();
                else if (("BCDFGHJKLMNPQRSTVWXYZ").IndexOf(c) != -1)
                    strConsonanti += c.ToString();
            }

            if (strConsonanti.Length >= 4)
                strConsonanti = strConsonanti.Substring(0, 1) + strConsonanti.Substring(2, 2);
            else if (strConsonanti.Length == 3)
            {
                //strConsonanti = strConsonanti;
            }
            else if (strConsonanti.Length < 3)
            {
                //                                 ""     +    IO
                //strConsonanti = ((string)(strConsonanti + strVocali)).Substring(0, 3);
                //if (strConsonanti.Length < 3)
                //    strConsonanti = ((string)(strConsonanti + "XXX")).Substring(0, 3);

                strConsonanti = ((string)(strConsonanti + strVocali));
                if (strConsonanti.Length < 3)
                {
                    strConsonanti = ((string)(strConsonanti + "XXX")).Substring(0, 3);
                }
                else
                {
                    strConsonanti = ((string)(strConsonanti + strVocali)).Substring(0, 3);
                }
            }

            strCodFis += strConsonanti.Substring(0, 3);

            return strCodFis;
        }

        public Aruba.Business.ReadModel.PhoneNumber ParsePhoneNumber(string phoneNumber, List<string> phonePrefixes, string phonePrefixFromCountryCode = null)
        {
            if (string.IsNullOrEmpty(phoneNumber))
                return null;

            var result = new Aruba.Business.ReadModel.PhoneNumber { Number = phoneNumber };

            if (phonePrefixes == null) return result;

            if (!string.IsNullOrWhiteSpace(phonePrefixFromCountryCode) && phoneNumber.StartsWith(phonePrefixFromCountryCode))
            {
                result.Prefix = phonePrefixFromCountryCode;
                result.Number = phoneNumber.Remove(0, phonePrefixFromCountryCode.Length);
                return result;
            }

            foreach (string phonePrefix in phonePrefixes)
            {
                if (string.IsNullOrWhiteSpace(phonePrefix))
                    continue;

                if (phoneNumber.StartsWith(phonePrefix))
                {
                    result.Prefix = phonePrefix;
                    result.Number = phoneNumber.Remove(0, phonePrefix.Length);
                    break;
                }
            }

            return result;
        }

        public CustomerInfoContactData MapAnagraficaExtendedToCustomerInfoContactData(AnagraficaExtended anagraficaExtended)
        {
            var anagrafica = anagraficaExtended.Anagrafica;
            var datiAggiuntivi = anagraficaExtended.DatiAggiuntivi;
            List<string> phonePrefixes = GetPhonePrefixes();
            string province = null;
            string provinceCode = null;
            string city = null;
            string cityCode = null;
            var countryCode = anagrafica.Stato != null
                ? anagrafica.Stato.ToUpperInvariant()
                : String.Empty;
            var isItalian = countryCode == "IT" || countryCode == "ITALY" || countryCode == "ITALIA";
            string phonePrefix = GetPrefixForIsoCode(countryCode);
            if (isItalian && !String.IsNullOrEmpty(anagrafica.Stato) && IsAnyCountry(anagrafica.Stato))
            {
                province = anagrafica.Provincia;

                if (!String.IsNullOrEmpty(province))
                {
                    provinceCode = province.ToUpperInvariant();

                    if (IsProvinceMappedWithCountry(province, anagrafica.Stato))
                    {
                        city = anagrafica.Comune;

                        if (!String.IsNullOrEmpty(city))
                        {
                            var foundCity = GetCityByName(city);
                            if (foundCity != null)
                            {
                                cityCode = foundCity.Code;
                            }
                        }
                    }
                }
            }
            else if (!isItalian)
            {
                provinceCode = anagrafica.Stato;
                city = anagrafica.Comune;
            }

            var customerInfoContactData = new CustomerInfoContactData();
            customerInfoContactData.Email = anagrafica.Email;
            //Gender  = ...
            customerInfoContactData.StreetAddress = anagrafica.Indirizzo;
            //StreetNumber  = ...
            customerInfoContactData.ZipCode = anagrafica.Cap;
            customerInfoContactData.City = city;
            customerInfoContactData.CityCode = cityCode;
            //CityID  = ...
            //CountryID  = ...
            customerInfoContactData.CountryCode = anagrafica.Stato;
            customerInfoContactData.PhoneNumber = ParsePhoneNumber(anagrafica.Telefono, phonePrefixes, phonePrefix);
            customerInfoContactData.MobilePhoneNumber = ParsePhoneNumber(anagrafica.Cell, phonePrefixes, phonePrefix);
            customerInfoContactData.FaxNumber = ParsePhoneNumber(anagrafica.Fax, phonePrefixes, phonePrefix);
            customerInfoContactData.FiscalCode = anagrafica.CodiceFiscale;
            customerInfoContactData.VatNumber1 = anagrafica.PartitaIva;
            //VatNumber2  = ...
            //BirthCityID  = ...
            customerInfoContactData.Province = province;
            customerInfoContactData.ProvinceCode = provinceCode;
            customerInfoContactData.IdentificationDocumentNumber = anagrafica.NumeroDocumento;
            //BirthCountryID  = ...
            customerInfoContactData.ClientCode = anagrafica.CodCliente;
            customerInfoContactData.ClientCodeArubaDomains = anagrafica.CodClienteDominiAruba;
            customerInfoContactData.AnagraphicCode = anagrafica.CodiceAnagrafico.ToString();
            customerInfoContactData.PassPartoutCode = anagrafica.CodicePasspartout;
            customerInfoContactData.FlagReseller = anagrafica.FlagRivenditore;
            customerInfoContactData.Imported = anagrafica.Importato;

            var lstNotes = new List<CustomerInfoNote>();
            lstNotes.Add(new CustomerInfoNote()
            {
                Date = DateTime.MinValue,
                Text = anagrafica.Note
            });

            customerInfoContactData.Notes = lstNotes;

            customerInfoContactData.FirstName = null;
            customerInfoContactData.LastName = null;
            customerInfoContactData.BusinessName = null;

            if (datiAggiuntivi != null)
            {
                string birthProvince = null;
                string birthProvinceCode = null;
                string birthCity = null;
                string birthCityCode = null;
                if (isItalian && !String.IsNullOrEmpty(datiAggiuntivi.StatoNascita) && IsAnyCountry(datiAggiuntivi.StatoNascita))
                {
                    birthProvince = datiAggiuntivi.ProvinciaNascita;

                    if (!String.IsNullOrEmpty(birthProvince))
                    {
                        birthProvinceCode = birthProvince.ToUpperInvariant();

                        if (IsProvinceMappedWithCountry(birthProvince, datiAggiuntivi.StatoNascita))
                        {
                            birthCity = datiAggiuntivi.ComuneNascita;

                            if (!String.IsNullOrEmpty(birthCity))
                            {
                                var foundCity = GetCityByName(birthCity);
                                if (foundCity != null)
                                {
                                    birthCityCode = foundCity.Code;
                                }
                            }
                        }
                    }
                }
                else if (!isItalian)
                {
                    birthProvinceCode = datiAggiuntivi.StatoNascita;
                    birthCity = datiAggiuntivi.ComuneNascita;
                }
                customerInfoContactData.SecondaryEmail = datiAggiuntivi.Email;
                customerInfoContactData.BirthDate = datiAggiuntivi.DataNascita;
                customerInfoContactData.BirthCity = birthCity;
                customerInfoContactData.BirthCityCode = birthCityCode;
                customerInfoContactData.IdentificationDocumentValidFromDate = datiAggiuntivi.DataRilascioDocumento;
                customerInfoContactData.CertifiedEmail = datiAggiuntivi.EmailCertificata;
                customerInfoContactData.IdentificationDocumentCertificationAuthority = datiAggiuntivi.EnteRilascioDocumento;
                customerInfoContactData.DocumentTypeID = datiAggiuntivi.IDAnagraficaDocumenti;
                customerInfoContactData.IdentificationDocumentNumber = datiAggiuntivi.NumeroDocumento;
                customerInfoContactData.BirthProvince = birthProvince;
                customerInfoContactData.BirthProvinceCode = birthProvinceCode;
                customerInfoContactData.BirthCountryCode = datiAggiuntivi.StatoNascita;
                customerInfoContactData.Gender = datiAggiuntivi.Sesso;
                customerInfoContactData.Facebook = datiAggiuntivi.Facebook;
                customerInfoContactData.Skype = datiAggiuntivi.Skype;
                customerInfoContactData.Twitter = datiAggiuntivi.Twitter;
            }

            customerInfoContactData.SubjectLegalTypeID = GetSubjectLegalTypeID(anagraficaExtended.Anagrafica, anagraficaExtended.DatiAggiuntivi);

            if (customerInfoContactData.SubjectLegalTypeID == (int)SubjectLegalType.Freelance || customerInfoContactData.SubjectLegalTypeID == (int)SubjectLegalType.Individual)
            {
                customerInfoContactData.FirstName = anagrafica.Nome;
                customerInfoContactData.LastName = anagrafica.CognomeRs;
            }
            else
            {
                customerInfoContactData.BusinessName = anagrafica.CognomeRs;
                if (customerInfoContactData.SubjectLegalTypeID == (int)SubjectLegalType.IndividualBusiness)
                {
                    customerInfoContactData.FirstName = anagrafica.Nome;
                    if (datiAggiuntivi != null)
                    {
                        customerInfoContactData.LastName = datiAggiuntivi.Cognome;
                    }
                }
            }

            return customerInfoContactData;
        }

        public CustomerInfoContactData MapInvoiceDataToCustomerInfoContactData(InvoiceData invoiceData)
        {
            List<string> phonePrefixes = GetPhonePrefixes();

            string province = null;
            string provinceCode = null;
            string city = null;
            string cityCode = null;
            var countryCode = invoiceData.State != null
                ? invoiceData.State.ToUpperInvariant()
                : String.Empty;
            var isItalian = countryCode == "IT" || countryCode == "ITALY" || countryCode == "ITALIA";
            string phonePrefix = GetPrefixForIsoCode(countryCode);
            if (isItalian && !String.IsNullOrEmpty(invoiceData.State) && IsAnyCountry(invoiceData.State))
            {
                province = invoiceData.Province;

                if (!String.IsNullOrEmpty(province))
                {
                    provinceCode = province.ToUpperInvariant();

                    if (IsProvinceMappedWithCountry(province, invoiceData.State))
                    {
                        city = invoiceData.City;

                        if (!String.IsNullOrEmpty(city))
                        {
                            var foundCity = GetCityByName(city);
                            if (foundCity != null)
                            {
                                cityCode = foundCity.Code;
                            }
                        }
                    }
                }
            }
            else if (!isItalian)
            {
                provinceCode = invoiceData.State;
                city = invoiceData.City;
            }

            var customerInfoContactData = new CustomerInfoContactData();
            customerInfoContactData.Email = invoiceData.Email;
            customerInfoContactData.StreetAddress = string.Format("{0} {1}", invoiceData.Address, invoiceData.HouseNumber).Trim();
            customerInfoContactData.ZipCode = invoiceData.PostalCode;
            customerInfoContactData.City = city;
            customerInfoContactData.CityCode = cityCode;
            customerInfoContactData.CountryCode = invoiceData.State;
            customerInfoContactData.PhoneNumber = ParsePhoneNumber(invoiceData.Phone, phonePrefixes, phonePrefix);
            customerInfoContactData.MobilePhoneNumber = ParsePhoneNumber(invoiceData.Cell, phonePrefixes, phonePrefix);
            customerInfoContactData.FaxNumber = ParsePhoneNumber(invoiceData.Fax, phonePrefixes, phonePrefix);
            customerInfoContactData.FiscalCode = invoiceData.FiscalCode;
            customerInfoContactData.VatNumber1 = invoiceData.VATCode;
            customerInfoContactData.Province = province;
            customerInfoContactData.ProvinceCode = provinceCode;
            customerInfoContactData.FirstName = invoiceData.Firstname;
            customerInfoContactData.LastName = invoiceData.Surname;
            customerInfoContactData.BusinessName = invoiceData.BusinessName;
            customerInfoContactData.SubjectLegalTypeID = (int?)invoiceData.CustomerType;
            customerInfoContactData.InvoiceSDICode = invoiceData.SDICode;
            customerInfoContactData.InvoicePEC = invoiceData.InvoicePEC;

            return customerInfoContactData;
        }




        public void MapAnagraficaExtendedToCustomerInfo(AnagraficaExtended anagraficaExtended, CustomerInfo customerInfo)
        {
            customerInfo.ContactData = MapAnagraficaExtendedToCustomerInfoContactData(anagraficaExtended);
        }

        #endregion internals

        public List<CustomerPreference> GetCustomerPreferences(string customerCode)
        {
            return dalCommSys.Context.GetPreferences(customerCode).Select(r => new CustomerPreference()
            {
                CustomerCode = customerCode,
                Key = r.Key,
                Value = r.Value
            }).ToList();
        }

        public List<Brand> GetBrands(string companyCode)
        {
            return dalCommSys.Context.GetBrands(companyCode).Select(br => new Brand()
            {
                BrandCode = br.BrandCode,
                BrandName = br.BrandName,
                CompanyCode = br.CompanyCode,
                PriceListCode = br.PriceListCode
            }).ToList();
        }

        public bool IsCustomerExisting(int? customerType, string brandCode, string fiscalCode, string vatNumber, string isoCode, string customerCode)
        {
            var customerCounter = dalCommSys.Context.IsCustomerExisting((int?)customerType, brandCode, fiscalCode, vatNumber, isoCode, customerCode).FirstOrDefault();

            if (customerCounter > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public string GetCustomerCodeByLogin(string companyCode, string userName)
        {
            var customerCode = new ObjectParameter("CustomerCode", typeof(int?));
            dalCommSys.Context.GetCustomerCodeByLogin(companyCode, userName, customerCode);
            if (customerCode.Value == System.DBNull.Value)
            {
                return null;
            }
            return (string)customerCode.Value;
        }

        public CultureInfo GetCustomerCultureInfo(string customerCode)
        {
            string languageString = dalCommSys.Context.GetCustomerLanguage(customerCode).First();
            return new CultureInfo(languageString);
        }

        public string GetCustomerLanguage(string customerCode)
        {
            if (CompatibilityLevel == enCompatibilityLevel.NewArch)
            {
                return dalCommSys.Context.GetCustomerLanguage(customerCode).First();
            }
            else
            {
                var idAnagrafica = customerCode.ToIntNull();
                if (idAnagrafica == null)
                {
                    throw new Exception(String.Format("customerCode {0} not a valid integer", customerCode));
                }
                else
                {
                    var userInfo = technorail.ArubaTechnorailContext.USP_GetUserInfo_By_IdAnagrafica(idAnagrafica).FirstOrDefault();
                    if (userInfo != null)
                    {
                        return userInfo.Language;
                    }
                }
                return null;
            }
        }

        public int GetCustomerLanguageId(string customerCode)
        {
            string isoCode = GetCustomerLanguage(customerCode);
            if (isoCode == null || isoCode == String.Empty)
                throw new Exception(String.Format("Language {0} not found", isoCode));
            return GetLanguageId(isoCode);
        }

        public int GetBrandDefaultLanguageId(string brandCode)
        {
            return GetLanguageId(dalCommSys.Context.GetBrandDefaultLanguage(brandCode).First());
        }

        public int GetLanguageId(string isoCode)
        {
            if (string.IsNullOrWhiteSpace(isoCode))
                isoCode = "default";

            var res = dalNotification.Context.GetLanguageId(isoCode).FirstOrDefault();
            if (res != null)
                return res.GetValueOrDefault();
            else
                throw new Exception(String.Format("Language {0} not found", isoCode));
        }

        /// <summary>
        /// Return the languageId specified by <paramref name="isoCode"/> if it is available for the specified <paramref name="notificationTypeId"/>
        /// If, it is not available, return the languageId for the default language (if it is available for <paramref name="notificationTypeId"/>)
        /// </summary>
        /// <param name="isoCode"></param>
        /// <param name="notificationTypeId"></param>
        /// <returns></returns>
        public int GetLanguageIdByNotificationTypeId(string isoCode, int notificationTypeId)
        {
            if (string.IsNullOrWhiteSpace(isoCode))
                isoCode = "default";

            var res = dalNotification.Context.GetLanguageIdByNotificationTypeId(notificationTypeId, isoCode).FirstOrDefault();

            if (res != null)
                return res.GetValueOrDefault();
            else
                throw new Exception(String.Format("Language {0} not found for NotificationTypeId {1}", isoCode, notificationTypeId));
        }

        public CustomerSummaryResult GetCustomerSummary(string customerCode, string serviceTypes)
        {
            var objResult = new CustomerSummaryResult { CustomerCode = customerCode };
            var mainList = new List<ProductFamily>();
            List<ServiceTypes> serviceEnumList = serviceTypes
               .Split(',')
               .ToList()
               .ConvertAll(item =>
               {
                   return (ServiceTypes)Enum.Parse(typeof(ServiceTypes), item);
               });

            if (UserContext.Provider != AuthProviders.AuthProvider_Cloud && serviceEnumList.Any(item => item == ServiceTypes.CommercialContract))
            {
                //This gets all the contratcs for a customer grouped by category
                var customerContractCount = dalCommSys.Context.GetCustomerContractCount(customerCode).ToList();

                foreach (var contract in customerContractCount)
                {
                    var lstSubProductFamily = new List<ProductFamilyInfo>();

                    var objProductFamily = new ProductFamily
                    {
                        ProductFamilyCode = contract.ProductFamilyCode,
                        Name = contract.Name,
                        ContractsCount = contract.noOfContracts ?? 0
                    };

                    //now we need to get the contractElement count and the corr details of Productfamily
                    //for each contract
                    var customerContractElements = dalCommSys.Context.GetCustomerContractElements(customerCode, contract.MainCategoryID).ToList();

                    foreach (var customerContractElement in customerContractElements)
                    {
                        var objSubFamily = new ProductFamily
                        {
                            ProductFamilyCode = customerContractElement.ProductCode,
                            ContractElementCount = customerContractElement.ContractElementCount ?? 0,
                            Name = customerContractElement.Name
                        };
                        lstSubProductFamily.Add(objSubFamily);
                    }

                    objProductFamily.ProductFamilyDetails = lstSubProductFamily;
                    objProductFamily.ContractElementCount = customerContractElements.Sum(e => e.ContractElementCount ?? 0);
                    mainList.Add(objProductFamily);
                }
            }

            if (UserContext.Provider != AuthProviders.AuthProvider_Cloud && serviceEnumList.Any(item => item == ServiceTypes.MSOffice))
            {
                int? customerId = technorail.ArubaTechnorailContext.USP_Anagrafica_GetIDLoginByLogin(customerCode).SingleOrDefault();
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var statusesList = Enum.GetValues(typeof(ServiceStatuses))
                                        .Cast<ServiceStatuses>()
                                        .Where(serviceType =>
                                                serviceType == ServiceStatuses.Activating ||
                                                serviceType == ServiceStatuses.InApproval ||
                                                serviceType == ServiceStatuses.Active ||
                                                serviceType == ServiceStatuses.Suspending ||
                                                serviceType == ServiceStatuses.Suspended ||
                                                serviceType == ServiceStatuses.Deactivating ||
                                                serviceType == ServiceStatuses.ToBeActivated ||
                                                serviceType == ServiceStatuses.ToBeUpgraded ||
                                                serviceType == ServiceStatuses.ActivatingError)
                                        .Select(serviceType => (int)serviceType)
                                        .ToArray();
                var statusesIds = String.Join(",", statusesList);
                var licenses = dalDelivery.Context.GetOffice365ServiceByIdUser(customerId, statusesIds, null, null, null, null, totRec).ToList();
                var itemsCount = licenses.Count();
                var office365ForceShowed = licenses.Any();

                //Office FamilyCode
                var licensesGroup = new ProductFamily
                {
                    ProductFamilyCode = Consts.ProductFamilyCodes.Office365Code,
                    Name = Consts.ProductFamilyCodes.Office365Code,
                    ForcedShow = office365ForceShowed,
                    ContractsCount = 0,
                    ContractElementCount = itemsCount,
                    ProductFamilyDetails = new List<ProductFamilyInfo>()
                {
                    new ProductFamily
                    {
                        ProductFamilyCode = ServiceTypes.MSOffice.ToString(),
                        ContractElementCount = itemsCount,
                        Name = Consts.ProductFamilyCodes.OfficeProducts[ServiceTypes.MSOffice]
                    }
                }
                };

                mainList.Add(licensesGroup);
            }

            //technorail products
            mainList.AddRange(GetTechnorailProductContracts(customerCode, serviceTypes, serviceEnumList));

            objResult.ProductFamilies = mainList;
            return objResult;
        }

        private List<ProductFamily> GetTechnorailProductContracts(string customerCode, string enableServicesStr, List<ServiceTypes> enableServices)
        {
            var test = ConfigurationManager.AppSettings["CommContracts.AllowedNextRenewDays"];
            List<ProductFamily> productsList = new List<ProductFamily>();
            var nextRenewCloudInDays = Convert.ToInt32(ConfigurationManager.AppSettings["CommContracts.AllowedNextRenewDays"]);
            var productCode = UserContext.Provider == AuthProviders.AuthProvider_Cloud ? Consts.ProductFamilyCodes.CloudCode : null;
            var technorailCustomerSummary = technorail.ArubaTechnorailContext.USP_GetCustomerSummary(customerCode, nextRenewCloudInDays, enableServicesStr)
                .Select(item => new
                {
                    FamilyCode = (ServiceTypes)item.FamilyCode,
                    ContractElementCount = item.ContractElementCount
                })
                .ToList<dynamic>();

            ProductFamily productFamily = null;
            List<ServiceTypes> groupServices = null;
            if (UserContext.Provider != AuthProviders.AuthProvider_Cloud)
            {
                //DataCenter FamilyCode
                groupServices = new List<ServiceTypes>(new ServiceTypes[] { ServiceTypes.DedicatedServer, ServiceTypes.Housing, ServiceTypes.ServerGroup, ServiceTypes.CommercialContract });
                productFamily = GetRDNSProductFamily(enableServices, technorailCustomerSummary, groupServices, customerCode);

                if (productFamily != null)
                    productsList.Add(productFamily);

                //MyDataCenter FamilyCode
                groupServices = new List<ServiceTypes>(new ServiceTypes[] { ServiceTypes.Housing, ServiceTypes.MyDatacenterProject, ServiceTypes.MyDatacenterModule, ServiceTypes.MyDatacenterEnterpriseServer, ServiceTypes.CommercialContract });
                productFamily = GetProductFamily(enableServices, technorailCustomerSummary, groupServices, Consts.ProductFamilyCodes.MyDataCenterCode, Consts.ProductFamilyCodes.MyDataCenterCode, Consts.ProductFamilyCodes.MyDataCenterProducts);

                if (productFamily != null)
                    productsList.Add(productFamily);

                ////CommercialCode FamilyCode
                //groupServices = new List<ServiceTypes>(new ServiceTypes[] { ServiceTypes.CommercialContract});
                //productFamily = GetProductFamily(enableServices, technorailCustomerSummary, groupServices, Consts.ProductFamilyCodes.CommercialContractCode, Consts.ProductFamilyCodes.CommercialContractCode, Consts.ProductFamilyCodes.CommercialContracts);
                //if (productFamily != null)
                //    productsList.Add(productFamily);
            }
            //Cloud FamilyCode
            groupServices = new List<ServiceTypes>(new ServiceTypes[] { ServiceTypes.Cloud, ServiceTypes.FlexibleCommercialContract });
            productFamily = GetProductFamily(enableServices, technorailCustomerSummary, groupServices, Consts.ProductFamilyCodes.CloudCode, Consts.ProductFamilyCodes.CloudCode, Consts.ProductFamilyCodes.Clouds);
            if (productFamily != null)
                productsList.Add(productFamily);


            if (UserContext.Provider != AuthProviders.AuthProvider_Cloud)
            {
                //SMS FamilyCode
                groupServices = new List<ServiceTypes>(new ServiceTypes[] { ServiceTypes.Sms, ServiceTypes.SmsInActivation });
                productFamily = GetProductFamily(enableServices, technorailCustomerSummary, groupServices, Consts.ProductFamilyCodes.SmsProfileCode, Consts.ProductFamilyCodes.SmsProfileCode, Consts.ProductFamilyCodes.SmsProfiles);
                if (productFamily != null)
                    productsList.Add(productFamily);

                //Connectivity FamilyCode
                productFamily = GetConnectivityProductFamily(customerCode, technorailCustomerSummary, enableServices);
                if (productFamily != null)
                    productsList.Add(productFamily);
            }



            return productsList;
        }

        private ProductFamily GetConnectivityProductFamily(string customerCode, List<dynamic> technorailCustomerSummary, List<ServiceTypes> enableServices)
        {
            if (!enableServices.Contains(ServiceTypes.Fiber))
            {
                return null;
            }

            var fiberCount = 0;
            int? customerId = technorail.ArubaTechnorailContext.USP_Anagrafica_GetIDLoginByLogin(customerCode).SingleOrDefault();

            if (enableServices.Contains(ServiceTypes.Fiber))
            {
                var statusIds = string.Join(",",
                    Array.ConvertAll(Enum.GetValues(typeof(ConnectivityServiceStatus))
                                         .Cast<ConnectivityServiceStatus>()
                                         .Where(s => s != ConnectivityServiceStatus.Deactivated && s != ConnectivityServiceStatus.ActivationCancelled)
                                         .ToArray(), value => (int)value));

                var services = dalDelivery.Context.CustomerGetFiberServices(customerId, statusIds).ToList();
                fiberCount = services.Count();
            }

            var totalCount = fiberCount;

            var productFamilies = new List<ProductFamilyInfo>();

            if (fiberCount > 0)
            {
                productFamilies.Add(new ProductFamily
                {
                    ProductFamilyCode = Consts.ProductFamilyCodes.ConnectivityCode,
                    ContractElementCount = fiberCount,
                    Name = Consts.ProductFamilyCodes.ConnectivityCode
                });
            }

            return new ProductFamily
            {
                ProductFamilyCode = Consts.ProductFamilyCodes.ConnectivityCode,
                Name = Consts.ProductFamilyCodes.ConnectivityCode,
                ContractsCount = 0,
                ContractElementCount = totalCount,
                ProductFamilyDetails = productFamilies
            };
        }

        private ProductFamily GetProductFamily(List<ServiceTypes> visibleServiceList, List<dynamic> technorailCustomerSummary, List<ServiceTypes> serviceList,
            string productFamilyCode, string name, Dictionary<ServiceTypes, string> productsName)
        {
            ProductFamily technorailContract = null;
            if (visibleServiceList.Any(serviceType => serviceList.Contains(serviceType)))
            {
                var groupProducts = technorailCustomerSummary.Where(i => serviceList.Any(c => c == i.FamilyCode));
                technorailContract = new ProductFamily
                {
                    ProductFamilyCode = productFamilyCode,
                    Name = name,
                    ContractsCount = 0,
                    ContractElementCount = groupProducts.Sum(e => e.ContractElementCount ?? 0),
                    ProductFamilyDetails = new List<ProductFamilyInfo>()
                };

                foreach (var technorailProductSummary in groupProducts)
                {
                    if (visibleServiceList.Contains(technorailProductSummary.FamilyCode))
                    {
                        var objSubFamily = new ProductFamily
                        {
                            ProductFamilyCode = Enum.GetName(typeof(ServiceTypes), technorailProductSummary.FamilyCode),
                            ContractElementCount = technorailProductSummary.ContractElementCount ?? 0,
                            Name = productsName[(ServiceTypes)technorailProductSummary.FamilyCode]
                        };
                        technorailContract.ProductFamilyDetails.Add(objSubFamily);
                    }
                }
            }
            return technorailContract;
        }

        private ProductFamily GetRDNSProductFamily(List<ServiceTypes> enableServices, List<dynamic> technorailCustomerSummary, List<ServiceTypes> groupServices, string customerCode)
        {
            var productFamily = GetProductFamily(enableServices, technorailCustomerSummary, groupServices, Consts.ProductFamilyCodes.DataCenterCode, Consts.ProductFamilyCodes.DataCenterCode, Consts.ProductFamilyCodes.DataCenterProducts);

            if (productFamily == null)
                return null;

            var totRec = new ObjectParameter("TotRec", typeof(int));
            //rDNS FamilyCode
            var rdnsItems = technorail.ArubaTechnorailContext.USP_RDNS_GetIPAddresses(customerCode, null, null, null, null, null, null, null, totRec).ToList();
            var rdnsCount = (int)totRec.Value;
            var rdnsForcedShow = rdnsItems.Any();

            productFamily.ProductFamilyDetails.Add(new ProductFamily()
            {
                ContractsCount = 0,
                ContractElementCount = rdnsCount,
                Name = Consts.ProductFamilyCodes.DataCenterProducts[ServiceTypes.Rdns],
                ProductFamilyCode = ServiceTypes.Rdns.ToString(),
                ForcedShow = rdnsForcedShow
            });

            return productFamily;
        }

        public int GetCustomerIdByCode(string customerCode)
        {
            if (CompatibilityLevel == enCompatibilityLevel.OldArch)
                return customerCode.ToInt();
            return dalCommSys.Context.GetCustomerIdByCode(customerCode).FirstOrDefault().Value;
        }

        public int GetCompanyIdByCode(string companyCode)
        {
            return dalCommSys.Context.GetCompanyIDByCode(companyCode).FirstOrDefault().Value;
        }

        public string GetCompanyCodeById(int companyId)
        {
            return GetCompanyCodeById(companyId, false);
        }

        public string GetCompanyCodeById(int companyId, bool fromCache)
        {
            if (fromCache)
            {
                if (_companyCodes.ContainsKey(companyId))
                    return _companyCodes[companyId];
            }

            var companyCode = dalCommSys.Context.GetCompanyCodeById(companyId).FirstOrDefault();
            if (companyCode != null)
                _companyCodes.AddOrUpdate(companyId, companyCode, (key, oldValue) => companyCode);

            return companyCode;
        }



        public int? Get_CerberoCompanyId_By_CompanyCode(string companyCode)
        {
            return dalCommSys.Context.Get_CerberoCompanyId_By_CompanyCode(companyCode).SingleOrDefault();
        }

        public bool GetUserMailConsent(string userEmail)
        {
            var result = new ObjectParameter("Result", typeof(bool));
            technorail.ArubaTechnorailContext.USP_Anagrafica_HasEmailConsent(userEmail, result);

            return (bool)result.Value;
        }

        public BlacklistItemsResult GetBlacklistItems(int pageNum, int pageSize, string contains = null, int? itemTypeID = null, int? statusID = null, int? entryTypeID = null, string sortBy = null, string sortMode = null)
        {
            var totRec = new ObjectParameter("TotRec", typeof(int));

            var items = dalCommSys.Context.GetBlackListItems(contains, itemTypeID, statusID, entryTypeID, sortBy, sortMode, pageNum, pageSize, totRec)
                .Select(i => new BlacklistItem
                {
                    Item = i.Item,
                    ItemID = i.ItemID,
                    ItemTypeID = i.ItemTypeID,
                    CreatedOnUtc = i.CreatedOnUtc,
                    CreatedBy = i.CreatedBy,
                    Description = i.Description,
                    StatusID = i.StatusID,
                    EntryTypeID = i.EntryTypeID
                })
                .ToArray();

            return new BlacklistItemsResult
            {
                Items = items,
                PageNum = pageNum,
                TotalItems = (int)totRec.Value
            };
        }

        public IEnumerable<BlackListPhoneNumberInfo> GetBlackListPhoneNumberInfo(string phoneNumber)
        {
            var items = dalCommSys.Context.GetBlackListPhoneNumberInfo(phoneNumber)
                .Select(i => new BlackListPhoneNumberInfo
                {
                    IsoCode = i.IsoCode,
                    PhonePrefix = i.PhonePrefix,
                    PhoneNumber = i.PhoneNumber
                })
                .ToArray();

            return items;
        }

        public bool GetBlackListItemExist(string item, int itemTypeID)
        {
            return dalCommSys.Context.GetBlackListItemExist(item, itemTypeID).SingleOrDefault() ?? false;
        }

        public BlacklistCheckItemResult GetBlacklistCheckItem(string item, int itemTypeID)
        {
            return dalCommSys.Context.GetBlacklistCheckItem(item, itemTypeID)
                .Select(i => new BlacklistCheckItemResult
                {
                    Allowed = i.HasValue ? !i.Value : true
                })
                .SingleOrDefault();
        }
        public int? GetAnagraficaByIdAnagraficaHashed(string IdAnagraficaHashed)
        {
            return technorail.ArubaTechnorailContext.USP_GetIDAnagraficaByIDAnagraficaHashed(IdAnagraficaHashed).SingleOrDefault();
        }

        public BlacklistItem GetBlacklistItemByID(int itemID)
        {
            return dalCommSys.Context.GetBlackListItemByID(itemID)
                .Select(i => new BlacklistItem
                {
                    ItemID = i.ItemID,
                    Item = i.Item,
                    ItemTypeID = i.ItemTypeID,
                    CreatedOnUtc = i.CreatedOnUtc,
                    CreatedBy = i.CreatedBy,
                    Description = i.Description,
                    StatusID = i.StatusID,
                    EntryTypeID = i.EntryTypeID
                })
                .SingleOrDefault();
        }

        public BlacklistItemDetailsResult GetBlacklistItemDetails(int itemID)
        {
            var histories = dalCommSys.Context.GetBlackListItemHistory(itemID)
                .Select(h => new BlacklistItemHistory
                {
                    ItemID = h.ItemID,
                    Item = h.Item,
                    ItemTypeID = h.ItemTypeID,
                    CreatedOnUtc = h.CreatedOnUtc,
                    CreatedBy = h.CreatedBy,
                    Description = h.Description,
                    StatusID = h.StatusID,
                    EntryTypeID = h.EntryTypeID,
                    HistoryID = h.HistoryID
                })
                .ToArray();

            return dalCommSys.Context.GetBlackListItemByID(itemID)
                .Select(i => new BlacklistItemDetailsResult
                {
                    ItemID = i.ItemID,
                    Item = i.Item,
                    ItemTypeID = i.ItemTypeID,
                    CreatedOnUtc = i.CreatedOnUtc,
                    CreatedBy = i.CreatedBy,
                    Description = i.Description,
                    StatusID = i.StatusID,
                    EntryTypeID = i.EntryTypeID,
                    Histories = histories
                })
                .SingleOrDefault();
        }

        public bool BlackListImportOperationIsRunning(string serviceUrl)
        {
            return dalCommSys.Context.BlackListImportOperationIsRunning(serviceUrl).SingleOrDefault() ?? false;
        }

        /// <param name="companyCode"></param>
        /// <param name="language">TwoLetterIsoName of the language</param>
        /// <returns></returns>
        public List<readModel.SecretQuestion> GetSecretQuestions(string companyCode, string language, string clientIp)
        {
            List<readModel.SecretQuestion> secretQuestions = new List<readModel.SecretQuestion>();
            ServiceManager serviceManager = new ServiceManager();
            var cerberoService = serviceManager.GetCerberoService();

            GetSecretQuestionsRequest request = new GetSecretQuestionsRequest()
            {
                IPRequest = clientIp,
                Language = ParseTwoLetterIsoNameToCerberoLanguage(language),
            };

            int? cerberoCompanyId = Get_CerberoCompanyId_By_CompanyCode(companyCode);

            if (!cerberoCompanyId.HasValue)
            {
                throw new Exception(String.Format("Company {0} not found", companyCode));
            }

            var cerberoResponse = cerberoService.GetSecretQuestions(request, cerberoCompanyId.Value);

            if (!cerberoResponse.ResponseResult.Success)
            {
                throw new Exception(string.Format("WSCerberoClient.GetSecretQuestions Failed, error message: {0}", cerberoResponse.ResponseResult.Message));
            }

            secretQuestions = cerberoResponse
                .ResponseData
                .SecretQuestions
                .Select(sq =>
                    new readModel.SecretQuestion()
                    {
                        Id = sq.ID,
                        Text = sq.Text,
                    })
                .ToList();

            return secretQuestions;
        }

        private Language ParseTwoLetterIsoNameToCerberoLanguage(string language)
        {
            Language lang = Language.IT;

            if (string.IsNullOrWhiteSpace(language))
                return lang;

            if (Enum.TryParse<Language>(language.ToUpperInvariant(), out lang))
            {
                return lang;
            }

            return Language.IT;
        }

        public string GetCellNumberByIDAnagrafica(int IDAnagrafica)
        {
            var anagraficaBasic = technorail.ArubaTechnorailContext.USP_Anagrafica_GetAnagraficaByIDAnagrafica(IDAnagrafica).Select(anagrafica => new Anagrafica
            {
                Abi = anagrafica.Abi,
                Cab = anagrafica.Cab,
                Cap = anagrafica.Cap,
                Cell = anagrafica.Cell,
                CodCliente = anagrafica.CodCliente.HasValue ? (int?)Convert.ToInt32(anagrafica.CodCliente.Value) : null,
                CodClienteDominiAruba = anagrafica.CodClienteDominiAruba,
                CodFisPi = anagrafica.CodFisPi,
                CodiceAnagrafico = anagrafica.CodiceAnagrafico,
                CodiceFiscale = anagrafica.CodiceFiscale,
                CodicePasspartout = anagrafica.CodicePasspartout,
                CognomeRs = anagrafica.CognomeRs,
                Comune = anagrafica.Comune,
                ContoCorrente = anagrafica.ContoCorrente,
                Email = anagrafica.Email,
                Fax = anagrafica.Fax,
                FlagAzPr = anagrafica.FlagAzPr,
                FlagRivenditore = anagrafica.FlagRivenditore,
                IDAnagrafica = anagrafica.IDAnagrafica,
                IDTipoUtenteAnagrafica = anagrafica.IDTipoUtenteAnagrafica,
                Importato = anagrafica.Importato.HasValue ? (int?)Convert.ToInt32(anagrafica.Importato.Value) : null,
                Indirizzo = anagrafica.Indirizzo,
                Nome = anagrafica.Nome,
                NomeBanca = anagrafica.NomeBanca,
                Note = anagrafica.Note,
                NumeroDocumento = anagrafica.NumeroDocumento,
                PartitaIva = anagrafica.PartitaIva,
                Password = anagrafica.Password,
                PasswordDominiAruba = anagrafica.PasswordDominiAruba,
                Provincia = anagrafica.Pr,
                Realm = anagrafica.Realm,
                Stato = anagrafica.Stato,
                Telefono = anagrafica.Tel,
                TipoDocumento = anagrafica.TipoDocumento,
                UserName = anagrafica.UserName,
                UserPass = anagrafica.UserPass
            }).SingleOrDefault();

            return anagraficaBasic.Cell;
        }

        public Anagrafica GetAnagraficaByIDAnagrafica(int IDAnagrafica)
        {
            var anagraficaBasic = technorail.ArubaTechnorailContext.USP_Anagrafica_GetAnagraficaByIDAnagrafica(IDAnagrafica).Select(anagrafica => new Anagrafica
            {
                Abi = anagrafica.Abi,
                Cab = anagrafica.Cab,
                Cap = anagrafica.Cap,
                Cell = anagrafica.Cell,
                CodCliente = anagrafica.CodCliente.HasValue ? (int?)Convert.ToInt32(anagrafica.CodCliente.Value) : null,
                CodClienteDominiAruba = anagrafica.CodClienteDominiAruba,
                CodFisPi = anagrafica.CodFisPi,
                CodiceAnagrafico = anagrafica.CodiceAnagrafico,
                CodiceFiscale = anagrafica.CodiceFiscale,
                CodicePasspartout = anagrafica.CodicePasspartout,
                CognomeRs = anagrafica.CognomeRs,
                Comune = anagrafica.Comune,
                ContoCorrente = anagrafica.ContoCorrente,
                Email = anagrafica.Email,
                Fax = anagrafica.Fax,
                FlagAzPr = anagrafica.FlagAzPr,
                FlagRivenditore = anagrafica.FlagRivenditore,
                IDAnagrafica = anagrafica.IDAnagrafica,
                IDTipoUtenteAnagrafica = anagrafica.IDTipoUtenteAnagrafica,
                Importato = anagrafica.Importato.HasValue ? (int?)Convert.ToInt32(anagrafica.Importato.Value) : null,
                Indirizzo = anagrafica.Indirizzo,
                Nome = anagrafica.Nome,
                NomeBanca = anagrafica.NomeBanca,
                Note = anagrafica.Note,
                NumeroDocumento = anagrafica.NumeroDocumento,
                PartitaIva = anagrafica.PartitaIva,
                Password = anagrafica.Password,
                PasswordDominiAruba = anagrafica.PasswordDominiAruba,
                Provincia = anagrafica.Pr,
                Realm = anagrafica.Realm,
                Stato = anagrafica.Stato,
                Telefono = anagrafica.Tel,
                TipoDocumento = anagrafica.TipoDocumento,
                UserName = anagrafica.UserName,
                UserPass = anagrafica.UserPass,
                CommLanguage = anagrafica.CommLanguage
            }).SingleOrDefault();

            return anagraficaBasic;
        }

        public CustomerInfo GetCustomerOldArchByidAnagrafica(int idAnagrafica)
        {
            return GetCustomerOldArch(null, null, idAnagrafica);
        }

        public IPAddressInfoResult GetIPAddressListForReversDNS(ApiRequest apiRequest, string login, int? serviceTypeID, int? serverID, string nameIpAddress, int? currentPage, int? pageSize, string sortBy, string sortMode)
        {
            var totRec = new ObjectParameter("TotRec", typeof(int));
            List<IPAddressInfo> ipAddresses = technorail.ArubaTechnorailContext.USP_RDNS_GetIPAddresses(login, serviceTypeID, serverID, nameIpAddress, sortBy, sortMode, currentPage, pageSize, totRec)
               .Select(e => new IPAddressInfo
               {
                   IPAddressID = e.IDIPAddress,
                   IPAddress = e.IPAddress,
                   ServerID = e.IDServer,
                   ServiceType = (ServiceTypes)e.ServiceType,
                   ServerName = e.NomeServer,
                   Status = MapRDnsStatus(ReverseDnsStatuses.Updating)
               }).ToList();

            var ipAdressesStr = String.Join(";", ipAddresses.Select(s => s.IPAddress));
            List<ReverseDNSResult> reverseDnsList = GetReversDNS(apiRequest, ipAdressesStr);

            ipAddresses.ForEach(ip =>
            {
                ReverseDNSResult reverseDNS = reverseDnsList.FirstOrDefault(e => e.IPAddress == ip.IPAddress);
                if (reverseDNS != null)
                {
                    ip.ReversDNSCount = reverseDNS.HostNames.Length;
                    ip.Status = MapRDnsStatus(reverseDNS.StatusID, reverseDNS.HostNames.Length);
                }
            });

            return new IPAddressInfoResult
            {
                CurrentPage = currentPage,
                IPAddressInfoList = ipAddresses,
                TotRec = (int)totRec.Value
            };
        }

        public MyDatacenterIPAddressResult GetMyDatacenterServiceIPsForReverseDNS(ApiRequest apiRequest, int loginID, DTO.Enums.MyDatacenterModuleType serviceType, int serviceID, string strSearch = "", int? currentPage = null, int? pageSize = 20, string sortBy = null, string sortMode = "DESC")
        {
            MyDatacenterIPAddressResult result = null;
            List<MyDatacenterIPAddressInfo> ipAddresses = null;
            var totRec = new ObjectParameter("totRec", typeof(int));
            switch (serviceType)
            {
                case DTO.Enums.MyDatacenterModuleType.Server:
                    ipAddresses = technorail.ArubaTechnorailContext.USP_MyDatacenter_GetIPs_ServerDedicati(serviceID, loginID, strSearch, currentPage, pageSize, sortMode, sortBy, totRec)
                           .Select(e => new MyDatacenterIPAddressInfo
                           {
                               IPAddressID = e.IPAddressID.Value,
                               IPAddress = e.IPAddress,
                               ServiceType = ServiceTypes.DedicatedServer,
                               CustomName = e.CustomName,
                               Status = MapRDnsStatus(ReverseDnsStatuses.Updating),
                               IPType = GetIPType(e.FlagPrimario.Value, e.FlagControlloRemoto.Value)
                           }).ToList();
                    break;
                case DTO.Enums.MyDatacenterModuleType.Switch:
                    ipAddresses = technorail.ArubaTechnorailContext.USP_MyDatacenter_GetIPs_Switch(serviceID, loginID, strSearch, currentPage, pageSize, sortMode, sortBy, totRec)
                          .Select(e => new MyDatacenterIPAddressInfo
                          {
                              IPAddressID = e.IPAddressID.Value,
                              IPAddress = e.IPAddress,
                              ServiceType = ServiceTypes.MyDataCenterSwitch,
                              CustomName = e.CustomName,
                              Status = MapRDnsStatus(ReverseDnsStatuses.Updating),
                              IPType = GetIPType(e.FlagPrimario.Value, e.FlagControlloRemoto.Value)
                          }).ToList();
                    break;
                case DTO.Enums.MyDatacenterModuleType.Firewall:
                    ipAddresses = technorail.ArubaTechnorailContext.USP_MyDatacenter_GetIPs_Firewall(serviceID, loginID, strSearch, currentPage, pageSize, sortMode, sortBy, totRec)
                         .Select(e => new MyDatacenterIPAddressInfo
                         {
                             IPAddressID = e.IPAddressID.Value,
                             IPAddress = e.IPAddress,
                             ServiceType = ServiceTypes.MyDataCenterFirewall,
                             CustomName = e.CustomName,
                             Status = MapRDnsStatus(ReverseDnsStatuses.Updating),
                             IPType = GetIPType(e.FlagPrimario.Value, e.FlagControlloRemoto.Value)
                         }).ToList();
                    break;
                case DTO.Enums.MyDatacenterModuleType.Housing:
                    ipAddresses = technorail.ArubaTechnorailContext.USP_MyDatacenter_GetIPs_Housing(serviceID, loginID, strSearch, currentPage, pageSize, sortMode, sortBy, totRec)
                          .Select(e => new MyDatacenterIPAddressInfo
                          {
                              IPAddressID = e.IPAddressID.Value,
                              IPAddress = e.IPAddress,
                              ServiceType = ServiceTypes.Housing,
                              CustomName = e.CustomName,
                              Status = MapRDnsStatus(ReverseDnsStatuses.Updating),
                              IPType = GetIPType(e.FlagPrimario.Value, e.FlagControlloRemoto.Value)
                          }).ToList();
                    break;
            }

            var ipAdressesStr = String.Join(";", ipAddresses.Select(s => s.IPAddress));
            List<ReverseDNSResult> reverseDnsList = new List<ReverseDNSResult>();
            try
            {
                reverseDnsList = GetReversDNS(apiRequest, ipAdressesStr);
            }
            catch
            {
                //if something fails, a dummy response will be generated:
                reverseDnsList = ipAddresses.Select(x => new ReverseDNSResult()
                {
                    IPAddress = x.IPAddress,
                    StatusID = ReverseDnsStatuses.Ready,
                    HostNames = new string[] { },
                    IPType = x.IPType
                }).ToList();

            }

            ipAddresses.ForEach(ip =>
            {
                ReverseDNSResult reverseDNS = reverseDnsList.FirstOrDefault(e => e.IPAddress == ip.IPAddress);
                if (reverseDNS != null)
                {
                    ip.ReversDNSCount = reverseDNS.HostNames.Length;
                    ip.Status = MapRDnsStatus(reverseDNS.StatusID, reverseDNS.HostNames.Length);
                    ip.Hosts = reverseDNS.HostNames.ToList();
                }
            });

            result = new MyDatacenterIPAddressResult
            {
                CurrentPage = currentPage,
                IPAddressInfoList = ipAddresses,
                TotRec = (int)totRec.Value
            };

            return result;

        }

        public CloudDcsPaginatedList<CloudDcsReverseDns> GetCloudDcsServiceIPsForReverseDNS(ApiRequest apiRequest, int loginID, DTO.Enums.CloudDcsServiceType serviceType, int serviceID, string strSearch = "", int offset = 0, int? pageSize = 20, string sortBy = null, string sortMode = "ASC")
        {
            CloudDcsPaginatedList<CloudDcsReverseDns> result = new CloudDcsPaginatedList<CloudDcsReverseDns>();

            return result;

        }

        public CloudDcsPaginatedList<CloudDcsReverseDns> GetCloudDcsServiceIPsForReverseDNS(ApiRequest apiRequest, int loginID, DTO.CloudDcsReverseDnsRequest request)
        {
            var result = new CloudDcsPaginatedList<CloudDcsReverseDns>();
            int offset = request.Offset.HasValue ? request.Offset.Value : 0;

            List<CloudDcsReverseDns> ipAddresses = null;
            var totRec = new ObjectParameter("totRec", typeof(int));
            switch (request.ServiceType)
            {
                case DTO.Enums.CloudDcsServiceType.Server:
                    ipAddresses = technorail.ArubaTechnorailContext.USP_CloudDcs_GetIPs_ServerDedicati(request.ServiceId, loginID, request.SearchString, null, offset, request.PageSize, request.SortMode, request.SortBy, totRec)
                           .Select(e => new CloudDcsReverseDns
                           {
                               IPAddressId = e.IPAddressID.Value,
                               IPAddress = e.IPAddress,
                               CustomName = e.CustomName,
                               Status = MapRDnsStatus(ReverseDnsStatuses.Updating),
                               IPType = MapCloudDcsIPType(e.FlagPrimario.Value, e.FlagControlloRemoto.Value)
                           }).ToList();
                    break;
                case DTO.Enums.CloudDcsServiceType.Switch:
                    ipAddresses = technorail.ArubaTechnorailContext.USP_CloudDcs_GetIPs_Switch(request.ServiceId, loginID, request.SearchString, null, offset, request.PageSize, request.SortMode, request.SortBy, totRec)
                          .Select(e => new CloudDcsReverseDns
                          {
                              IPAddressId = e.IPAddressID.Value,
                              IPAddress = e.IPAddress,
                              CustomName = e.CustomName,
                              Status = MapRDnsStatus(ReverseDnsStatuses.Updating),
                              IPType = MapCloudDcsIPType(e.FlagPrimario.Value, e.FlagControlloRemoto.Value)
                          }).ToList();
                    break;
                case DTO.Enums.CloudDcsServiceType.Firewall:
                    ipAddresses = technorail.ArubaTechnorailContext.USP_CloudDcs_GetIPs_Firewall(request.ServiceId, loginID, request.SearchString, null, offset, request.PageSize, request.SortMode, request.SortBy, totRec)
                         .Select(e => new CloudDcsReverseDns
                         {
                             IPAddressId = e.IPAddressID.Value,
                             IPAddress = e.IPAddress,
                             CustomName = e.CustomName,
                             Status = MapRDnsStatus(ReverseDnsStatuses.Updating),
                             IPType = MapCloudDcsIPType(e.FlagPrimario.Value, e.FlagControlloRemoto.Value)
                         }).ToList();
                    break;
                case DTO.Enums.CloudDcsServiceType.Housing:
                    ipAddresses = technorail.ArubaTechnorailContext.USP_CloudDcs_GetIPs_Housing(request.ServiceId, loginID, request.SearchString, null, offset, request.PageSize, request.SortMode, request.SortBy, totRec)
                          .Select(e => new CloudDcsReverseDns
                          {
                              IPAddressId = e.IPAddressID.Value,
                              IPAddress = e.IPAddress,
                              CustomName = e.CustomName,
                              Status = MapRDnsStatus(ReverseDnsStatuses.Updating),
                              IPType = MapCloudDcsIPType(e.FlagPrimario.Value, e.FlagControlloRemoto.Value)
                          }).ToList();
                    break;
            }

            var ipAdressesStr = String.Join(";", ipAddresses.Select(s => s.IPAddress));
            List<ReverseDNSResult> reverseDnsList = new List<ReverseDNSResult>();
            try
            {
                reverseDnsList = GetReversDNS(apiRequest, ipAdressesStr);
            }
            catch
            {
                //if something fails, a dummy response will be generated:
                reverseDnsList = ipAddresses.Select(x => new ReverseDNSResult()
                {
                    IPAddress = x.IPAddress,
                    StatusID = ReverseDnsStatuses.Ready,
                    HostNames = new string[] { },
                    IPType = (MyDatacenterIPAddressType)((int)x.IPType)
                }).ToList();

            }

            ipAddresses.ForEach(ip =>
            {
                ReverseDNSResult reverseDNS = reverseDnsList.FirstOrDefault(e => e.IPAddress == ip.IPAddress);
                if (reverseDNS != null)
                {
                    ip.ReversDNSCount = reverseDNS.HostNames.Length;
                    ip.Status = MapRDnsStatus(reverseDNS.StatusID, reverseDNS.HostNames.Length);
                    ip.Hosts = reverseDNS.HostNames.ToList();
                }
            });

            result = new CloudDcsPaginatedList<CloudDcsReverseDns>()
            {
                Items = ipAddresses,
                TotalItems = (int)totRec.Value,
                Offset = offset
            };

            if (result == null && result.TotalItems <= 0)
            {
                throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_REVERSEDNS_NOTFOUND.AddPar(request.ServiceId).AddPar(request.ServiceType));
            }

            return result;
        }

        public List<Aruba.Business.ReadModel.CUST.ServiceInfo> GetIPAddressListForReversDNS(string login, int? serviceTypeID, int? serverID, string nameIpAddress, int? currentPage, int? pageSize, string sortBy, string sortMode)
        {
            var totRec = new ObjectParameter("TotRec", typeof(int));
            var ipAddresses = technorail.ArubaTechnorailContext.USP_RDNS_GetIPAddresses(login, serviceTypeID, serverID, nameIpAddress, sortBy, sortMode, currentPage, pageSize, totRec)
               .Select(e => new Aruba.Business.ReadModel.CUST.ServiceInfo
               {
                   Id = e.IDIPAddress,
                   Name = e.IPAddress
               })
               .Distinct()
               .ToList();

            return ipAddresses;
        }

        private CustomerAreaRDnsStatus MapRDnsStatus(ReverseDnsStatuses inStatus, int hostCount = 0)
        {
            if (inStatus == ReverseDnsStatuses.Updating)
                return CustomerAreaRDnsStatus.ToBeActivated;

            else if (hostCount == 0)
                return CustomerAreaRDnsStatus.InActive;
            else
                return CustomerAreaRDnsStatus.Active;
        }

        private MyDatacenterIPAddressType GetIPType(bool flagPrimario, bool flagControlloRemoto)
        {
            MyDatacenterIPAddressType result = MyDatacenterIPAddressType.Aggiuntivo;

            if (flagPrimario == false && flagControlloRemoto == false)
            {
                result = MyDatacenterIPAddressType.Aggiuntivo;
            }
            else if (flagPrimario == true && flagControlloRemoto == false)
            {
                result = MyDatacenterIPAddressType.Primario;
            }
            else if (flagPrimario == false && flagControlloRemoto == true)
            {
                result = MyDatacenterIPAddressType.Gestione;
            }

            return result;
        }

        private CloudDcsIPAddressType MapCloudDcsIPType(bool flagPrimario, bool flagControlloRemoto)
        {
            CloudDcsIPAddressType result = CloudDcsIPAddressType.Additional;

            if (flagPrimario == false && flagControlloRemoto == false)
            {
                result = CloudDcsIPAddressType.Additional;
            }
            else if (flagPrimario == true && flagControlloRemoto == false)
            {
                result = CloudDcsIPAddressType.Primary;
            }
            else if (flagPrimario == false && flagControlloRemoto == true)
            {
                result = CloudDcsIPAddressType.Management;
            }

            return result;
        }

        private CloudDcsIPAddressType MapCloudDcsIPType(MyDatacenterIPAddressType addressType)
        {
            CloudDcsIPAddressType result = CloudDcsIPAddressType.Additional;

            switch (addressType)
            {
                case MyDatacenterIPAddressType.Gestione:
                    result = CloudDcsIPAddressType.Management;
                    break;

                case MyDatacenterIPAddressType.Primario:
                    result = CloudDcsIPAddressType.Primary;
                    break;

                case MyDatacenterIPAddressType.Aggiuntivo:
                    result = CloudDcsIPAddressType.Additional;
                    break;
            }

            return result;
        }

        public IPAddressDetailInfo GetIPAddressDetail(ApiRequest apiRequest, string login, int ipAddressID)
        {
            IPAddressDetailInfo ipAddress = GetIPAddress(login, ipAddressID);
            if (ipAddress == null)
            {
                throw new UnauthorizedAccessException();
            }

            List<ReverseDNSResult> reverseDnsList = GetReversDNS(apiRequest, ipAddress.IPAddress);
            ReverseDNSResult reverseDNS = reverseDnsList.FirstOrDefault(e => e.IPAddress == ipAddress.IPAddress);
            if (reverseDNS != null)
            {
                ipAddress.Hosts = reverseDNS.HostNames.Length > 0 ? new List<string>(reverseDNS.HostNames) : new List<string>();
                ipAddress.Status = MapRDnsStatus(reverseDNS.StatusID, reverseDNS.HostNames.Length);
            }

            return ipAddress;
        }

        public ApiResponse<bool> SetReverseDNS(ApiRequest apiRequest, string login, int ipAddressID, List<string> hosts)
        {

            DTO.ReverseDNS.SetReverseDNS model = new DTO.ReverseDNS.SetReverseDNS();
            var ipAddressDetails = GetIPAddressDetail(apiRequest, login, ipAddressID);
            model.IPAddress = ipAddressDetails.IPAddress;
            model.HostNames = hosts;

            DTO.ReverseDNS.SetReverseDNSInternal setReverseDNSInternal = new DTO.ReverseDNS.SetReverseDNSInternal(model);
            WebApiInterface apiInterface = new WebApiInterface(apiRequest);

            var apiResult = apiInterface.PostSetReverseDNS(setReverseDNSInternal);

            return apiResult;
        }

        public ApiResponse<bool> SetMyDatacenterReverseDNS(ApiRequest apiRequest, string login, int ipAddressID, List<string> hosts, string customName)
        {
            //UPDATE of customName
            if (string.IsNullOrEmpty(customName))
            {
                customName = null;
            }

            var ipAddressDetails = GetIPAddressDetail(apiRequest, login, ipAddressID);
            
            technorail.ArubaTechnorailContext.USP_MyDatacenter_SetIPCustomName(ipAddressID, customName);

            DTO.ReverseDNS.SetReverseDNS model = new DTO.ReverseDNS.SetReverseDNS();
            model.IPAddress = ipAddressDetails.IPAddress;
            model.HostNames = hosts;

            DTO.ReverseDNS.SetReverseDNSInternal setReverseDNSInternal = new DTO.ReverseDNS.SetReverseDNSInternal(model);
            WebApiInterface apiInterface = new WebApiInterface(apiRequest);

            var apiResult = apiInterface.PostSetReverseDNS(setReverseDNSInternal);

            return apiResult;
        }

        public SupportRequestDetails UpdateCustomerInfo(SupportRequestDetails supportRequestDetails)
        {
            if (supportRequestDetails == null)
                return null;

            if (!string.IsNullOrEmpty(supportRequestDetails.CreatedBy.UserCode))
            {
                supportRequestDetails.CreatedBy = UpdateSupportRequestUser(supportRequestDetails.CreatedBy);
            }

            if (supportRequestDetails.Comments != null)
                supportRequestDetails.Comments.ForEach(comment =>
                {
                    if (!string.IsNullOrEmpty(comment.CreatedBy.UserCode))
                        comment.CreatedBy = UpdateSupportRequestUser(comment.CreatedBy);
                    else if (comment.Type == SupportRequestCommentType.Reactivation)
                    {
                        comment.CreatedBy.UserCode = UserContext.UserName;
                        comment.CreatedBy = UpdateSupportRequestUser(comment.CreatedBy);
                    }
                });
            return supportRequestDetails;
        }

        private SupportRequestUser UpdateSupportRequestUser(SupportRequestUser supportRequestUser)
        {
            var customerInfo = GetCustomer(supportRequestUser.UserCode, null);
            if (customerInfo != null && customerInfo.ContactData != null)
            {
                if (!string.IsNullOrEmpty(customerInfo.ContactData.FirstName))
                {
                    supportRequestUser.Name = customerInfo.ContactData.FirstName;
                    supportRequestUser.Surname = customerInfo.ContactData.LastName;
                }
                else
                {
                    supportRequestUser.Name = customerInfo.ContactData.BusinessName;
                    supportRequestUser.Surname = null;
                }
            }
            return supportRequestUser;
        }

        private DTO.Enums.MyDatacenterModuleType MapCloudDcsServiceTypeToMyDC(DTO.Enums.CloudDcsServiceType serviceType)
        {
            var result = DTO.Enums.MyDatacenterModuleType.Server;

            switch (serviceType) 
            { 
                case DTO.Enums.CloudDcsServiceType.Server: 
                    result = DTO.Enums.MyDatacenterModuleType.Server;
                    break;
                case DTO.Enums.CloudDcsServiceType.Switch:
                case DTO.Enums.CloudDcsServiceType.SwitchSWAAS:
                    result = DTO.Enums.MyDatacenterModuleType.Switch;
                    break;
                case DTO.Enums.CloudDcsServiceType.Firewall:
                    result = DTO.Enums.MyDatacenterModuleType.Firewall;
                    break;
                case DTO.Enums.CloudDcsServiceType.Housing:
                    result = DTO.Enums.MyDatacenterModuleType.Housing;
                    break;
                case DTO.Enums.CloudDcsServiceType.SmartStorage:
                    result = DTO.Enums.MyDatacenterModuleType.BoxStorage;
                    break;
            }

            return result;

        }

        private List<ReverseDNSResult> GetReversDNS(ApiRequest apiRequest, string ipAddresses)
        {
            if (string.IsNullOrEmpty(ipAddresses))
            {
                return null;
            }

            WebApiInterface apiInterface = new WebApiInterface(apiRequest);
            ApiResponse<List<ReverseDNSResult>> response = apiInterface.GetReverseDnsItems(ipAddresses);
            if (!response.Success)
            {
                throw new Exception(response.ExceptionMessage);
            }

            return response.Body;
        }

        public IPAddressDetailInfo GetIPAddress(string login, int ipAddressID)
        {
            #region query
            var sql = @";WITH CTE_IPAddress AS ( 
	                    SELECT IPA.IDIPAddress as IDIPAddress, 
		                        IPA.IPAddress, 
		                        CASE
				                    WHEN AIP.NomeTabServizio = 'ServerDedicati' THEN 1
				                    WHEN AIP.NomeTabServizio = 'Housing' THEN 2
				                    WHEN AIP.NomeTabServizio = 'servervirtuali' THEN 4
				                    WHEN AIP.NomeTabServizio = 'ServerDedicatiSwitch' THEN 5
				                    WHEN AIP.NomeTabServizio = 'ServerDedicatiFirewall' THEN 6
		                        END AS ServiceType, 
		                        AIP.IDTabServizio as IDServer,
		                        CASE
				                    WHEN AIP.NomeTabServizio = 'ServerDedicati' THEN SD.IDLogin
				                    WHEN AIP.NomeTabServizio = 'Housing' THEN H.IDLogin
				                    WHEN AIP.NomeTabServizio = 'servervirtuali' THEN SV.IDLogin
				                    WHEN AIP.NomeTabServizio = 'ServerDedicatiSwitch' THEN SDSW.IdLogin
				                    WHEN AIP.NomeTabServizio = 'ServerDedicatiFirewall' THEN SDFW.IdLogin
		                        END AS IDLogin,
		                        CASE
				                    WHEN AIP.NomeTabServizio = 'ServerDedicati' THEN SD.NomeServer
				                    WHEN AIP.NomeTabServizio = 'Housing' THEN H.NomeServer
				                    WHEN AIP.NomeTabServizio = 'servervirtuali' THEN SV.NomeServer
				                    WHEN AIP.NomeTabServizio = 'ServerDedicatiSwitch' THEN SDSW.NomeSwitch
				                    WHEN AIP.NomeTabServizio = 'ServerDedicatiFirewall' THEN SDFW.NomeFirewall
		                        END AS NomeServer 	   
		                        FROM AssegnazioneIP AIP 
			                        INNER JOIN IpAddress IPA ON IPA.IDIPAddress = AIP.IDIPAddress 
			                        LEFT JOIN	ServerDedicati SD ON AIP.NomeTabServizio = 'ServerDedicati' AND AIP.IDTabServizio = SD.IDServerDedicato			
			                        LEFT JOIN Housing H ON AIP.NomeTabServizio = 'Housing' AND AIP.IDTabServizio = H.IDHousing
			                        LEFT JOIN ServerVirtuali SV ON AIP.NomeTabServizio = 'servervirtuali' AND AIP.IDTabServizio = SV.IDServerVirtuale
			                        LEFT JOIN	ServerDedicatiSwitch SDSW ON AIP.NomeTabServizio = 'ServerDedicatiSwitch' AND AIP.IDTabServizio = SDSW.IdServerDedicatiSwitch			
			                        LEFT JOIN	ServerDedicatiFirewall SDFW ON AIP.NomeTabServizio = 'ServerDedicatiFirewall' AND AIP.IDTabServizio = SDFW.IdServerDedicatiFirewall			
		                        WHERE IPA.IDIPAddress = @IDIPAddress AND AIP.DataRevoca IS NULL
	                    )

	                    SELECT cte.IDIPAddress,
		                        cte.IPAddress,
		                        cte.ServiceType,
		                        cte.IDServer,
		                        cte.NomeServer	   
	                    FROM CTE_IPAddress cte, login l 
	                    WHERE l.IDLogin = cte.IDLogin AND (@Login is NULL OR l.Login =  @Login)";
            #endregion

            #region parameters
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@IDIPAddress",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)ipAddressID ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@Login",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)login ?? DBNull.Value
                }
            };
            #endregion

            return technorail.ArubaTechnorailContext.Database.SqlQuery<GetIpAddressDetail_QueryResult>(sql, parameters.ToArray())
                .Select(e => new IPAddressDetailInfo
                {
                    IPAddressID = e.IDIPAddress,
                    IPAddress = e.IPAddress,
                    ServerID = e.IDServer,
                    ServiceType = (ServiceTypes)e.ServiceType,
                    Status = MapRDnsStatus(ReverseDnsStatuses.Updating),
                    ServerName = e.NomeServer,
                    Hosts = new List<string>()
                }).SingleOrDefault();

            //return technorail.ArubaTechnorailContext.USP_RDNS_GetIPAddress(ipAddressID, login)
            //    .Select(e => new IPAddressDetailInfo
            //    {
            //        IPAddressID = e.IDIPAddress,
            //        IPAddress = e.IPAddress,
            //        ServerID = e.IDServer,
            //        ServiceType = (ServiceTypes)e.ServiceType,
            //        Status = MapRDnsStatus(ReverseDnsStatuses.Updating),
            //        ServerName = e.NomeServer,
            //        Hosts = new List<string>()
            //    }).SingleOrDefault();
        }

        public ServiceReferences.CBA_ServiceReference.Customer GetCBACustomerInfo(int customerId)
        {
            CustomerInfo customerInfo = GetCustomer(null, customerId.ToString());
            return GetCBACustomerInfo(customerInfo);
        }

        public ServiceReferences.CBA_ServiceReference.Customer GetCBACustomerInfo(string username)
        {
            CustomerInfo customerInfo = GetCustomer(username, null);
            return GetCBACustomerInfo(customerInfo);
        }

        public ServiceReferences.CBA_ServiceReference.Customer GetCBACustomerInfo(CustomerInfo customerInfo)
        {
            var customer = new Aruba.ServiceReferences.CBA_ServiceReference.Customer()
            {
                MerchantCustomerId = customerInfo.CustomerCode,
            };

            if (customerInfo.ContactData != null)
            {
                customer.ContactDetails = new ServiceReferences.CBA_ServiceReference.ContactDetails()
                {
                    EmailAddress = customerInfo.ContactData.Email,
                };

                customer.BillingAddress = new ServiceReferences.CBA_ServiceReference.Address()
                {
                    City = customerInfo.ContactData.City,
                    Zip = customerInfo.ContactData.ZipCode,
                    Street = customerInfo.ContactData.StreetAddress,
                    HouseNumber = customerInfo.ContactData.StreetNumber,
                    CountryCode = customerInfo.ContactData.CountryCode,
                };

                customer.PersonalInformation = new ServiceReferences.CBA_ServiceReference.PersonalInformation()
                {
                    Name = new ServiceReferences.CBA_ServiceReference.PersonalName()
                    {
                        FirstName = customerInfo.ContactData.FirstName,
                        Surname = customerInfo.ContactData.LastName
                    }
                };

                customer.CompanyInformation = new ServiceReferences.CBA_ServiceReference.CompanyInformation()
                {
                    Name = customerInfo.ContactData.BusinessName,
                };
            }

            return customer;
        }

        public bool IsNewLogin(string username)
        {
            var result = technorail.ArubaTechnorailContext.USP_LoginDatiAggiuntiviGet(username).SingleOrDefault();
            return result ?? default(bool);
        }

        public void SetLoginDatiAggiuntiviToFalse(string userName)
        {
            technorail.ArubaTechnorailContext.USP_LoginDatiAggiuntiviSetFalse(userName);
        }

        public GetAnagraficaByLoginIdResult GetAnagraficaByLoginId(int loginId)
        {
            var dbResult = technorail.ArubaTechnorailContext.USP_Anagrafica_GetCustomerDetail(loginId).Select(x =>
                new GetAnagraficaByLoginIdResult()
                {
                    IDAnagrafica = x.IDAnagrafica,
                    FirstName = x.FirstName,
                    BusinessName = x.BussinesName,
                    FiscalCodeVat = !string.IsNullOrWhiteSpace(x.VatNumber) ? x.VatNumber : x.FiscalCode,
                    Address = x.Address,
                    City = x.Commune,
                    ZipCode = x.ZipCode,
                    ProvinceCode = x.ProvinceCode,
                    StateCode = x.StateCode,
                    PhoneNumber = x.PhoneNumber,
                    Email = x.Email,
                    IDTipoUtenteAnagrafica = x.CustomerTypeId
                }).FirstOrDefault();

            return dbResult;
        }

        public USP_SMS_GetDashboardInfoFromUsername_Result GetGetDashboardInfoFromUsername(string username)
        {
            return technorail.ArubaTechnorailContext.USP_SMS_GetDashboardInfoFromUsername(username).FirstOrDefault();
        }
    }
}