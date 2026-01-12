using System;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest.Common;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFCreateCustomer : UnitTest_Workflow_Base
    {

        [TestMethod]
        public void WFCreateCustomer_Individual_COMMLANG_OK()
        {
            var customer = MockupFactory.GetFakeIndividualCustomerRandom();

            customer.ContactData.FirstName = "Vulleco";
            customer.ContactData.LastName = "Vobotu";
            customer.ContactData.FiscalCode = "VBTVLC39L01I164R";
            customer.ContactData.Email = "test.dev@staff.aruba.it";
            customer.ContactData.Province = "PD";
            customer.ContactData.ProvinceCode = "PD";
            customer.ContactData.CityCode = "PD";
            customer.ContactData.CountryCode = "IT";


            customer.CommLanguage = "Manuciao";

            var messageBrokerRequest = GetMessageBrokerRequest(customer);
            //messageBrokerRequest.CompanyID = 1;
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            var workflow = new WFRegisterCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        public void WFCreateCustomer_Individual_OK()
        {
            var customer = MockupFactory.GetFakeIndividualCustomerRandom();

            var messageBrokerRequest = GetMessageBrokerRequest(customer);
            //messageBrokerRequest.CompanyID = 1;
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            var workflow = new WFRegisterCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFCreateCustomer_Freelance_OK()
        {
            var customer = MockupFactory.GetFakeFreelanceCustomerInternal();

            var messageBrokerRequest = GetMessageBrokerRequest(customer);
            //messageBrokerRequest.CompanyID = 1;
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            var workflow = new WFRegisterCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFCreateCustomer_CompanyBusinessAndLegalRepresentative_OK()
        {
            var customer = MockupFactory.GetFakeCompanyBusinessCustomerInternal();
            customer.ContactData.VatNumber1 = MockupFactory.GetFakeRandomVATNumber();

            customer.ContactData.SubjectLegalTypeID = (int)SubjectLegalType.Company_Business; // make customer a company

            customer.ContactData.Email = "teststaging@staff.aruba.it";

            //fill LegalRepresentative data
            customer.LegaleRepresentative = MockupFactory.GetFakeCustomerContactData();
            customer.LegaleRepresentative.FirstName = "Tunenelle";
            customer.LegaleRepresentative.LastName = "Naggabo";
            customer.LegaleRepresentative.City = null;
            customer.LegaleRepresentative.VatNumber1 = null;
            customer.LegaleRepresentative.VatNumber2 = null;
            customer.LegaleRepresentative.Skype = null;
            customer.LegaleRepresentative.Facebook = null;
            customer.LegaleRepresentative.Twitter = null;
            customer.LegaleRepresentative.CityCode = "B425";
            customer.LegaleRepresentative.CountryCode = "IT";
            customer.LegaleRepresentative.ProvinceCode = "AT";
            customer.LegaleRepresentative.BirthCity = null;
            customer.LegaleRepresentative.BirthCityCode = "B425";
            customer.LegaleRepresentative.BirthProvince = null;
            customer.LegaleRepresentative.BirthProvinceCode = "AT";
            customer.LegaleRepresentative.BirthCountryCode = "IT";
            customer.LegaleRepresentative.DocumentTypeID = 1;
            customer.LegaleRepresentative.VatNumber1 = "";

            //customer.LegaleRepresentative.FiscalCode = "RVZNGL" + DateTime.Now.ToString("hh") + "S" + DateTime.Now.ToString("mm") + "F" + DateTime.Now.ToString("ss") + "5R"; //16 chars
            customer.LegaleRepresentative.FiscalCode = "NGGTNL89R15L992F";
            customer.ProvenienceType = 4;

            var messageBrokerRequest = GetMessageBrokerRequest(customer);
            //messageBrokerRequest.CompanyID = 1;
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            var workflow = new WFRegisterCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFCreateCustomer_IndividualBusiness_OK()
        {
            var customer = MockupFactory.GetFakeIndividualBusinessCustomerInternal();

            customer.ContactData.SubjectLegalTypeID = (int)SubjectLegalType.IndividualBusiness;
            customer.ContactData.ProvinceCode = "PD";
            customer.ContactData.CityCode = "PD";
            customer.ContactData.CountryCode = "IT";
            customer.ContactData.BirthCountryCode = "IT";
            customer.ContactData.BirthProvinceCode = "PD";
            customer.ContactData.BirthCityCode = "G224";

            var messageBrokerRequest = GetMessageBrokerRequest(customer);
            //messageBrokerRequest.CompanyID = 1;
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            var workflow = new WFRegisterCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFCreateCustomer_CompanyBusiness_OK()
        {
            var customer = MockupFactory.GetFakeCompanyBusinessCustomerInternal();

            customer.ContactData.VatNumber1 = MockupFactory.GetFakeRandomVATNumber();

            customer.ContactData.SubjectLegalTypeID = (int)SubjectLegalType.Company_Business;
            customer.ContactData.ProvinceCode = "PD";
            customer.ContactData.CityCode = "PD";
            customer.ContactData.CountryCode = "IT";
            customer.ContactData.BirthCountryCode = "IT";
            customer.ContactData.BirthProvinceCode = "PD";
            customer.ContactData.BirthCityCode = "G224";

            var messageBrokerRequest = GetMessageBrokerRequest(customer);
            //messageBrokerRequest.CompanyID = 1;
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            var workflow = new WFRegisterCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFCreateCustomer_KO()
        {
            var customerContactData = new DTO.CustomerContactData()
            {
                FirstName = "Jan",
                LastName = "Kowalski",
                BusinessName = "tedast",
                BirthCity = "test",
                BirthDate = DateTime.Now.AddYears(-20),
                City = "c.so del popolo 267",
                Email = "test@test.pl",
                FaxNumber = new DTO.PhoneNumber() { Number = "425422994", Prefix = "+48" },
                Gender = 'M',
                MobilePhoneNumber = new DTO.PhoneNumber() { Number = "123123", Prefix = "+48" },
                PhoneNumber = new DTO.PhoneNumber() { Number = "123123", Prefix = "+48" },
                ZipCode = "45100",
                //CoutryCode = "PL",
                FiscalCode = DateTime.Now.ToString("yyyyMMddHHmmss"),
                StreetNumber = "xx",
                StreetAddress = "xx",
                SubjectLegalTypeID = 1,
            };

            var customer = new DTO.CustomerInternal()
            {
                //CustomerTypeID = 1,
                ContactData = customerContactData
            };

            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(customer);

            messageBrokerRequest.AddWorkflowParameter<bool>("GenerateTestError", true);
            messageBrokerRequest.ClientIP = "188.188.188.188";

            var workflow = new WFRegisterCustomer(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(!workflow.IsSuccess, "Workflow success");
        }

        [TestMethod]
        public void WFCreateCustomerWithLegalRappr_OK()
        {
            var contatctData = new DTO.CustomerContactData()
            {
                Email = "marco.fiorin@staff.aruba.it",
                SecondaryEmail = "marco.fiorin@staff.aruba.itqa",
                Gender = 'f',
                FirstName = null,
                LastName = null,
                BusinessName = "nomeaziena",
                StreetAddress = "ind res",
                StreetNumber = "nc1",
                ZipCode = "77877",
                CityCode = "2911",
                City = "Forino",
                CountryCode = "IT",
                PhoneNumber = new Aruba.Business.DTO.PhoneNumber() { Prefix = "+39", Number = "97979878979" },
                MobilePhoneNumber = new Aruba.Business.DTO.PhoneNumber() { Prefix = "+39", Number = "9878978937" },
                FaxNumber = new Aruba.Business.DTO.PhoneNumber() { Prefix = "+39", Number = null },
                BirthDate = new DateTime(2000, 1, 1),
                FiscalCode = "FFFFFFFFFFFFFFFF",
                VatNumber1 = "99999" + string.Format("{0:HHmmss}", DateTime.Now),
                VatNumber2 = null,
                Province = null,
                ProvinceCode = "AV",
                IdentificationDocumentValidFromDate = new DateTime(2014, 6, 5),
                CertifiedEmail = null,
                IdentificationDocumentCertificationAuthority = "ente",
                DocumentTypeID = 1,
                IdentificationDocumentNumber = "patente",
                BirthCity = null,
                BirthCityCode = null,
                BirthProvince = null,
                BirthProvinceCode = null,
                BirthCountryCode = null,
                Skype = null,
                Facebook = null,
                Twitter = null,
            };

            var legalrapp = new DTO.CustomerContactData()
            {
                Email = "marco.fiorin@staff.aruba.it",
                SecondaryEmail = "amarco.fiorin@staff.aruba.it",
                Gender = 'f',
                FirstName = "Legale",
                LastName = "Rappres",

                BusinessName = "Pollo",

                StreetAddress = "ind",
                StreetNumber = "nc",
                ZipCode = "13131",
                CityCode = "516",
                City = "Test",
                CountryCode = "IT",
                PhoneNumber = new Aruba.Business.DTO.PhoneNumber() { Prefix = "+39", Number = "1231321321" },
                MobilePhoneNumber = new Aruba.Business.DTO.PhoneNumber() { Prefix = "+39", Number = "4092842348" },
                FaxNumber = new Aruba.Business.DTO.PhoneNumber() { Prefix = "+45", Number = "23489724894732" },
                BirthDate = new DateTime(1900, 1, 1),
                FiscalCode = "kjhyui12j12j999a",
                VatNumber1 = null,
                VatNumber2 = null,
                Province = null,
                ProvinceCode = "MI",
                IdentificationDocumentValidFromDate = new DateTime(1900, 1, 1),
                CertifiedEmail = null,
                IdentificationDocumentCertificationAuthority = null,
                DocumentTypeID = 1,
                IdentificationDocumentNumber = null,

                BirthCity = "Padova",
                BirthCityCode = "G224",
                BirthProvince = null,
                BirthProvinceCode = "PD",
                BirthCountryCode = "IT",

                Skype = null,
                Facebook = null,
                SubjectLegalTypeID = 3,
                Twitter = null
            };

            var customer = new DTO.CustomerInternal()
            {
                //CustomerTypeID = 3,
                ContactData = contatctData,
                LegaleRepresentative = legalrapp

            };

            var messageBrokerRequest = GetMessageBrokerRequest(customer);
            //messageBrokerRequest.ClientIP = "127.0.0.1";
            //messageBrokerRequest.Login = "2476702@aruba.it";
            //messageBrokerRequest.CompanyID = 1;

            var workflow = new WFRegisterCustomer(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow success");
        }



        #region NewArchitecture

        [TestMethod]
        public void WFCreateCustomerNewArch_Individual_OK()
        {
            var customer = MockupFactory.GetFakeIndividualCustomerRandom();
            customer.BrandCode = "WebSolutions";
            customer.CompanyCode = "9NET";
            
            var messageBrokerRequest = GetMessageBrokerRequest(customer, "9NET", "9netoperator");
            var workflow = new WFRegisterCustomerNewArch(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }

        //[TestMethod]
        //public void WFCreateCustomerNewArch_Individual_Rollback()
        //{
        //    var customer = MockupFactory.GetFakeIndividualCustomerRandom();
        //    // If the brand is not set the customerdetail creation will throw an Exception
        //    // customer.BrandID = 1; 

        //    var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(customer);
        //    messageBrokerRequest.CompanyID = 4;
        //    messageBrokerRequest.ClientIP = "188.188.188.188";
        //    messageBrokerRequest.Login = "admin";
        //    var workflow = new WFRegisterCustomerNewArch(messageBrokerRequest);

        //    // Run workflow
        //    workflow.Run();

        //    int status = 0;
        //    // Run workflow
        //    workflow.Run();
        //    if (workflow.Steps != null && workflow.Steps.Count > 0 && workflow.Steps[0].GetResult<CustomerWithUserData>() != null)
        //    {
        //        AUTH_ReadModelInterface readModel = new AUTH_ReadModelInterface(4, 1);
        //        var user = readModel.GetUserByUsername(workflow.Steps[0].GetResult<CustomerWithUserData>().UserName, (int)messageBrokerRequest.CompanyID);
        //        status = user.StatusId;

        //    }

        //    // Test result
        //    Assert.IsFalse(workflow.IsSuccess);
        //    Assert.IsTrue(status == 99, "User Status not correct" );

        //}

        #endregion




        [TestMethod]
        public void WFCreateCustomer_No_Profit_OrganizationAndLegalRepresentative_OK()
        {
            var customer = MockupFactory.GetFakeCompanyBusinessCustomerInternal();
            customer.ContactData.VatNumber1 = MockupFactory.GetFakeRandomVATNumber();

            customer.ContactData.SubjectLegalTypeID = (int)SubjectLegalType.Other; // No_Profit_Organization



            //fill LegalRepresentative data
            customer.LegaleRepresentative = MockupFactory.GetFakeCustomerContactData();
            customer.LegaleRepresentative.FirstName = "LegalRepresentativeName";
            customer.LegaleRepresentative.LastName = "LegalRepresentativeSurname";
            customer.LegaleRepresentative.City = null;
            customer.LegaleRepresentative.VatNumber1 = null;
            customer.LegaleRepresentative.VatNumber2 = null;
            customer.LegaleRepresentative.Skype = null;
            customer.LegaleRepresentative.Facebook = null;
            customer.LegaleRepresentative.Twitter = null;
            customer.LegaleRepresentative.CityCode = "B425";
            customer.LegaleRepresentative.CountryCode = "IT";
            customer.LegaleRepresentative.ProvinceCode = "AT";
            customer.LegaleRepresentative.BirthCity = null;
            customer.LegaleRepresentative.BirthCityCode = "B425";
            customer.LegaleRepresentative.BirthProvince = null;
            customer.LegaleRepresentative.BirthProvinceCode = "AT";
            customer.LegaleRepresentative.BirthCountryCode = "IT";
            customer.LegaleRepresentative.DocumentTypeID = 1;
            customer.LegaleRepresentative.VatNumber1 = "";

            //customer.LegaleRepresentative.FiscalCode = "RVZNGL" + DateTime.Now.ToString("hh") + "S" + DateTime.Now.ToString("mm") + "F" + DateTime.Now.ToString("ss") + "5R"; //16 chars
            customer.LegaleRepresentative.FiscalCode = "qaqaCX90B07A578D";


            var messageBrokerRequest = GetMessageBrokerRequest(customer);
            //messageBrokerRequest.CompanyID = 1;
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            var workflow = new WFRegisterCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFCreateCustomer_No_Profit_Organization_OK()
        {
            var customer = MockupFactory.GetFakeCompanyBusinessCustomerInternal();

            customer.ContactData.VatNumber1 = MockupFactory.GetFakeRandomVATNumber();

            customer.ContactData.SubjectLegalTypeID = (int)SubjectLegalType.Other;
            customer.ContactData.ProvinceCode = "PD";
            customer.ContactData.CityCode = "PD";
            customer.ContactData.CountryCode = "IT";
            customer.ContactData.BirthCountryCode = "IT";
            customer.ContactData.BirthProvinceCode = "PD";
            customer.ContactData.BirthCityCode = "G224";

            var messageBrokerRequest = GetMessageBrokerRequest(customer);
            //messageBrokerRequest.CompanyID = 1;
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            var workflow = new WFRegisterCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFCreateCustomer_Public_Authority_OK()
        {
            var customer = MockupFactory.GetFakeCompanyBusinessCustomerInternal();

            customer.ContactData.VatNumber1 = MockupFactory.GetFakeRandomVATNumber();

            customer.ContactData.SubjectLegalTypeID = (int)SubjectLegalType.Other;
            customer.ContactData.ProvinceCode = "PD";
            customer.ContactData.CityCode = "PD";
            customer.ContactData.CountryCode = "IT";
            customer.ContactData.BirthCountryCode = "IT";
            customer.ContactData.BirthProvinceCode = "PD";
            customer.ContactData.BirthCityCode = "G224";

            var messageBrokerRequest = GetMessageBrokerRequest(customer);
            //messageBrokerRequest.CompanyID = 1;
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            var workflow = new WFRegisterCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFCreateCustomer_Other_Subjects_OK()
        {
            var customer = MockupFactory.GetFakeCompanyBusinessCustomerInternal();

            customer.ContactData.VatNumber1 = MockupFactory.GetFakeRandomVATNumber();

            customer.ContactData.SubjectLegalTypeID = (int)SubjectLegalType.Other;
            customer.ContactData.ProvinceCode = "PD";
            customer.ContactData.CityCode = "PD";
            customer.ContactData.CountryCode = "IT";
            customer.ContactData.BirthCountryCode = "IT";
            customer.ContactData.BirthProvinceCode = "PD";
            customer.ContactData.BirthCityCode = "G224";

            var messageBrokerRequest = GetMessageBrokerRequest(customer);
            //messageBrokerRequest.CompanyID = 1;
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            var workflow = new WFRegisterCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
