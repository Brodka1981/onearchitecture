using System;
using System.Text;
using System.Collections.Generic;
using System.Configuration;
using Aruba.Interfaces.Askme;
using Aruba.Interfaces.Askme.Models;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Workflow.Cloud;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow.Cloud.Abuse
{
    /// <summary>
    /// Summary description for UnitTest_AskmeService
    /// </summary>
    [TestClass]
    public class UnitTest_AskmeService
    {
        public UnitTest_AskmeService()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        private TestContext testContextInstance;

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext
        {
            get
            {
                return testContextInstance;
            }
            set
            {
                testContextInstance = value;
            }
        }

        #region Additional test attributes
        //
        // You can use the following additional attributes as you write your tests:
        //
        // Use ClassInitialize to run code before running the first test in the class
        // [ClassInitialize()]
        // public static void MyClassInitialize(TestContext testContext) { }
        //
        // Use ClassCleanup to run code after all tests in a class have run
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // Use TestInitialize to run code before running each test 
        // [TestInitialize()]
        // public void MyTestInitialize() { }
        //
        // Use TestCleanup to run code after each test has run
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

        [TestMethod]
        public void TestMethod1()
        {
            ASKME_ModelInterface _askmeModelInterface = new ASKME_ModelInterface(new UserContext());

            var login = "9220240@aruba.it";

            var request = 2597;

            var a = new DTO.AbuseCloud() { IDSegnalazione = request };

            var client = new AskmeClient(ConfigurationManager.AppSettings["Askme.Url"],
                ConfigurationManager.AppSettings["Askme.Username"],
                ConfigurationManager.AppSettings["Askme.Password"],
                ConfigurationManager.AppSettings["Askme.GroupName"],
                ConfigurationManager.AppSettings["Askme.ProductTypeKey"],
                ConfigurationManager.AppSettings["Askme.ProductNameKey"]);

            AskmeUser askmeUser = client.GetUserByUserCode(login);

            Assert.AreEqual(askmeUser.Name, askmeUser.Name);

            var res = client.GetRequests(askmeUser.Name);
            client.PresaInCarico(136, askmeUser.Id);


            //DTO.PostSupportRequest psr = new DTO.PostSupportRequest
            //{
            //    PriorityCode = ConfigurationManager.AppSettings["Askme.PriorityCode"], //"G3",
            //    ParentCode = ConfigurationManager.AppSettings["Askme.ParentCode"], //"CLAB",
            //    RequestTypeCode = ConfigurationManager.AppSettings["Askme.RequestTypeCode"], //"MON",
            //    ServiceCode = ConfigurationManager.AppSettings["Askme.ServiceCode"], //"CLOUD",
            //    Subject = "Subject",
            //    Description = "Description"
            //};

            //var companyId = client.GetCompanyId(ConfigurationManager.AppSettings["Askme.CompanyCode"]);
            //var serviceId = client.GetServiceIdByServiceCode(companyId, psr.ServiceCode);
            //var parentId = client.GetParentAssetId(companyId, serviceId, psr.ParentCode);
            //var requestTypeId = client.GetRequestTypeId(companyId, serviceId, parentId, psr.RequestTypeCode);
            //var attributes = client.GetAttributes(serviceId, parentId, requestTypeId, ConfigurationManager.AppSettings["Askme.EventParametrType"]);
            //var askmeRequest = new AskmeAddRequest
            //{
            //    CompanyId = companyId,
            //    ContactId = askmeUser.Id,
            //    Note = psr.Description,
            //    Description = psr.Description,
            //    ParentCode = psr.ParentCode,
            //    PriorityCode = psr.PriorityCode,
            //    RequestTypeCode = psr.RequestTypeCode,
            //    ServiceCode = psr.ServiceCode,
            //    Subject = psr.Subject,
            //    ProductType = psr.ProductType,
            //    ProductName = psr.ProductName,
            //    NotificationEmail = psr.NotificationEmail
            //};

            ////Creazione TT assistenza ASKME
            //client.AddSupportRequest(askmeRequest, attributes, true);
        }
    }
}
