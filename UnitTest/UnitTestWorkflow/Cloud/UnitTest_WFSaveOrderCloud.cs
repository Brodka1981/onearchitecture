using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Workflow.Cloud;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_WFSaveOrderCloud : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void SaveOrderCloudVoucher()
        {
            

            CloudOrder order = new CloudOrder();
            order.CloudCompanyID = 1;
            order.CloudParentCompanyID = null;
            order.CustomerID = 10848037;
            order.RechargeCreditProductCode = "CLDRICCRED";
            order.RechargeCredit = (decimal)50.0;
            order.VoucherCode = null;
            order.FriendCode = null;
            order.SendMail = true;
            order.UserType = CloudComputingUserType.User;
            order.ResellerInfo = null;
            order.PaymentTypeId = null;
            order.IdRivAna = null;
            order.IsRedeemCouponOrder = true;
            order.Login = "10769748@aruba.it";
            order.ResellerOwnerData = null;
            order.ForceDefaultVatRate = null;

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(order);

            // Instantiate workflow
            var workflow = new WFSaveOrderCloud(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

		[TestMethod]
		public void SaveOrderCloudDiscountCode()
		{
			CloudOrder order = new CloudOrder();
			order.CloudCompanyID = 1;
			order.CloudParentCompanyID = null;
			order.CustomerID = 10934391;
			order.RechargeCreditProductCode = "CLDRICCRED";
			order.RechargeCredit = (decimal)10.0;
			order.VoucherCode = "GUCGX5FKDO";
			order.FriendCode = null;
			order.SendMail = true;
			order.UserType = CloudComputingUserType.User;
			order.ResellerInfo = null;
			order.PaymentTypeId = null;
			order.IdRivAna = null;
			order.IsRedeemCouponOrder = true;
			order.Login = "10855463@aruba.it";
			order.ResellerOwnerData = null;
			order.ForceDefaultVatRate = null;
            order.CustomerInvoiceIdentity = new CustomerInvoiceIdentity()
            {
                CustomerType = InvoiceCustomerType.Individual
            };

			// Incapsulate parameter in MessageBrokerRequest
			var messageBrokerRequest = GetMessageBrokerRequest(order);

			// Instantiate workflow
			var workflow = new WFSaveOrderCloud(messageBrokerRequest);

			// Run workflow
			workflow.Run();

			// Test result
			Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
		}
	}
}
