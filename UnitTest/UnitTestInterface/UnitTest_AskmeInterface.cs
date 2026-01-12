using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using Askme = Aruba.Interfaces.Askme;

namespace UnitTestInterface
{
    [TestClass]
    public class UnitTest_AskmeInterface : UnitTest_Interface_Base
    {
        private string url, username, password, groupKey, productTypeKey, productNameKey, companyCode, eventParametrType, expiredCache, requestTimeout;

        public UnitTest_AskmeInterface()
        {
            ServicePointManager.ServerCertificateValidationCallback = (sender2, cert, chain, errors) =>
            {
                return true;
            };
            url = ConfigurationManager.AppSettings["Askme.Url"];
            username = ConfigurationManager.AppSettings["Askme.Username"];
            password = ConfigurationManager.AppSettings[" "];
            companyCode = ConfigurationManager.AppSettings["Askme.CompanyCode"];
            groupKey = ConfigurationManager.AppSettings["Askme.GroupName"];
            productTypeKey = ConfigurationManager.AppSettings["Askme.ProductTypeKey"];
            productNameKey = ConfigurationManager.AppSettings["Askme.ProductNameKey"];
            eventParametrType = ConfigurationManager.AppSettings["Askme.EventParametrType"];
            expiredCache = ConfigurationManager.AppSettings["Askme.CacheExpired"];
            requestTimeout = ConfigurationManager.AppSettings["Askme.RequestTimeout"];
        }

        [TestMethod]
        public void Test_GetUserByUserCode_OK()
        {
            Askme.AskmeClient askme = new Askme.AskmeClient(url, username, password, expiredCache, requestTimeout);
            var user = askme.GetUserByUserCode("24884@aruba.it");
            Assert.IsNotNull(user);
        }

        [TestMethod]
        public void Test_GetCompany_OK()
        {
            Askme.AskmeClient askme = new Askme.AskmeClient(url, username, password, expiredCache, requestTimeout);
            var companyId = askme.GetCompanyId("AZCLI");
            Assert.IsNotNull(companyId);
        }

        [TestMethod]
        public void Test_GetAttributes_OK()
        {
            Askme.AskmeClient askme = new Askme.AskmeClient(url, username, password, expiredCache, requestTimeout);
            var companyId = askme.GetCompanyId("AZCLI");
            var serviceId = askme.GetServiceIdByServiceCode(companyId, "HOST");
            var parentId = askme.GetParentAssetId(companyId, serviceId, "HOSTWIN");
            var requestTypeId = askme.GetRequestTypeId(companyId, serviceId, parentId, "R0001");
            var attributes = askme.GetAttributes(serviceId, parentId, requestTypeId, eventParametrType);
            Assert.IsNotNull(attributes);
        }

        [TestMethod]
        public void Test_AddContact_OK()
        {
            Askme.AskmeClient askme = new Askme.AskmeClient(url, username, password, expiredCache, requestTimeout);
            var contactId = askme.AddContact(new Askme.Models.AskmeAddUser
            {
                Name = "EMANUELE",
                Surname = "FRISONI",
                Login = "60965892@aruba.it",
                CompanyId = 71,
                Fax = null,
                FiscalCode = "FRSMNL77T16I459A",
                PhoneNumber = "+393408822285",
                MobileNumber = "+393408822285",
                Email = "silvia.bonucci@staff.aruba.it",
                Address = "VIA VIZZANO 11 ",
                ZipCode = 40037,
                City = "Sasso Marconi",
                Province = "BO"
            });
            Assert.IsNotNull(contactId);
        }

        [TestMethod]
        public void Test_UploadFile_OK()
        {
            Askme.AskmeClient askme = new Askme.AskmeClient(url, username, password, expiredCache, requestTimeout);
            var uploadFile = new Askme.Models.AskmeUploadFile
            {
                UploadId = askme.GetUploadId(),
                File = File.ReadAllBytes(@"c:\tmp\test.txt"),
                Name = "simple_file.txt"
            };
            askme.UploadFile(uploadFile);
        }

        [TestMethod]
        public void Test_GetUploadId_OK()
        {
            Askme.AskmeClient askme = new Askme.AskmeClient(url, username, password, expiredCache, requestTimeout);
            var uploadId = askme.GetUploadId();
            Assert.IsNotNull(uploadId);
        }

        [TestMethod]
        public void Test_AddRequestComment_OK()
        {
            Askme.AskmeClient askme = new Askme.AskmeClient(url, username, password, expiredCache, requestTimeout);

            var user = askme.GetUserByUserCode("24884@aruba.it");
            var comment = new Askme.Models.AskmeAddComment
            {
                RequestId = 805330,
                Note = "Comment 3",
                UploadId = askme.GetUploadId(),
                UserId = user.Id
            };
            
            comment.Attachments = new List<string>();                       

            var uploadFile = new Askme.Models.AskmeUploadFile
            {
                UploadId = comment.UploadId,
                File = File.ReadAllBytes(@"c:\tmp\test.txt"),
                Name = "simple_file12.txt"
            };
            var askmeAttachment = askme.UploadFile(uploadFile);
            comment.Attachments.Add(askmeAttachment);

            var requestId = askme.AddComment(comment);
            Assert.IsNotNull(requestId);
        }                

        [TestMethod]
        public void Test_Reactivation_OK()
        {
            Askme.AskmeClient askme = new Askme.AskmeClient(url, username, password, expiredCache, requestTimeout);
            var requestId = askme.Reactivate(new Askme.Models.AskmeReactivate
            {
                RequestId = 507,
                Note = "Comment 3",
                UploadId = askme.GetUploadId(),
                Attachments = new System.Collections.Generic.List<string>()
            });
            Assert.IsNotNull(requestId);
        }

        [TestMethod]
        public void Test_GetRequest_OK()
        {
            Askme.AskmeClient askme = new Askme.AskmeClient(url, username, password, groupKey, productNameKey, productTypeKey, expiredCache, requestTimeout);
            var requestId = askme.GetRequest("1967632@aruba.it", 444);
            Assert.IsNotNull(requestId);
        }

        [TestMethod]
        public void Test_GetAttachment_OK()
        {
            Askme.AskmeClient askme = new Askme.AskmeClient(url, username, password, expiredCache, requestTimeout);
            var file = askme.GetAttachment(233, 212, "simple_file.txt");
            Assert.IsNotNull(file);
        }

        [TestMethod]
        public void Test_GetRequestList_OK()
        {
            Askme.AskmeClient askme = new Askme.AskmeClient(url, username, password, groupKey, productNameKey, productTypeKey, expiredCache, requestTimeout);
            var requestId = askme.GetRequests("3636643@aruba.it");
            Assert.IsNotNull(requestId);
        }
    }
}