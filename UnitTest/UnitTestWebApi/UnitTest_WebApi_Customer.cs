using System.Collections.Generic;
using Aruba;
using Aruba.Workflow.WebApi.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using UnitTest.Common;
using Aruba.Workflow.WebApi.Controllers.Customer;
using DTO = Aruba.Business.DTO;
using System;
using System.Linq;
using Newtonsoft.Json;
using Aruba.ServiceReferences.LoginService;
using Aruba.Business.ReadModel;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel.PecAccountData;
using Aruba.Business.DTO.Enums;
using Aruba.Technorail.DAL;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Customer : UnitTest_WebApi_Base<CustomerController>
    {

        [TestMethod]
        public void GET_COMMLANG_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "Get");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.Get("493465", "Aruba");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "Get");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "10773150@aruba.it";
            DefaultUserAuthData.Password = "Ciao1234@@";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.Get("10851352", DefaultCompanyCode);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_CUSTOMER_BY_LOGIN_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomerByLogin");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetCustomerByLogin(DefaultCompanyCode, DefaultUserAuthData.Login);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void GET_CompanyDirectory_Search_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "CompanyDirectoryCervedSearch");
            // Authenticate login & get token
            DefaultUserAuthData.Login = "10773162@aruba.it";
            DefaultUserAuthData.Password = "Ciao1234@@";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            GetCompanyDirectorSearch();
        }

        [TestMethod]
        public void PutDataValidazioneFiscale_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutDataValidazioneFiscale");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "10773162@aruba.it";
            DefaultUserAuthData.Password = "Ciao1234@@";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());
            ValidazioneFiscaleRequest validazioneFiscale = new ValidazioneFiscaleRequest();
            validazioneFiscale.AppChange = "Prova2";
            validazioneFiscale.CodiceFiscale_Old = "07211330111";
            validazioneFiscale.DataValidazioneFiscale = DateTime.UtcNow;
            validazioneFiscale.LoginChange = "Prova";
            validazioneFiscale.PartitaIva_Old = "07211330111";
            validazioneFiscale.PartitaIva_New = "07211330111";
            validazioneFiscale.CodiceFiscale_New = "07211330111";
            // Call WebAPi
            var apiResponse = Controller.PutDataValidazioneFiscale(validazioneFiscale);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void GET_CUSTOMER_BY_FISCAL_CODE_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomerByFiscalCode");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetCustomerByFiscalCodeForRelocate("LCCNCL90P25C573E", DefaultCompanyCode, "IT");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_CUSTOMERS_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomers");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetCustomers(1, 10);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_CUSTOMERS_OLDARCH_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomers");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetCustomers(1, 5, null, "Aruba", "Aruba", null, null, null, null, null, null, null, "13073511001");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.Customers.Count == 1, "GetCustomers PageSize Error: {0}", apiResponse.Body.Customers.Count);
        }

        [TestMethod]
        public void GET_CUSTOMERS_WEBSOL_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomers");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetCustomers(1, 10);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.Customers.Count == 10, "GetCustomers PageSize Error: {0}", apiResponse.Body.Customers.Count);
        }



        [TestMethod]
        public void GET_CUSTOMERS_DATEMIN_WEBSOL_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomers");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetCustomers(1, 10, registerDateMin: new DateTime(2014, 8, 1));
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.Customers.Count == 10, "GetCustomers PageSize Error: {0}", apiResponse.Body.Customers.Count);
        }

        [TestMethod]
        public void GET_CUSTOMERS_PHONENUMBER_WEBSOL_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomers");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetCustomers(1, 10, customerTypeID: 1, phoneNumber: "+48 0575/1939531");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.Customers.TrueForAll(c => c.PhoneNumber.ToString().Replace(" ", "") == "+48 0575/1939531".Replace(" ", "")));
        }

        [TestMethod]
        public void GET_CUSTOMERS_STREETADDRESS_WEBSOL_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomers");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetCustomers(1, 10, streetAddress: "Via Gendarini 5");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }

        [TestMethod]
        public void CheckAnagraficaHasFullPersonalData()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "CheckAnagraficaHasFullPersonalData");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.CheckAnagraficaHasFullPersonalData("10771074@aruba.it");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void GET_WEBSOL_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "Get");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.Get(DefaultContextUserSubjectCodeWebSol, DefaultCompanyCodeWebSol);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PUT_CUSTOMER_UPDATE_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutCustomer");
            var UserAuthData = new UserAuthData { Login = "10773634@aruba.it", Password = "Ciao1234@@", CompanyCode = "Aruba" };

            // Authenticate login & get token
            var respAuth = Authenticate(UserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);


            //Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.ModifiedCustomer>();
            var customer = MockupFactory.GetFakeModifiedCustomer();
            customer.ContactData.CountryCode = "IT";
            customer.CustomerCode = "SC-0000000002";
            apiRequest.Body = customer;

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());
            // ModifiedCustomer modifiedCustomer = new ModifiedCustomer();
            // modifiedCustomer.CustomerCode = "10851844";
            // modifiedCustomer.CompanyCode = "Aruba";
            // modifiedCustomer.ContactData = new ModifiedCustomerContactData();
            // // string model = "{\"LegalEntity\":2,\"CustomerCode\":\"10851833\",\"Name\":\"Ticce\",\"Surname\":\"Tebba\",\"BusinessName\":null,\"BirthDate\":\"1900-01-01T00:00:00\",\"Gender\":109,\"ResidenceAddress\":{\"StateProvinceCode\":\"AN\",\"StreetAddress\":\"Modificato3\",\"PostalCode\":\"11111\",\"StreetNumber\":null,\"StateProvince\":\"AN\",\"CountryCode\":\"IT\",\"CityCode\":\"A769\",\"City\":\"Belvedere Ostrense\"},\"VatNumber\":\"69238137215\",\"TaxCode\":\"TBBTCC68L04L568W\",\"OriginalVatNumber\":\"69238137215\",\"OriginalTaxCode\":\"TBBTCC68L04L568W\",\"Phone\":{\"Prefix\":\"+39\",\"Number\":\"1111111\"},\"Mobile\":{\"Prefix\":\"+39\",\"Number\":\"1111111\"},\"Fax\":{\"Prefix\":\"+39\",\"Number\":\"\"},\"Email\":\"d.profilo@fastcode.it\",\"ConfirmEmail\":\"d.profilo@fastcode.it\",\"Twitter\":null,\"Facebook\":null,\"Skype\":null,\"IdentificationDocumentNumber\":null,\"IdentificationDocumentCertificationAuthority\":null,\"IdentificationDocumentValidFromDate\":null,\"IdentificationDocumentValidToDate\":null,\"CertifiedEmail\":null,\"Province\":null,\"SecondaryEmail\":null,\"ProvinceCode\":null,\"DocumentTypeID\":null,\"Device\":null,\"CustomerDomains\":[],\"RedirectUri\":null}";
            // modifiedCustomer.ContactData.City = "Castenaso";
            // modifiedCustomer.ContactData.FirstName = "Rimimma";
            // modifiedCustomer.ContactData.LastName = "Leffi";
            // modifiedCustomer.ContactData.Gender = 'F';
            // modifiedCustomer.ContactData.StreetAddress = "Modificato3";
            // modifiedCustomer.ContactData.ZipCode = "11111";
            // modifiedCustomer.ContactData.VatNumber = "51292243782";
            // modifiedCustomer.ContactData.Email = "d.profilo@fastcode.it";
            // modifiedCustomer.ContactData.FiscalCode = "LFFRMM55D60I234W";
            // //modifiedCustomer.LegaleRepresentative.SubjectLegalTypeID= 2;
            // modifiedCustomer.ContactData.PhoneNumber = new DTO.PhoneNumber();
            // modifiedCustomer.ContactData.PhoneNumber.Prefix = "39";
            // modifiedCustomer.ContactData.PhoneNumber.Number = "1111111";
            //// modifiedCustomer.LegaleRepresentative.FiscalCode = "LFFRMM55D60I234W";
            //// modifiedCustomer.LegaleRepresentative.VatNumber1 = "51292243782";
            //// modifiedCustomer.LegaleRepresentative.VatNumber2 = "51292243782";
            //modifiedCustomer.ContactData.MobilePhoneNumber= new DTO.PhoneNumber();
            // modifiedCustomer.ContactData.MobilePhoneNumber.Prefix = "+39";
            // modifiedCustomer.ContactData.MobilePhoneNumber.Number = "1111111";
            // // modifiedCustomer.LegaleRepresentative.PhoneNumber.Prefix = "+39";
            // // modifiedCustomer.LegaleRepresentative.PhoneNumber.Number = "1111111";
            // modifiedCustomer.ContactData.CityCode = "C292";
            // modifiedCustomer.ContactData.CountryCode = "IT";
            // modifiedCustomer.ContactData.Province = "BO";
            // modifiedCustomer.ContactData.ProvinceCode = "BO";








            // Call WebAPi
            var apiResponse = Controller.PutCustomer(apiRequest.Body, false);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PUT_CUSTOMER_UPDATE_OK_CORE()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutCustomerCore");
            var UserAuthData = new UserAuthData { Login = "admin-cart@aruba.it", Password = "123aruba", CompanyCode = "Aruba" };

            // Authenticate login & get token
            var respAuth = Authenticate(UserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var data = new ModifiedCustomerCore
            {
                CustomerCode = "10857269",
                CompanyCode = "Aruba",
                ContactData = new ModifiedCustomerContactDataCore
                {
                    Email = "656plutonio9240@aruba.it",
                    FirstName = "Gigino",
                    LastName = "Gigetto",
                    StreetAddress = "Via Genova 2",
                    ZipCode = "98009",
                    CityCode = "D969",
                    City = "Genova",
                    CountryCode = "IT",
                    MobilePhoneNumber = new DTO.PhoneNumber
                    {
                        Number = "3333338984",
                        Prefix = "+39"
                    },
                    FaxNumber = new DTO.PhoneNumber
                    {
                        Number = "",
                        Prefix = "+39"
                    },
                    PhoneNumber = new DTO.PhoneNumber
                    {
                        Number = "",
                        Prefix = "+39"
                    },
                    BirthDate = new DateTime(1900, 1, 1),
                    FiscalCode = "GGTGGN80A01M088Z",
                    Province = "Genova",
                    VatNumber = "",
                    ProvinceCode = "GE",
                    IdentityType = 0,
                    SubjectLegalTypeID = 1,
                    DocumentTypeID = 0,
                    Skype = "",
                    Twitter = "",
                    Facebook = ""
                }
            };

            // Call WebAPi
            var apiResponse = Controller.PutCustomerCore(data, false);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PutCustomerArea_UPDATE_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutCustomerArea");
            var UserAuthData = new UserAuthData { Login = "10778952@aruba.it", Password = "123456789Ab!", CompanyCode = "Aruba" };

            // Authenticate login & get token
            var respAuth = Authenticate(UserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);


            //Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.ModifiedCustomer>();
            var customer = MockupFactory.GetFakeModifiedCustomerArea();
            customer.ContactData.CountryCode = "IT";
            customer.CustomerCode = "10859928";
            apiRequest.Body = customer;


            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());
            // ModifiedCustomer modifiedCustomer = new ModifiedCustomer();
            // modifiedCustomer.CustomerCode = "10851844";
            // modifiedCustomer.CompanyCode = "Aruba";
            // modifiedCustomer.ContactData = new ModifiedCustomerContactData();
            // // string model = "{\"LegalEntity\":2,\"CustomerCode\":\"10851833\",\"Name\":\"Ticce\",\"Surname\":\"Tebba\",\"BusinessName\":null,\"BirthDate\":\"1900-01-01T00:00:00\",\"Gender\":109,\"ResidenceAddress\":{\"StateProvinceCode\":\"AN\",\"StreetAddress\":\"Modificato3\",\"PostalCode\":\"11111\",\"StreetNumber\":null,\"StateProvince\":\"AN\",\"CountryCode\":\"IT\",\"CityCode\":\"A769\",\"City\":\"Belvedere Ostrense\"},\"VatNumber\":\"69238137215\",\"TaxCode\":\"TBBTCC68L04L568W\",\"OriginalVatNumber\":\"69238137215\",\"OriginalTaxCode\":\"TBBTCC68L04L568W\",\"Phone\":{\"Prefix\":\"+39\",\"Number\":\"1111111\"},\"Mobile\":{\"Prefix\":\"+39\",\"Number\":\"1111111\"},\"Fax\":{\"Prefix\":\"+39\",\"Number\":\"\"},\"Email\":\"d.profilo@fastcode.it\",\"ConfirmEmail\":\"d.profilo@fastcode.it\",\"Twitter\":null,\"Facebook\":null,\"Skype\":null,\"IdentificationDocumentNumber\":null,\"IdentificationDocumentCertificationAuthority\":null,\"IdentificationDocumentValidFromDate\":null,\"IdentificationDocumentValidToDate\":null,\"CertifiedEmail\":null,\"Province\":null,\"SecondaryEmail\":null,\"ProvinceCode\":null,\"DocumentTypeID\":null,\"Device\":null,\"CustomerDomains\":[],\"RedirectUri\":null}";
            // modifiedCustomer.ContactData.City = "Castenaso";
            // modifiedCustomer.ContactData.FirstName = "Rimimma";
            // modifiedCustomer.ContactData.LastName = "Leffi";
            // modifiedCustomer.ContactData.Gender = 'F';
            // modifiedCustomer.ContactData.StreetAddress = "Modificato3";
            // modifiedCustomer.ContactData.ZipCode = "11111";
            // modifiedCustomer.ContactData.VatNumber = "51292243782";
            // modifiedCustomer.ContactData.Email = "d.profilo@fastcode.it";
            // modifiedCustomer.ContactData.FiscalCode = "LFFRMM55D60I234W";
            // //modifiedCustomer.LegaleRepresentative.SubjectLegalTypeID= 2;
            // modifiedCustomer.ContactData.PhoneNumber = new DTO.PhoneNumber();
            // modifiedCustomer.ContactData.PhoneNumber.Prefix = "39";
            // modifiedCustomer.ContactData.PhoneNumber.Number = "1111111";
            //// modifiedCustomer.LegaleRepresentative.FiscalCode = "LFFRMM55D60I234W";
            //// modifiedCustomer.LegaleRepresentative.VatNumber1 = "51292243782";
            //// modifiedCustomer.LegaleRepresentative.VatNumber2 = "51292243782";
            //modifiedCustomer.ContactData.MobilePhoneNumber= new DTO.PhoneNumber();
            // modifiedCustomer.ContactData.MobilePhoneNumber.Prefix = "+39";
            // modifiedCustomer.ContactData.MobilePhoneNumber.Number = "1111111";
            // // modifiedCustomer.LegaleRepresentative.PhoneNumber.Prefix = "+39";
            // // modifiedCustomer.LegaleRepresentative.PhoneNumber.Number = "1111111";
            // modifiedCustomer.ContactData.CityCode = "C292";
            // modifiedCustomer.ContactData.CountryCode = "IT";
            // modifiedCustomer.ContactData.Province = "BO";
            // modifiedCustomer.ContactData.ProvinceCode = "BO";








            // Call WebAPi
            var apiResponse = Controller.PutCustomerArea(apiRequest.Body, false);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void POST_CUSTOMER_REGISTER_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostCustomer");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSolOperator);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.Customer>();
            apiRequest.Body = MockupFactory.GetFakeCustomer();

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PostCustomer(apiRequest.Body, false);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void POST_SIMPLE_CUSTOMER_REGISTER_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostSimpleCustomer");

            var UserAuthData = new UserAuthData { Login = "admin-cart@aruba.it", Password = "123aruba", CompanyCode = "Aruba" };

            // Authenticate login & get token
            var respAuth = Authenticate(UserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.SimpleCustomer>();
            apiRequest.Body = MockupFactory.GetFakeSimpleCustomer();

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PostSimpleCustomer(apiRequest.Body);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void POST_SIMPLE_CUSTOMER_REGISTER_KO_MOBILEPHONE_EMPTY()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostSimpleCustomer");

            var UserAuthData = new UserAuthData { Login = "admin-cart@aruba.it", Password = "aruba123", CompanyCode = "Aruba" };

            // Authenticate login & get token
            var respAuth = Authenticate(UserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.SimpleCustomer>();
            apiRequest.Body = MockupFactory.GetFakeSimpleCustomer();

            apiRequest.Body.MobilePhoneNumber = "";

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PostSimpleCustomer(apiRequest.Body);
            Assert.IsFalse(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void POST_SIMPLE_CUSTOMER_REGISTER_KO_MOBILEPHONE_NOTNUMERIC()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostSimpleCustomer");

            var UserAuthData = new UserAuthData { Login = "admin-cart@aruba.it", Password = "aruba123", CompanyCode = "Aruba" };

            // Authenticate login & get token
            var respAuth = Authenticate(UserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.SimpleCustomer>();
            apiRequest.Body = MockupFactory.GetFakeSimpleCustomer();

            apiRequest.Body.MobilePhoneNumber = "AS";

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PostSimpleCustomer(apiRequest.Body);
            Assert.IsFalse(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void POST_SIMPLE_CUSTOMER_REGISTER_KO_MOBILEPHONE_WRONGLENGHT()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostSimpleCustomer");

            var UserAuthData = new UserAuthData { Login = "admin-cart@aruba.it", Password = "aruba123", CompanyCode = "Aruba" };

            // Authenticate login & get token
            var respAuth = Authenticate(UserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.SimpleCustomer>();
            apiRequest.Body = MockupFactory.GetFakeSimpleCustomer();

            apiRequest.Body.MobilePhoneNumber = "38931357311111";

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PostSimpleCustomer(apiRequest.Body);
            Assert.IsFalse(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void POST_CUSTOMER_REGISTER_KO_VALIDATE()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PostCustomer");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.Customer>();

            apiRequest.Body.ContactData = new DTO.CustomerContactData();
            apiRequest.Body.ContactData.SubjectLegalTypeID = 1;

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(!apiResponseValidate.Success, "Web api pass validation!");

            // Call WebAPi
            //var apiResponse = Controller.PostCustomer(apiRequest.Body, false);
            //Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_PREFERENCES_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPreferences");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            //var apiRequest = GetDefaultApiRequest();

            // prepare data
            //var customerId = 1667307;
            var customerCode = "SC-0000001135";

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetPreferences(customerCode);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void POST_PREFERENCES_OK()
        {
            //var customerId = 1667307;
            var customerCode = "SC-0000001135";
            var parameterIndex = 0;

            // Configure controller
            ConfigureController(HttpMethod.Get, "PostPreferences");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponseGet = Controller.GetPreferences(customerCode);
            Assert.IsTrue(apiResponseGet.Success, "Web api error(GetPreferences before update): {0}", apiResponseGet.ResultMessage);

            if (apiResponseGet.Body.Count <= 0)
                return;

            var oldValue = apiResponseGet.Body[parameterIndex].Value;
            var newValue = "newValue";

            // Prepare ApiRequest
            var apiRequest = new ApiRequest<DTO.CustomerPreferences>()
            {
                Body = new DTO.CustomerPreferences()
                {
                    CustomerCode = customerCode,
                    CustomerPreferenceValues = new List<DTO.CustomerPreferenceValue>
                    {
                        new DTO.CustomerPreferenceValue()
                        {
                            Key = apiResponseGet.Body[parameterIndex].Key,
                            Value = newValue
                        }
                    }
                }
            };

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponsePost = Controller.PostPreferences(apiRequest.Body);
            Assert.IsTrue(apiResponsePost.Success, "Web api error: {0}", apiResponsePost.ResultMessage);

            apiResponseGet = Controller.GetPreferences(customerCode);
            Assert.IsTrue(apiResponseGet.Success, "Web api error(GetPreferences after update): {0}", apiResponseGet.ResultMessage);

            if (apiResponseGet.Body.Count <= 0)
                return;

            Assert.IsTrue(apiResponseGet.Body[parameterIndex].Value == oldValue, "Web api error: wrong value after update.");

            apiRequest = new ApiRequest<DTO.CustomerPreferences>()
            {
                Body = new DTO.CustomerPreferences()
                {
                    CustomerCode = customerCode,
                    CustomerPreferenceValues = new List<DTO.CustomerPreferenceValue>
                    {
                        new DTO.CustomerPreferenceValue()
                        {
                            Key = apiResponseGet.Body[parameterIndex].Key,
                            Value = oldValue
                        }
                    }
                }
            };

            // Validate parameter
            apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            apiResponsePost = Controller.PostPreferences(apiRequest.Body);
            Assert.IsTrue(apiResponsePost.Success, "Web api error: {0}", apiResponsePost.ResultMessage);
        }


        [TestMethod]
        public void POST_PREFERENCES_KO_VALIDATE()
        {
            // var customerId = 1667307;
            string customerCode = "SC-0000001135";
            var newValue = "newValue";

            // Configure controller
            ConfigureController(HttpMethod.Get, "PostPreferences");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);


            // Prepare ApiRequest
            var apiRequest = new ApiRequest<DTO.CustomerPreferences>()
            {
                Body = new DTO.CustomerPreferences()
                {
                    CustomerCode = customerCode,
                    CustomerPreferenceValues = new List<DTO.CustomerPreferenceValue>
                    {
                        new DTO.CustomerPreferenceValue()
                        {
                            Key = "NOT_EXISTING_KEY",
                            Value = newValue
                        }
                    }
                }
            };

            // Validate parameter
            var apiResponseValidate = ValidateParameter(apiRequest.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PostPreferences(apiRequest.Body);
            Assert.IsFalse(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        //[TestMethod]
        //public void GET_CUSTOMER_LANGUAGE()
        //{

        //    //1020984	EN
        //    //1667307	PL
        //    //2694581	IT

        //    //1	it
        //    //2	en
        //    //3	es
        //    //4	de
        //    //5	fr
        //    //6	cs
        //    //7	pl
        //    //8	hu
        //    //9	sk

        //    CUST_ReadModelInterface readModel = new CUST_ReadModelInterface(DefaultCompanyCodeWebSol);

        //    Assert.AreEqual(readModel.GetCustomerLanguageId(1020984), 2);
        //    Assert.AreEqual(readModel.GetCustomerLanguageId(1667307), 7);
        //    Assert.AreEqual(readModel.GetCustomerLanguageId(2694581), 1);
        //    // Default
        //    Assert.AreEqual(readModel.GetCustomerLanguageId(49738), 1);
        //    // Brand
        //    Assert.AreEqual(readModel.GetBrandDefaultLanguageId(1), 1);


        //}

        [TestMethod]
        public void GET_CUSTOMERS_SUMMARY_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomers");

            DefaultUserAuthData.Login = "10775375@aruba.it";
            DefaultUserAuthData.Password = "T10775375@aruba.it";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            //var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyIDWebSol, DefaultContextUserNameWebSol, DefaultRequiredRoleWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi

            const string customerCode = "10853446"; // 992; //14544 //
            string serviceTypes = "7,61,11,1,2,6,2,20,21,22,13,14,15,6,5,9,91";

            //System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            //sw.Start();

            var apiResponse = Controller.GetCustomerSummary(customerCode, serviceTypes);

            //sw.Stop();
            //Console.WriteLine("Milli" + sw.ElapsedMilliseconds);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);



        }

        [TestMethod]
        public void POST_NEW_EMAIL_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostNewEmail");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.MailboxData>();
            apiRequest.Body = new DTO.MailboxData
            {
                Email = "111wwwwwwAAAAA",
                Password = new SecureString("111aaaaaa2"), //"3Eq70Q9R8icq8pg3czsDhg==",//"111aaaaaa2",
                OrderId = 34088752,
                CreateMailbox = false
            };

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PostNewEmail(apiRequest.Body);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void POST_NEW_LOGIN_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostNewLogin");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.CreateLogin>();
            var pw = new SecureString();
            pw.SecureData = "3Eq70Q9R8icq8pg3czsDhg==";

            apiRequest.Body = new DTO.CreateLogin
            {
                GeneratePassword = false,
                Password = pw // "3Eq70Q9R8icq8pg3czsDhg==",//"111aaaaaa2",
            };

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PostNewLogin(apiRequest.Body);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void POST_NEW_LOGIN_ADMIN_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostNewLogin");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<DTO.CreateLogin>();
            var pw = new SecureString();
            pw.SecureData = "3Eq70Q9R8icq8pg3czsDhg==";

            apiRequest.Body = new DTO.CreateLogin
            {
                GeneratePassword = false,
                Password = pw // "3Eq70Q9R8icq8pg3czsDhg==",//"111aaaaaa2",
            };

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PostNewLoginAdmin(apiRequest.Body);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void Check_If_CodFisc_Has_Spid()
        {
            var authCred = new DTO.UserAuthData
            {
                Login = "admin-cart@aruba.it",
                Password = "123aruba",
                CompanyCode = "ARUBA"
            };
            //DefaultUserAuthData.Login = "10770351@aruba.it";
            //DefaultUserAuthData.Password = "123456Ab!!";

            // Configure controller
            ConfigureController(HttpMethod.Get, "IsCodFiscHasSpid");

            // Authenticate login & get token
            var respAuth = Authenticate(authCred);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.IsCodFiscHasSpid("76315135673");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void GET_GetInfoFromFreeMailPasswordResetToken_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetInfoFromFreeMailPasswordResetToken");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            //var respAuth = Authenticate(DefaultLoginWebSol, DefaultPasswordWebSol, DefaultCompanyIDWebSol, DefaultContextUserNameWebSol, DefaultRequiredRoleWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            string tokenToTest = "4Lj9r92b6FI3XlhZf8eYbhhSBbegdBpMjqCtlC0YLoeqaEnlLJe+UARbBH4B7468qkAmK8YvUstaG6I/R1sHgg==";

            var apiResponse = Controller.GetInfoFromFreeMailPasswordResetToken(tokenToTest);

            //sw.Stop();
            //Console.WriteLine("Milli" + sw.ElapsedMilliseconds);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }

        [TestMethod]
        public void GET_SECRET_QUESTIONS_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSecretQuestions");

            // Authenticate login & get token
            //var respAuth = Authenticate(DefaultUserAuthDataWebSolOperator);
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetSecretQuestions("aruba", "en");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void CHECK_MAILBOX_AVAILABILITY_OK()
        {
            ConfigureController(HttpMethod.Get, "CheckNewMailBoxAvailability");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var arubaMailbox = "125test125@aruba.it";

            var apiResponse = Controller.CheckNewMailBoxAvailability(arubaMailbox);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TEST_PUT_RELOCATE_LOGIN_ANAGRAFICA_OK()
        {
            ConfigureController(HttpMethod.Get, "PutRelocateLoginAnagrafica");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);


            var apiResponse = Controller.PutRelocateLoginAnagrafica(new Aruba.Business.DTO.RelocateLoginAnagraficaRequest() { NewIDAnagrafica = 6480082 });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void TEST_ValidateVatNumberVIES_OK()
        {
            ConfigureController(HttpMethod.Get, "ValidateVatNumberVIES");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            string vatNumber = "EL040002976";
            string countryCode = "GR";
            var apiResponse = Controller.ValidateVatNumberVIES(countryCode, vatNumber);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            vatNumber = "ATU67057613";
            countryCode = "AT";
            apiResponse = Controller.ValidateVatNumberVIES(countryCode, vatNumber);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            vatNumber = "U67057613";
            countryCode = "AT";
            apiResponse = Controller.ValidateVatNumberVIES(countryCode, vatNumber);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            vatNumber = " FR 76491904546 ";
            countryCode = "FR";
            apiResponse = Controller.ValidateVatNumberVIES(countryCode, vatNumber);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }



        [TestMethod]
        public void GET_CUSTOMERS_LANGUAGE_OLDARCH_OK()
        {
            ConfigureController(HttpMethod.Get, "Get");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            var CustomerCode = "6481336";

            // Call WebAPi
            var apiResponse = Controller.Get(CustomerCode, DefaultCompanyCode);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            var apiResponse2 = Controller.GetCustomerLanguage(apiResponse.Body.CustomerCode);
            Assert.IsTrue(apiResponse2.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void GET_GetVatNumberInfo_OK()
        {
            ConfigureController(HttpMethod.Get, "Get");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            var CustomerCode = "6484666";

            // Call WebAPi
            var apiResponse = Controller.GetVatNumberInfo(CustomerCode);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }

        #region PutServiceBillingData
        [TestMethod]
        public void Test_PutServiceBillingData_OK()
        {
            var authCred = new DTO.UserAuthData
            {
                Login = "admin-cart@aruba.it",
                Password = "123aruba",
                CompanyCode = "ARUBA"
            };

            ConfigureController(HttpMethod.Post, "PutServiceBillingData");

            var serviceBillingData = new DTO.ServiceBillingData
            {
                Name = "Danilo",
                Surname = "Desole",
                Email = "d.desole@fastcode.it",
                CustomerId = 6485370,
                BillingDataId = 5212260,
                Address = "Via G. Matteotti, 29",
                City = "Carate B.za",
                ZipCode = "20841",
                Province = "MB",
                Country = "IT",
                PhoneNumber = "+393892098551",
                FiscalCode = "DSLDNL91S25B729X"
            };

            // Authenticate login & get token
            var respAuth = Authenticate(authCred);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.PutServiceBillingData(serviceBillingData);
            // Test result
            Assert.IsTrue(apiResponse.Success, "WebApi error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PutServiceBillingData_KO_CUSTOMERID_NOTVALID()
        {
            var authCred = new DTO.UserAuthData
            {
                Login = "admin-cart@aruba.it",
                Password = "123aruba",
                CompanyCode = "ARUBA"
            };

            ConfigureController(HttpMethod.Post, "PutServiceBillingData");

            var serviceBillingData = new DTO.ServiceBillingData
            {
                CustomerId = 0,
                BillingDataId = 5212260
            };

            // Authenticate login & get token
            var respAuth = Authenticate(authCred);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.PutServiceBillingData(serviceBillingData);

            // Test result
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultMessage == MessageCodesCustomer.PUT_CUSTOMER_SERVICEBILLINGDATA_CUSTOMERID_NOTVALID.Message);
        }

        [TestMethod]
        public void Test_PutServiceBillingData_KO_BILLINGDATAID_NOTVALID()
        {
            var authCred = new DTO.UserAuthData
            {
                Login = "admin-cart@aruba.it",
                Password = "123aruba",
                CompanyCode = "ARUBA"
            };

            ConfigureController(HttpMethod.Post, "PutServiceBillingData");

            var serviceBillingData = new DTO.ServiceBillingData
            {
                CustomerId = 10,
                BillingDataId = 0
            };

            // Authenticate login & get token
            var respAuth = Authenticate(authCred);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.PutServiceBillingData(serviceBillingData);

            // Test result
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultMessage == MessageCodesCustomer.PUT_CUSTOMER_SERVICEBILLINGDATA_BILLINGDATAID_NOTVALID.Message);
        }

        [TestMethod]
        public void Test_PutServiceBillingData_KO_MissingField()
        {
            var authCred = new DTO.UserAuthData
            {
                Login = "admin-cart@aruba.it",
                Password = "123aruba",
                CompanyCode = "ARUBA"
            };

            ConfigureController(HttpMethod.Post, "PutServiceBillingData");

            var serviceBillingData = new DTO.ServiceBillingData
            {
                CustomerId = 10,
                BillingDataId = 5212260,
                Surname = "Desole"
            };

            // Authenticate login & get token
            var respAuth = Authenticate(authCred);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.PutServiceBillingData(serviceBillingData);

            // Test result
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultMessage == string.Format(MessageCodesCustomer.PUT_CUSTOMER_SERVICEBILLINGDATA_NULL_FIELD.Message, "Address"));
        }

        [TestMethod]
        public void Test_PutServiceBillingData_KO_BILLINGDATA_CUSTOMER_NOT_MATCH()
        {
            var authCred = new DTO.UserAuthData
            {
                Login = "admin-cart@aruba.it",
                Password = "123aruba",
                CompanyCode = "ARUBA"
            };

            ConfigureController(HttpMethod.Post, "PutServiceBillingData");

            var serviceBillingData = new DTO.ServiceBillingData
            {
                Name = "Danilo",
                Surname = "Desole",
                Email = "d.desole@fastcode.it",
                CustomerId = 12,
                BillingDataId = 5212260,
                Address = "ia G. Matteotti, 29",
                City = "Carate B.za",
                ZipCode = "20841",
                Province = "MB",
                Country = "IT",
                PhoneNumber = "+393892098551"
            };

            // Authenticate login & get token
            var respAuth = Authenticate(authCred);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.PutServiceBillingData(serviceBillingData);

            // Test result
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultMessage == MessageCodesCustomer.PUT_CUSTOMER_SERVICEBILLINGDATA_BILLINGDATA_CUSTOMER_NOT_MATCH.Message);
        }

        [TestMethod]
        public void Test_PutServiceBillingData_KO_VAT_EXISTS()
        {
            var authCred = new DTO.UserAuthData
            {
                Login = "admin-cart@aruba.it",
                Password = "123aruba",
                CompanyCode = "ARUBA"
            };

            ConfigureController(HttpMethod.Post, "PutServiceBillingData");

            var serviceBillingData = new DTO.ServiceBillingData
            {
                Name = "Danilo",
                Surname = "Desole",
                Email = "d.desole@fastcode.it",
                CustomerId = 6485370,
                BillingDataId = 5212260,
                Address = "ia G. Matteotti, 29",
                City = "Carate B.za",
                ZipCode = "20841",
                Province = "MB",
                Country = "EG",
                PhoneNumber = "+393892098551",
                VatNumber = "EG01573850516",
                FiscalCode = "DSLDNL91S25B729X"
            };

            // Authenticate login & get token
            var respAuth = Authenticate(authCred);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.PutServiceBillingData(serviceBillingData);

            // Test result
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue((apiResponse.ResultMessage == MessageCodesCustomer.VLD_CUSTOMER_DATA_TAXCODE_ALREADY_EXISTS.Message));

            var serviceBillingData2 = new DTO.ServiceBillingData
            {
                Name = "Danilo",
                Surname = "Desole",
                Email = "d.desole@fastcode.it",
                CustomerId = 6485370,
                BillingDataId = 5212260,
                Address = "ia G. Matteotti, 29",
                City = "Carate B.za",
                ZipCode = "20841",
                Province = "MB",
                Country = "EG",
                PhoneNumber = "+393892098551",
                VatNumber = "01573850516",
                FiscalCode = "DSLDNL91S25B729X"
            };

            // Call WebAPi
            var apiResponse2 = Controller.PutServiceBillingData(serviceBillingData2);

            // Test result
            Assert.IsFalse(apiResponse2.Success);
            Assert.IsTrue((apiResponse2.ResultMessage == MessageCodesCustomer.VLD_CUSTOMER_DATA_TAXCODE_ALREADY_EXISTS.Message));
        }

        [TestMethod]
        public void Test_PutServiceBillingData_OK_VAT_UPD()
        {
            var authCred = new DTO.UserAuthData
            {
                Login = "admin-cart@aruba.it",
                Password = "123aruba",
                CompanyCode = "ARUBA"
            };

            ConfigureController(HttpMethod.Post, "PutServiceBillingData");

            var serviceBillingData = new DTO.ServiceBillingData
            {
                Name = "Danilo",
                Surname = "Desole",
                Email = "d.desole@fastcode.it",
                CustomerId = 6485370,
                BillingDataId = 5212260,
                Address = "ia G. Matteotti, 29",
                City = "Carate B.za",
                ZipCode = "20841",
                Province = "MB",
                Country = "IT",
                PhoneNumber = "+393892098551",
                VatNumber = "0101000012",
                FiscalCode = "DSLDNL91S25B729X"
            };

            // Authenticate login & get token
            var respAuth = Authenticate(authCred);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.PutServiceBillingData(serviceBillingData);
            // Test result
            Assert.IsTrue(apiResponse.Success);
        }
        #endregion

        #region PutServiceOwnerData

        [TestMethod]
        public void Test_PutServiceOwnerData_OK()
        {
            var authCred = new DTO.UserAuthData
            {
                Login = "admin-cart@aruba.it",
                Password = "123aruba",
                CompanyCode = "ARUBA"
            };

            ConfigureController(HttpMethod.Post, "PutServiceOwnerData");

            var serviceOwnerData = new DTO.ServiceOwnerData
            {
                Name = "Danilo",
                Surname = "Desole",
                Email = "d.desole@fastcode.it",
                CustomerId = 6485370,
                Address = "Via G. Matteotti, 29",
                City = "Carate B.za",
                ZipCode = "20841",
                Province = "MB",
                Country = "IT",
                Nationality = "IT",
                PhoneNumber = "+393892098551",
                FiscalCode = "DSLDNL91S25B729X"
            };

            // Authenticate login & get token
            var respAuth = Authenticate(authCred);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.PutServiceOwnerData(serviceOwnerData);
            // Test result
            Assert.IsTrue(apiResponse.Success);
        }

        [TestMethod]
        public void Test_PutServiceOwnerData_KO_CUSTOMERID_NOTVALID()
        {
            var authCred = new DTO.UserAuthData
            {
                Login = "admin-cart@aruba.it",
                Password = "123aruba",
                CompanyCode = "ARUBA"
            };

            ConfigureController(HttpMethod.Post, "PutServiceOwnerData");

            var serviceOwnerData = new DTO.ServiceOwnerData
            {
                CustomerId = 0,
                OwnerDataId = 5039679
            };

            // Authenticate login & get token
            var respAuth = Authenticate(authCred);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.PutServiceOwnerData(serviceOwnerData);

            // Test result
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultMessage == MessageCodesCustomer.PUT_CUSTOMER_SERVICEOWNERDATA_CUSTOMERID_NOTVALID.Message);
        }

        [TestMethod]
        public void Test_PutServiceOwnerData_KO_OWNERDATAID_NOTVALID()
        {
            var authCred = new DTO.UserAuthData
            {
                Login = "admin-cart@aruba.it",
                Password = "123aruba",
                CompanyCode = "ARUBA"
            };

            ConfigureController(HttpMethod.Post, "PutServiceOwnerData");

            var serviceOwnerData = new DTO.ServiceOwnerData
            {
                CustomerId = 10,
                OwnerDataId = 0
            };

            // Authenticate login & get token
            var respAuth = Authenticate(authCred);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.PutServiceOwnerData(serviceOwnerData);

            // Test result
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultMessage == MessageCodesCustomer.PUT_CUSTOMER_SERVICEOWNERDATA_OWNERDATAID_NOTVALID.Message);
        }

        [TestMethod]
        public void Test_PutServiceOwnerData_KO_MissingField()
        {
            var authCred = new DTO.UserAuthData
            {
                Login = "admin-cart@aruba.it",
                Password = "123aruba",
                CompanyCode = "ARUBA"
            };

            ConfigureController(HttpMethod.Post, "PutServiceOwnerData");

            var serviceOwnerData = new DTO.ServiceOwnerData
            {
                CustomerId = 10,
                OwnerDataId = 5039679,
                Surname = "Desole"
            };

            // Authenticate login & get token
            var respAuth = Authenticate(authCred);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.PutServiceOwnerData(serviceOwnerData);

            // Test result
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultMessage == string.Format(MessageCodesCustomer.PUT_CUSTOMER_SERVICEOWNERDATA_NULL_FIELD.Message, "Address"));
        }

        [TestMethod]
        public void Test_PutServiceOwnerData_KO_OWNERDATA_CUSTOMER_NOT_MATCH()
        {
            var authCred = new DTO.UserAuthData
            {
                Login = "admin-cart@aruba.it",
                Password = "123aruba",
                CompanyCode = "ARUBA"
            };

            ConfigureController(HttpMethod.Post, "PutServiceOwnerData");

            var serviceOwnerData = new DTO.ServiceOwnerData
            {
                Name = "Danilo",
                Surname = "Desole",
                Email = "d.desole@fastcode.it",
                CustomerId = 12,
                OwnerDataId = 5039679,
                Address = "ia G. Matteotti, 29",
                City = "Carate B.za",
                ZipCode = "20841",
                Province = "MB",
                Country = "IT",
                Nationality = "IT",
                PhoneNumber = "+393892098551"
            };

            // Authenticate login & get token
            var respAuth = Authenticate(authCred);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.PutServiceOwnerData(serviceOwnerData);

            // Test result
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultMessage == MessageCodesCustomer.PUT_CUSTOMER_SERVICEOWNERDATA_OWNERDATA_CUSTOMER_NOT_MATCH.Message);
        }

        [TestMethod]
        public void Test_PutServiceOwnerData_KO_VAT_EXISTS()
        {
            var authCred = new DTO.UserAuthData
            {
                Login = "admin-cart@aruba.it",
                Password = "123aruba",
                CompanyCode = "ARUBA"
            };

            ConfigureController(HttpMethod.Post, "PutServiceOwnerData");

            var serviceOwnerData = new DTO.ServiceOwnerData
            {
                Name = "Danilo",
                Surname = "Desole",
                Email = "d.desole@fastcode.it",
                CustomerId = 6485370,
                Address = "ia G. Matteotti, 29",
                City = "Carate B.za",
                ZipCode = "20841",
                Province = "MB",
                Country = "EG",
                Nationality = "IT",
                PhoneNumber = "+393892098551",
                VatNumber = "EG01573850516",
            };

            // Authenticate login & get token
            var respAuth = Authenticate(authCred);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.PutServiceOwnerData(serviceOwnerData);

            // Test result
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue((apiResponse.ResultMessage == MessageCodesCustomer.VLD_CUSTOMER_DATA_TAXCODE_ALREADY_EXISTS.Message));

            var serviceOwnerData2 = new DTO.ServiceOwnerData
            {
                Name = "Danilo",
                Surname = "Desole",
                Email = "d.desole@fastcode.it",
                CustomerId = 6485370,
                Address = "ia G. Matteotti, 29",
                City = "Carate B.za",
                ZipCode = "20841",
                Province = "MB",
                Country = "EG",
                Nationality = "IT",
                PhoneNumber = "+393892098551",
                VatNumber = "01573850516",
            };

            // Call WebAPi
            var apiResponse2 = Controller.PutServiceOwnerData(serviceOwnerData2);

            // Test result
            Assert.IsFalse(apiResponse2.Success);
            Assert.IsTrue((apiResponse2.ResultMessage == MessageCodesCustomer.VLD_CUSTOMER_DATA_TAXCODE_ALREADY_EXISTS.Message));
        }
        #endregion

        [TestMethod]
        public void IS_FISCALCODE_VALID_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "IsFiscalCodeValid");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            var fiscalCodeValidationData = new DTO.FiscalCodeValidationData
            {
                CountryCode = "IT",
                FiscalCode = "SFFRCR00A43M151X",
                Name = "",
                Surname = "Sofficosi",
                SubjectLegalType = DTO.Enums.SubjectLegalType.IndividualBusiness,
                NoName=true
            };

            var apiResponse = Controller.IsFiscalCodeValid(fiscalCodeValidationData.FiscalCode, fiscalCodeValidationData.Name, fiscalCodeValidationData.Surname, fiscalCodeValidationData.CountryCode, (int)fiscalCodeValidationData.SubjectLegalType, fiscalCodeValidationData.CheckExistence,fiscalCodeValidationData.NoName);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            fiscalCodeValidationData = new DTO.FiscalCodeValidationData
            {
                CountryCode = "AT",
                FiscalCode = "ATU99999999",
                Name = "ilaria",
                Surname = "borgnoli",
                SubjectLegalType = DTO.Enums.SubjectLegalType.Other
            };

            apiResponse = Controller.IsFiscalCodeValid(fiscalCodeValidationData.FiscalCode, fiscalCodeValidationData.Name, fiscalCodeValidationData.Surname, fiscalCodeValidationData.CountryCode, (int)fiscalCodeValidationData.SubjectLegalType, fiscalCodeValidationData.CheckExistence);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            fiscalCodeValidationData = new DTO.FiscalCodeValidationData
            {
                CountryCode = "AT",
                FiscalCode = "ATU99999999U",
                Name = "ilaria",
                Surname = "borgnoli",
                SubjectLegalType = DTO.Enums.SubjectLegalType.Other
            };

            apiResponse = Controller.IsFiscalCodeValid(fiscalCodeValidationData.FiscalCode, fiscalCodeValidationData.Name, fiscalCodeValidationData.Surname, fiscalCodeValidationData.CountryCode, (int)fiscalCodeValidationData.SubjectLegalType, fiscalCodeValidationData.CheckExistence);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

            fiscalCodeValidationData = new DTO.FiscalCodeValidationData
            {
                CountryCode = "AT",
                FiscalCode = "SI9999999",
                Name = "ilaria",
                Surname = "borgnoli",
                SubjectLegalType = DTO.Enums.SubjectLegalType.Other
            };

            apiResponse = Controller.IsFiscalCodeValid(fiscalCodeValidationData.FiscalCode, fiscalCodeValidationData.Name, fiscalCodeValidationData.Surname, fiscalCodeValidationData.CountryCode, (int)fiscalCodeValidationData.SubjectLegalType, fiscalCodeValidationData.CheckExistence);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }

        [TestMethod]
        public void IS_FISCALCODE_VALID_VAT_SI_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "IsFiscalCodeValid");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            var fiscalCodeValidationData = new DTO.FiscalCodeValidationData
            {
                CountryCode = "SI",
                FiscalCode = "SI9999R999",
                Name = "ilaria",
                Surname = "borgnoli",
                SubjectLegalType = DTO.Enums.SubjectLegalType.Other
            };

            var apiResponse = Controller.IsFiscalCodeValid(fiscalCodeValidationData.FiscalCode, fiscalCodeValidationData.Name, fiscalCodeValidationData.Surname, fiscalCodeValidationData.CountryCode, (int)fiscalCodeValidationData.SubjectLegalType, fiscalCodeValidationData.CheckExistence);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }

        [TestMethod]
        public void GET_CUSTOMER_SERVICES_BY_SERVICE_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomerServices");

            // Authenticate login & get token
            //DefaultUserAuthData.Login = "24884@aruba.it";
            //DefaultUserAuthData.Password = "123aruba";
            DefaultUserAuthData.Login = "10770351@aruba.it";
            DefaultUserAuthData.Password = "123456Ab!!";

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            //var apiResponse = Controller.GetCustomerServices((int)Aruba.Business.ReadModel.Enums.ServiceTypes.ADSL);
            var apiResponse = Controller.GetCustomerServices((int)Aruba.Business.ReadModel.Enums.ServiceTypes.Fiber);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_ISFISCALCODEVALID_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "IsVatNumberValid");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "3041926@aruba.it";
            DefaultUserAuthData.Password = "123aruba";

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.IsVatNumberValid("00000001255", "IT", null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void CheckCustomerCertifiedServices_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "CheckCustomerCertifiedServices");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "10853612@aruba.it";// "6267020@aruba.it"; 10853612@aruba.it 123456Aruba!
            DefaultUserAuthData.Password = "123456Aruba!"; // "123aruba";

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.CheckCustomerCertifiedServices();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetCustomerDomains_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomerDomains");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "10769029@aruba.it";
            DefaultUserAuthData.Password = "Aruba123456!";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            GetCustomerDomains();
        }

        [TestMethod]
        public void CustomerDomainsAlign_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "CustomerDomainsAlign");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "10770151@aruba.it";
            DefaultUserAuthData.Password = "@123Aruba@";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            ApiResponse<List<CustomerDomainsResponse>> apiGetDomainsResponse = new ApiResponse<List<CustomerDomainsResponse>>();
            //Assert.IsTrue(apiGetDomainsResponse.Body.Any(), "Response body is empty");

            apiGetDomainsResponse = GetCustomerDomains();
            List<CustomerDomainsResponse> domains = new List<CustomerDomainsResponse>();
            //  string jsonDomains = "[{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5699233,\"Name\":\"checknewfoxlogin.eu\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704179,\"Name\":\"foxdomainsimple061923.com\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704225,\"Name\":\"foxarubadrivesslcheck062123.com\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704260,\"Name\":\"foxspaziounlimited06272023.com\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704285,\"Name\":\"foxcheckhstconfattiva062823.com\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704308,\"Name\":\"foxconversionetest07032023.com\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704309,\"Name\":\"foxtestconversion07032023.com\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704328,\"Name\":\"foxlinuxconversiontest07042023.com\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704337,\"Name\":\"foxcheckbatchmysqlftp05072023.com\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704338,\"Name\":\"foxbatchmysqlcheck07052023.com\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704487,\"Name\":\"foxchecklinux07132023.com\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704488,\"Name\":\"adriantest1.com\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704497,\"Name\":\"adriantest3.com\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704528,\"Name\":\"adriantest2.com\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704547,\"Name\":\"foxftpwinlnxcheck07202023.com\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704552,\"Name\":\"adriantest4.com\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704565,\"Name\":\"adriantest6.com\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704569,\"Name\":\"foxbatchcheck07242023.com\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704572,\"Name\":\"adriantest7.com\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704625,\"Name\":\"foxsimpledomaincheck072823.com\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704627,\"Name\":\"foxcheckrenwithconv072823.com\",\"Success\":false,\"Message\":null},{\"HasPec\":false,\"ConsentForPublishing\":null,\"TransferBlock\":false,\"Id\":5704629,\"Name\":\"foxdnsconversioncheck280723.com\",\"Success\":false,\"Message\":null}]";
            //   domains = JsonConvert.DeserializeObject<List<CustomerDomainsResponse>>(jsonDomains);
            domains = apiGetDomainsResponse.Body;

            //var firstCustomerDomainClone = Clone(apiGetDomainsResponse.Body.First());

            //apiGetDomainsResponse.Body.First().TransferBlock = !apiGetDomainsResponse.Body.First().TransferBlock;

            var apiAlignResponse = Controller.CustomerDomainsAlign(domains);
            Assert.IsTrue(apiAlignResponse.Success, "Web api error: {0}", apiAlignResponse.ResultMessage);
            Assert.IsTrue(apiAlignResponse.Body.ErrorsCount == 0, "Alignment has generated {0} error(s) trying to update {1} domains", apiAlignResponse.Body.ErrorsCount, apiGetDomainsResponse.Body.Count);

            apiGetDomainsResponse = GetCustomerDomains();

        //    var previouslyModifiedDomain = apiGetDomainsResponse.Body.FirstOrDefault(d => d.Id == firstCustomerDomainClone.Id);
        //    Assert.IsTrue(previouslyModifiedDomain.TransferBlock == !firstCustomerDomainClone.TransferBlock, "Change was not saved correctly");
        }

        [TestMethod]
        public void PostCustomerTitolareData_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCustomerTitolareData");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "10770335@aruba.it";
            DefaultUserAuthData.Password = "Test12345!";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            string codiceFiscale = "RBASLI80A41A390D";
            CustomerTitolareDataRequest customerTitolareDataRequest = new CustomerTitolareDataRequest
            {
                FiscalCode = codiceFiscale,
            };
            // Call WebAPi
            var apiResponse = Controller.GetCustomerTitolareData(customerTitolareDataRequest);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        [TestMethod]
        public void PostsetDatiTitolareById_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "SetCustomerTitolareDataById");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "10770335@aruba.it";
            DefaultUserAuthData.Password = "Test12345!";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            //string codiceFiscale = "TTTCTT59L54B760R";
            //string codiceIdTitolare = "1168559";
            PECTitolareData pECTitolareData = new PECTitolareData
            {
                AssignedTo = null,
                Cap = "92010",
                Cellulare = "+39 1111111111",
                CodiceFiscale = "RBASLI80A41A390D",
                Cognome = "Aruba",
                Email = "tommaso.miranda@consultant.aruba.it",
                Fax = "+39 ",
                FormaGiuridica = "1",
                IDRiferimentoEsterno = null,
                IDTitolare = "1168559",
                Indirizzo = "via dei templi 1",
                Loc = null,
                Nazione = null,
                Nome = "Isola",
                PartitaIva = "",
                Provincia = null,
                RagioneSociale = null,
                Telefono = "+39 1111111111",

            };
            // Call WebAPi
            var apiResponse = Controller.SetCustomerTitolareDataById(pECTitolareData);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PostsetDatiTitolareByIdMovingMailbox_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "SetCustomerTitolareDataByIdMovingMailbox");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "10770335@aruba.it";
            DefaultUserAuthData.Password = "Test12345!";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            string codiceFiscale = "TTTCTT59L54B760R";
            string codiceIdTitolare = "9917890";
            PECTitolareData pECTitolareData = new PECTitolareData
            {
                IDTitolare = codiceIdTitolare,
                CodiceFiscale = codiceFiscale,
            };
            // Call WebAPi
            var apiResponse = Controller.SetCustomerTitolareDataByIdMovingMailbox(pECTitolareData);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }



        //[TestMethod]
        //public void GetIdLoginByIdAnagrafica_OK()
        //{
        //    // Configure controller
        //    ConfigureController(HttpMethod.Get, "GetIdLoginByIdAnagrafica");

        //    // Authenticate login & get token
        //    DefaultUserAuthData.Login = "10770335@aruba.it";
        //    DefaultUserAuthData.Password = "Test12345!";
        //    var respAuth = Authenticate(DefaultUserAuthData);
        //    Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
        //    int idAnagrafica = 10848597;
        //    // Call WebAPi
        //    var apiResponse = Controller.GetIdLoginByIdAnagrafica(idAnagrafica);
        //    Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        //}

        //[TestMethod]
        //public void GetCustomerAreaServiceIdListByIdLogin_OK()
        //{
        //    // Configure controller
        //    ConfigureController(HttpMethod.Get, "GetIdLoginByIdAnagrafica");

        //    // Authenticate login & get token
        //    DefaultUserAuthData.Login = "10770335@aruba.it";
        //    DefaultUserAuthData.Password = "Test12345!";
        //    var respAuth = Authenticate(DefaultUserAuthData);
        //    Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
        //    List<int?> idsLogin = new List<int?>
        //    {
        //        10051129
        //    };
        //    // Call WebAPi
        //    var apiResponse = Controller.GetCustomerAreaServiceIdListByIdLogin(idsLogin);
        //    Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        //}

        //[TestMethod]
        //public void PostSetInvoiceData_OK()
        //{
        //    // Configure controller
        //    ConfigureController(HttpMethod.Get, "SetInvoiceData");

        //    // Authenticate login & get token
        //    DefaultUserAuthData.Login = "10770335@aruba.it";
        //    DefaultUserAuthData.Password = "Test12345!";
        //    var respAuth = Authenticate(DefaultUserAuthData);
        //    Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
        //    SetInvoicingDataRequest InvoicingDataRequest = PrepareDataInvoiceData();
        //    var apiResponse = Controller.SetInvoiceData(InvoicingDataRequest);
        //    // Call WebAPi
        //    Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        //}

        [TestMethod]
        public void PostAlignmentInvoiceData_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "AlignmentInvoiceData");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "10770335@aruba.it";
            DefaultUserAuthData.Password = "Test12345!";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            int idLogin = 10844403;
            // Call WebAPi
            var apiResponse =  Controller.AlignmentInvoiceData(idLogin);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        [TestMethod]
        public void PostAllineamentoInvoicingAllServicies_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "AllineamentoInvoicingAllServicies");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "10770335@aruba.it";
            DefaultUserAuthData.Password = "Test12345!";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            AnagraficaExtendedWithServices anagraficaExtendedWithServicesRequest =  new AnagraficaExtendedWithServices()
            {
                CodiceFiscale = "RBASLI80A41A390D",
                PartitaIva = "",
                oldFiscalCode = "RBASLI80A41A390D",
                oldVATNumber = "",
                CustomerCode = "9740928",
                oldCustomerType="1",
                updateAnagrafica = true
            };
            var apiResponse = Controller.AllineamentoInvoicingAllServicies(anagraficaExtendedWithServicesRequest);
            // Call WebAPi
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        private ApiResponse<List<CustomerDomainsResponse>> GetCustomerDomains()
        {
            var apiResponse = Controller.GetCustomerDomains();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            return apiResponse;
        }
        private SetInvoicingDataRequest PrepareDataInvoiceData()
        {
            return new SetInvoicingDataRequest()
            {
                AppName = "Unit Test",
                BypassOperation = null,
                ClientIP = "127.0.0.1",
                CustomerInvoiceIdentity = null,
                CustomerType = InvoiceCustomerType.Individual,
                IDCompany = 1,
                InvoiceData = new Aruba.Business.DTO.InvoiceData()
                {
                    Address = "fsdfsdsdfdf121",
                    BusinessName = null,
                    Cell = "+391111111111111",
                    City = "Sinnai",
                    CustomerType = InvoiceCustomerType.Individual,
                    Email = "a.caselli@fastcode.it",
                    Fax = null,
                    Firstname = "Lubbafuba",
                    FiscalCode = "MFFLBF80H65D969C",
                    IDCompany = 0,
                    IDServiceGroup = 0,
                    InvoicePec = null,
                    Login = "10770335@aruba.it",
                    LoginType = 1,
                    Phone = "+391111111111111",
                    PostalCode = "11111",
                    Province = "CA",
                    SdiCode = null,
                    State = "IT",
                    Surname = "Miffiliris",
                    VatCode = ""
                },
                InvoicePec = null,
                IsAutoRenew = false,
                Login = "10770335@aruba.it",
                Operator = "10770335@aruba.it",
                Orders = null,
                SdiCode = null,
                Services = new List<InvoiceDataService> {
                    new InvoiceDataService() {
                        CommercialContractCode= null,
                        IdService= 51384,
                        ServiceDescription= "SMS",
                        ServiceType= InvoiceServiceType.SMS
                            }
                },
                ThirdPartyInvoiceData = null,
            };
        }

        private static T Clone<T>(T source)
        {
            var serialized = JsonConvert.SerializeObject(source);
            return JsonConvert.DeserializeObject<T>(serialized);
        }

        private ApiResponse<Aruba.Business.ReadModel.Cerved.CompanyInfoCerved> GetCompanyDirectorSearch()
        {
            DTO.CervedSearchRequest input = new DTO.CervedSearchRequest();
            input.Query = "07211330159";

            var apiResponse = Controller.CompanyDirectoryCervedSearch(input);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            return apiResponse;
        }

        [TestMethod]
        public void Test_GetNormalizedPhoneNumbers_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetNormalizedPhoneNumbers");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new CustomerNormalizedPhoneNumbersRequest
            {
                Entries = new List<CustomerNormalizedPhoneNumbersRequest.Entry>
                {
                    new CustomerNormalizedPhoneNumbersRequest.Entry { EntryId = "", Number = "12345678" },
                    new CustomerNormalizedPhoneNumbersRequest.Entry { EntryId = null, Number = "12345678" },
                    new CustomerNormalizedPhoneNumbersRequest.Entry { EntryId = "PhoneNumber", Number = "+3912345678" },
                    new CustomerNormalizedPhoneNumbersRequest.Entry { EntryId = "MobilePhoneNumber", Number = "+39122222" },
                    new CustomerNormalizedPhoneNumbersRequest.Entry { EntryId = "FaxNumber_1", Number = "+113912345678" },
                    new CustomerNormalizedPhoneNumbersRequest.Entry { EntryId = "FaxNumber_2", Number = "+111112345678" },
                    new CustomerNormalizedPhoneNumbersRequest.Entry { EntryId = "FaxNumber_3", Number = null }
                }
            };

            // Call WebAPi
            var apiResponse = Controller.GetNormalizedPhoneNumbers(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}