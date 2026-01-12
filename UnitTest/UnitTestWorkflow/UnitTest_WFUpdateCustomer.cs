using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest.Common;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.DTO.Enums;
using UnitTest.Common.EF.ArubaCommSys;
using UnitTest.Common.EF.ArubaRegistry;
using System.Configuration;
using Aruba.Workflow.WebApi.Controllers.Customer;
using Aruba.Workflow.WebApi.Entities;
using System.Data.Entity;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFUpdateCustomer : UnitTest_Workflow_Base
    {

        [TestMethod]
        public void WFUpdateCustomer_COMMLANG_OK()
        {
            var customer = new DTO.CustomerInternal();
            customer.ContactData = new DTO.CustomerContactData();
 

            customer.ContactData.IdentityType = Aruba.Business.DTO.Enums.CustomerIdentityType.ShippingData;
            customer.ContactData.BirthCountryCode = "IT";
            customer.ContactData.BirthCity = "Padova";
            customer.ContactData.BirthProvinceCode = "G224";
            customer.ContactData.BirthCityCode = "G224";
            customer.ContactData.BirthDate = new System.DateTime(1970, 1, 1);
            customer.ContactData.CountryCode = "IT";
            customer.ContactData.City = "Padova";
            customer.ContactData.ProvinceCode = "G224";
            customer.ContactData.CityCode = "G224";
            customer.ContactData.StreetNumber = "12";
            customer.ContactData.StreetAddress = "VIA TONNARA 85";
            customer.ContactData.CityCode = "PD";
            customer.ContactData.CountryCode = "IT";
            customer.ContactData.VatNumber1 = null;
            customer.ContactData.Email = "asssssssssssssssssssss@fastcode.it";
            customer.ContactData.SecondaryEmail = null;
            customer.ContactData.SubjectLegalTypeID = 1;
            customer.ContactData.FaxNumber = new DTO.PhoneNumber() { Number = "1111111111", Prefix = "+48" };
            customer.ContactData.Gender = 'M';
            customer.ContactData.MobilePhoneNumber = new DTO.PhoneNumber() { Number = "2222222222", Prefix = "+48" };
            customer.ContactData.PhoneNumber = new DTO.PhoneNumber() { Number = "3333333333", Prefix = "+48" }; //FIX
            customer.ContactData.ZipCode = "45100";
            customer.ContactData.IdentificationDocumentValidToDate = DateTime.MinValue;
            customer.ContactData.IdentificationDocumentValidFromDate = DateTime.Now.AddYears(-2);
            customer.ContactData.CertifiedEmail = "testasasfaf@test.pl";
            customer.ContactData.IdentificationDocumentCertificationAuthority = "authority";
            customer.ContactData.DocumentTypeID = 1;
            customer.ContactData.IdentificationDocumentNumber = "IDnumber";
            customer.ContactData.Skype = "skype_login";
            customer.ContactData.Facebook = "http://facebook.com/fb.login";
            customer.ContactData.Twitter = "twitter_login";


            customer.ContactData.FirstName = "Tofa";
            customer.ContactData.LastName = "Tellali";
            customer.ContactData.FiscalCode = "TLLTFO82D51M264K";
            customer.ContactData.Email = "test.dev@staff.aruba.it";
            customer.ContactData.Province = "PD";
            customer.ContactData.ProvinceCode = "PD";
            customer.ContactData.CityCode = "PD";
            customer.ContactData.CountryCode = "IT";
            //customer.CommLanguage = "Fiofirti";
            customer.CustomerCode = "6047738";
            customer.CommLanguage = "Fiofurto";

            var messageBrokerRequest = GetMessageBrokerRequest(customer);


            var workflow = new WFUpdateCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFUpdateCustomer_OK()
        {
            var customer = new DTO.CustomerInternal();
            customer.ContactData = MockupFactory.GetFakeCompanyBusinessContactData();
            customer.CustomerCode = "10852005";
            //var customer = MockupFactory.GetFakeIndividualCustomerInternal();
            //  test Task 53, in cui operazione Update fa Sbiancare il Cognome
            customer.UpdateNotEditableFields = true;
            
            var messageBrokerRequest = GetMessageBrokerRequest(customer);
            //messageBrokerRequest.Login = "100020@aruba.it";
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            //messageBrokerRequest.CompanyID = 1;



            var workflow = new WFUpdateCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        public void WFUpdateCustomerNewArch_OK()
        {
            //string login = "N00038";
            //string password = "9tl79t5jmd";
            //string contextUserName = "N00038";
            //string clientIP = "127.0.0.1";
            //string appName = "ConsoleApplicationTest";
            //string sessionID = Guid.NewGuid().ToString();
            //string token = "";
            //int brandID = 1;
            //int companyID = 4;
            //int requiredRole = (int)RoleType.Customer;



            var customer = MockupFactory.GetExistingCustomerInternal();


            int n = new Random().Next(100);
            customer.ContactData.Skype = "skype" + n;
            customer.ContactData.Facebook = "facebook" + n;
            customer.ContactData.Twitter = "@twitter_new" + n;
            customer.ContactData.CountryCode = "IT";
            customer.CustomerCode = "SC-0000000002";

            var messageBrokerRequest = GetMessageBrokerRequest(customer, DefaultCompanyCodeWebSol, DefaultLoginWebSol);
            //messageBrokerRequest.Login = login;
            //messageBrokerRequest.CompanyID = 4;
            //messageBrokerRequest.ClientIP = "188.188.188.188";

            var workflow = new WFUpdateCustomerNewArch(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

            Assert.IsTrue(workflow.Result.ContactData.Skype.Contains(n.ToString()) &&
                workflow.Result.ContactData.Facebook.Contains(n.ToString()) &&
                workflow.Result.ContactData.Twitter.Contains(n.ToString()));
        }

        [TestMethod]
        public void WFUpdateCustomerNewArch_KO()
        {
            //string login = "N00038";
            //string password = "9tl79t5jmd";
            //string contextUserName = "N00038";
            //string clientIP = "127.0.0.1";
            //string appName = "ConsoleApplicationTest";
            //string sessionID = Guid.NewGuid().ToString();
            //string token = "";
            //int brandID = 1;
            //int companyID = 4;
            //int requiredRole = (int)RoleType.Customer;



            var customer = MockupFactory.GetExistingCustomerInternal();
            customer.CustomerCode = null;
         
            int n = new Random().Next(100);
            customer.ContactData.Skype = "skype" + n;
            customer.ContactData.Facebook = "facebook" + n;
            customer.ContactData.Twitter = "@twitter_new" + n;


            var messageBrokerRequest = GetMessageBrokerRequest(customer);
            //messageBrokerRequest.Login = login;
            //messageBrokerRequest.CompanyID = 4;
            //messageBrokerRequest.ClientIP = "188.188.188.188";

            var workflow = new WFUpdateCustomerNewArch(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(!workflow.IsSuccess, "Workflow success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        public void WFUpdateCustomer_KO()
        {
            var customerContactData = new DTO.CustomerContactData()
            {
                FirstName = "Jan",
                LastName = "Kowalski",
                BusinessName = "test2",
                BirthCity = "test",
                SecondaryEmail = "marcin@aruba.it",
                //CityID = 1,
                BirthDate = DateTime.Now.AddYears(-20),
                City = "c.so del popolo 267",
                Email = "test@test.pl",
                FaxNumber = new DTO.PhoneNumber() { Number = "425422994", Prefix = "+48" },
                Gender = 'M',
                MobilePhoneNumber = new DTO.PhoneNumber() { Number = "0575/1939531", Prefix = "+48" },
                PhoneNumber = new DTO.PhoneNumber() { Number = "0575/1939531", Prefix = "+48" }, //FIX
                ZipCode = "45100",
                CountryCode = "PL",
                FiscalCode = DateTime.Now.ToString("MMddHHmmss") + "0",
                StreetNumber = "12",
                StreetAddress = "VIA TONNARA 85",
                IdentificationDocumentValidFromDate = DateTime.Now.AddYears(-2),
                CertifiedEmail = "test@test.pl",
                IdentificationDocumentCertificationAuthority = "authority",
                DocumentTypeID = 1,
                IdentificationDocumentNumber = "IDnumber",
                BirthProvinceCode = "BPC",
                BirthCountryCode = "PL",
                ProvinceCode = "PC",
                //BirthCityID = 1,
                VatNumber1 = "IT11111111111",
                Skype = null,
                Facebook = "http://facebook.com/fb_login_new",
                SubjectLegalTypeID = 1,
                Twitter = "@twitter_new"
            };

            var customer = new DTO.CustomerInternal()
            {
                //CustomerTypeID = 1,
                ContactData = customerContactData
            };

            var messageBrokerRequest = GetMessageBrokerRequest(customer);
            //messageBrokerRequest.Login = "100020@aruba.it";
            //messageBrokerRequest.ClientIP = "188.188.188.188";

            var workflow = new WFUpdateCustomer(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(!workflow.IsSuccess, "Workflow success");
        }

        [TestMethod]
        public void WFUpdateCustomer_OK_CORE()
        {
            var data = new DTO.CustomerInternal
            {
                CustomerCode = "10857269",
                ContactData = new DTO.CustomerContactData
                {
                    SubjectLegalTypeID = 1,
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
                        Number = "3333338984",
                        Prefix = "+39"
                    },
                    BirthDate = new DateTime(1900, 1, 1),
                    FiscalCode = "GGTGGN80A01M088Z",
                    VatNumber1 = "",
                    Province = "Genova",
                    ProvinceCode = "GE",
                    IdentityType = 0,
                    DocumentTypeID = 0,
                    Skype = "",
                    Twitter = "",
                    Facebook = ""
                },
                CompanyCode = "Aruba",
                BrandCode = "Aruba",
                RequestAppName = "Unit Test",
                UpdateNotEditableFields = true,
                IsInternalProcedure = true
            };

            var messageBrokerRequest = GetMessageBrokerRequest(data);
            var workflow = new WFUpdateCustomerCore(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        //[TestMethod]
        //public void WFUpdateCustomerPriceList_OK()
        //{
        //    #region prepare environment
        //    ArubaCommSys_DbContext arubaCommSys_DbContext = new ArubaCommSys_DbContext();
        //    ArubaRegistry_DbContext arubaRegistry_DbContext = new ArubaRegistry_DbContext();

        //    var COMM_Brands = new COMM_Brands
        //    {
        //        BrandId = UnitTest_WFUtils.Instance.Get_BrandID_NotExists(),
        //        Name = "UnitTest_COMM_Brands_Name",
        //        CompanyId = 4,
        //        CreatedBy = "UnitTest_COMM_Brands_CreatedBy",
        //        CreatedOnUtc = DateTime.UtcNow,
        //        ModifiedBy = "UnitTest_COMM_Brands_ModifiedBy",
        //        ModifyOnUtc = DateTime.UtcNow,
        //        COMM_BrandStatus = new COMM_BrandStatus
        //        {
        //            StatusId = UnitTest_WFUtils.Instance.Get_BrandStatusID_NotExists(),
        //            Description = "UnitTest_COMM_BrandStatus_Description",
        //        }
        //    };

        //    var COMM_PriceLists_1 = new COMM_PriceLists
        //    {
        //        CompanyID = 4,
        //        BrandID = COMM_Brands.BrandId,
        //        COMM_Currencies = new COMM_Currencies()
        //        {
        //            CurrencyID = UnitTest_WFUtils.Instance.Get_CurrencyID_NotExists(),
        //            EnglishName = "UnitTest_COMM_Currencies_Name_1",
        //            CurrencyCode = "UnitTest_COMM_Currencies_CurrencyCode",
        //        },
        //        Name = "UnitTest_COMM_PriceLists_Name_1",
        //        PriceListCode = "WFUpdateCustomerPriceList_OK_1_" + DateTime.Now,
        //        ModifyOnUtc = DateTime.UtcNow,
        //    };

        //    var COMM_PriceLists_2 = new COMM_PriceLists
        //    {
        //        CompanyID = 4,
        //        BrandID = COMM_Brands.BrandId,
        //        COMM_Currencies = new COMM_Currencies()
        //        {
        //            CurrencyID = UnitTest_WFUtils.Instance.Get_CurrencyID_NotExists(),
        //            EnglishName = "UnitTest_COMM_Currencies_Name_2",
        //            CurrencyCode = "UnitTest_COMM_Currencies_CurrencyCode",
        //        },
        //        Name = "UnitTest_COMM_PriceLists_Name_2",
        //        PriceListCode = "WFUpdateCustomerPriceList_OK_2_" + DateTime.Now,
        //        ModifyOnUtc = DateTime.UtcNow,
        //    };

        //    arubaCommSys_DbContext.COMM_Brands.Add(COMM_Brands);
        //    arubaCommSys_DbContext.COMM_PriceLists.Add(COMM_PriceLists_1);
        //    arubaCommSys_DbContext.COMM_PriceLists.Add(COMM_PriceLists_2);
        //    arubaCommSys_DbContext.SaveChanges();

        //    var CUST_Customers = new CUST_Customers
        //    {
        //        CustomerTypeID = 1,
        //        BrandId = COMM_Brands.BrandId,
        //        CompanyId = 4,
        //        CUST_CustomerStatus = new CUST_CustomerStatus
        //        {
        //            StatusId = UnitTest_WFUtils.Instance.Get_CustomerStatusID_NotExists(),
        //            Description = "UnitTest_CUST_Customers_Description",
        //        },
        //        UserName = "UnitTest_CUST_Customers_UserName"+ COMM_Brands.BrandId,
        //        CreatedBy = "UnitTest_CUST_Customers_CreatedBy",
        //        CreatedOnUtc = DateTime.UtcNow,
        //        ModifiedBy = "UnitTest_CUST_Customers_ModifiedBy",
        //        ModifyOnUtc = DateTime.UtcNow,
        //        PriceListID = COMM_PriceLists_1.PriceListID,
        //    };

        //    arubaCommSys_DbContext.CUST_Customers.Add(CUST_Customers);
        //    arubaCommSys_DbContext.SaveChanges();

        //    #endregion prepare environment

        //    var messageBrokerRequest = GetMessageBrokerRequest(new DTO.CustomerPriceList
        //    {
        //        CustomerCode = CUST_Customers.CustomerCode,
        //        PriceListCode = COMM_PriceLists_2.PriceListCode,
        //    });
        //    //messageBrokerRequest.Login = "100020@aruba.it";
        //    //messageBrokerRequest.ClientIP = "188.188.188.188";
        //    //messageBrokerRequest.CompanyID = 4;

        //    var workflow = new WFUpdateCustomerPriceList(messageBrokerRequest);

        //    workflow.Run();

        //    var updatedCustomerPriceListID = arubaCommSys_DbContext.CUST_Customers.Where(c => c.CustomerCode.Equals(CUST_Customers.CustomerCode)).Select(c => c.PriceListID).FirstOrDefault();

        //    #region clean environment

        //    arubaCommSys_DbContext.CUST_Customers.Remove(CUST_Customers);
        //    arubaCommSys_DbContext.SaveChanges();

        //    arubaCommSys_DbContext.COMM_PriceLists.Remove(COMM_PriceLists_1);
        //    arubaCommSys_DbContext.COMM_PriceLists.Remove(COMM_PriceLists_2);
        //    arubaCommSys_DbContext.SaveChanges();

        //    arubaCommSys_DbContext.COMM_Brands.Remove(COMM_Brands);
        //    arubaCommSys_DbContext.SaveChanges();

        //    #endregion prepare environment

        //    Assert.IsTrue(workflow.IsSuccess, "Workflow success");
        //    Assert.AreEqual(updatedCustomerPriceListID, COMM_PriceLists_2.PriceListID);
        //}
    }
}
