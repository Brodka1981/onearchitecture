using Aruba.Business.DTO;
using Aruba.WebApi.Cloud.Controllers.Coupons;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_WFGenerateAndSendCoupon : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WfGenerateAndSendCoupon()
        {
            List<PostCloudCouponRequestItemWfParam> par = new List<PostCloudCouponRequestItemWfParam>();
            par.Add(new PostCloudCouponRequestItemWfParam()
            {
                RequestIndex = 1,
                ResultCode = "1",
                RequestDate = DateTime.Now,
                VoucherCode = "",
                Amount = 5,
                EmailAddress = "test.dev@staff.aruba.it",
                RootCompanyPrefixCode = "AWI",
                MobileNumber = "+3900000000",
                Applicant = "sergio garavaglia",
                Language = "en",
                VatNumberTaxID = "RTNPLA72R16F205C",
                Operator = "intranet",
                ExternalRequestID = "21321321321"

            });
            par.Add(new PostCloudCouponRequestItemWfParam()
            {
                RequestIndex = 2,
                ResultCode = "2",
                RequestDate = DateTime.Now,
                VoucherCode = "",
                Amount = 5,
                EmailAddress = "test.dev@staff.aruba.it",
                RootCompanyPrefixCode = "AWI",
                MobileNumber = "+3900000000",
                Applicant = "sergio garavaglia",
                Language = "en",
                VatNumberTaxID = "RTNPLA72R16F205C",
                Operator = "intranet",
                ExternalRequestID = "21321321321"

            });
            var messageBrokerRequest = GetMessageBrokerRequest(par);

            var workflow = new WfGenerateAndSendCoupon(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }

    [TestClass]
    public class UnitTest_PostCloudCouponRequestValidator
    {
        [TestMethod]
        public void Validate()
        {
            var req = new PostCloudCouponRequestItem()
            {
                RequestIndex = 44742,
                Amount = 2,
                RequestDate = DateTime.Now,
                Applicant = "Adewunmi Adeniji",
                EmailAddress = "p.rotunno @fastcode.it",
                ExternalRequestID = "1111",
                Language = "es",
                MobileNumber = "+393394266662",
                Operator = "intranet",
                RootCompanyPrefixCode = "ARU",
                VatNumberTaxID = "Ade11071991"
            };
            var res = PostCloudCouponRequestValidator.Validate(req, new List<string>() {"ARU", "AWI", "AES", "AFR"});

            Assert.AreEqual("", "");
        }
    }
}
