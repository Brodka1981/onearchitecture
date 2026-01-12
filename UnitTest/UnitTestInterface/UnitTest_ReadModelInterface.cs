using Aruba.Interfaces.ReadModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using Aruba.Technorail.DAL;

namespace UnitTestInterface
{
    [TestClass]
    public class UnitTest_ReadModelInterface : UnitTest_Interface_Base
    {
        private readonly CUST_ReadModelInterface _CUST_ReadModelInterface;
        private readonly TECHNO_PEC_ReadModelInterface _TECHNO_PEC_ReadModelInterface;
        private readonly TECHNO_CLOUD_ReadModelInterface _technoCloudReadModelInterface;
        private readonly TECHNO_CLOUD_ModelInterface _cloudModelInterface;



        public UnitTest_ReadModelInterface()
        {
            _CUST_ReadModelInterface = new CUST_ReadModelInterface(GetUserContext("ARUBA", "admin-cart@aruba.it"));
            _TECHNO_PEC_ReadModelInterface = new TECHNO_PEC_ReadModelInterface(GetUserContext("ARUBA", "admin-cart@aruba.it"));
            _technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(GetUserContext("ARUBA", "admin-cart@aruba.it"));
            _cloudModelInterface = new TECHNO_CLOUD_ModelInterface(GetUserContext("ARUBA", "admin-cart@aruba.it"));
        }

        [TestMethod]
        public void Test_GetLanguageIdByNotificationTypeId_OK()
        {
            int languageId = _CUST_ReadModelInterface.GetLanguageIdByNotificationTypeId("it", 51);

            Assert.IsTrue(languageId > 0, "LanguageId <= 0");
        }

        [TestMethod]
        public void Test_GetLanguageIdByNotificationTypeId_DEFAULT()
        {
            int languageId = _CUST_ReadModelInterface.GetLanguageIdByNotificationTypeId("ck", 51);

            Assert.IsTrue(languageId == 10, "Returned not default language");
        }

        [TestMethod]
        public void Test_Get_Spid_Details_For_Customer()
        {
            var result = _TECHNO_PEC_ReadModelInterface.GetSpidDetailsForCustomer(1020984);

            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Test_USP_Cloud_CheckRequestTryAndBuyCloudCoupons()
        {
            var items = new List<CheckCreateTryAndBuyCloudCoupon>();

            items.Add(new CheckCreateTryAndBuyCloudCoupon()
            {
                RequestIndex = items.Count + 1,
                ResultCode = "",
                SendTo = "+393274478663",
                TaxId = "123456789",
                RequestDate = new DateTime(2017, 01, 25, 10, 10, 10)
            });

            items.Add(new CheckCreateTryAndBuyCloudCoupon()
            {
                RequestIndex = items.Count + 1,
                ResultCode = "",
                SendTo = "+3900000000",
                TaxId = "04003850718",
                RequestDate = new DateTime(2017, 01, 25, 10, 10, 10)
            });

            items.Add(new CheckCreateTryAndBuyCloudCoupon()
            {
                RequestIndex = items.Count + 1,
                ResultCode = "",
                SendTo = "+393274478666",
                TaxId = "11111111",
                RequestDate = new DateTime(2017, 01, 25, 10, 10, 10)
            });

            items.Add(new CheckCreateTryAndBuyCloudCoupon()
            {
                RequestIndex = items.Count + 1,
                ResultCode = "",
                SendTo = "+393274478669",
                TaxId = "78945678978",
                RequestDate = new DateTime(2017, 01, 25, 10, 10, 10)
            });

            items.Add(new CheckCreateTryAndBuyCloudCoupon()
            {
                RequestIndex = items.Count + 1,
                ResultCode = "",
                SendTo = "+393274478669",
                TaxId = "78945678978",
                RequestDate = new DateTime(2017, 01, 25, 10, 10, 10)
            });



            var result = _technoCloudReadModelInterface.CheckCreateTryAndBuyCloudCoupon(items);


            Assert.AreEqual(items.Count, result.Count);
            Assert.AreEqual("2", result[0].ResultCode);
            Assert.AreEqual("3", result[1].ResultCode);
            Assert.AreEqual("4", result[2].ResultCode);
            Assert.AreEqual("1", result[3].ResultCode);
            Assert.AreEqual("4", result[4].ResultCode);
        }


        [TestMethod]
        public void Test_USP_Cloud_InsertCloudCouponRequests()
        {
            var items = new List<PostCloudCouponRequestItemWfParam>();
            items.Add(new PostCloudCouponRequestItemWfParam()
            {
                RequestIndex = items.Count,
                ResultCode = "1",
                RequestDate = DateTime.Now,
                VoucherCode = "UIOUOIUOI",
                Amount = 5,
                RootCompanyPrefixCode = "AWI",
                Applicant = "sergio garavaglia",
                EmailAddress = "test.dev@staff.aruba.it@",
                ExternalRequestID = "132154564",
                Language = "en",
                MobileNumber = "+393274478669",
                Operator = "intranet",
                VatNumberTaxID = "78945678978"
            });
            items.Add(new PostCloudCouponRequestItemWfParam()
            {
                RequestIndex = items.Count,
                ResultCode = "2",
                RequestDate = DateTime.Now,
                VoucherCode = "",
                Amount = 5,
                RootCompanyPrefixCode = "AWI",
                Applicant = "sergio garavaglia",
                EmailAddress = "test.dev@staff.aruba.it@",
                ExternalRequestID = "132154564",
                Language = "en",
                MobileNumber = "+393274478669",
                Operator = "intranet",
                VatNumberTaxID = "78945678978"
            });

            _cloudModelInterface.InsertCloudCouponRequests(items);

            Assert.AreEqual(true, true);
        }

        [TestMethod]
        public void Test_GetCompanyCodeById_OK()
        {
            string company = _CUST_ReadModelInterface.GetCompanyCodeById(1, true);
            Assert.AreEqual(company, "ARUBA");

            company = _CUST_ReadModelInterface.GetCompanyCodeById(2, true);
            Assert.AreEqual(company, "FORPSI");

            company = _CUST_ReadModelInterface.GetCompanyCodeById(1, true);
            Assert.AreEqual(company, "ARUBA");

            company = _CUST_ReadModelInterface.GetCompanyCodeById(2, true);
            Assert.AreEqual(company, "FORPSI");

            company = _CUST_ReadModelInterface.GetCompanyCodeById(1, false);
            Assert.AreEqual(company, "ARUBA");

            company = _CUST_ReadModelInterface.GetCompanyCodeById(2, false);
            Assert.AreEqual(company, "FORPSI");

            company = _CUST_ReadModelInterface.GetCompanyCodeById(-1, true);
            Assert.IsTrue(string.IsNullOrEmpty(company));
        }

    }
}
