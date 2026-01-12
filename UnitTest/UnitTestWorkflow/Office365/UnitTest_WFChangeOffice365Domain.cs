using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Workflow.Office365.Management;
using Aruba.Business.DTO;

namespace UnitTestWorkflow.Office365
{
	[TestClass]
	public class UnitTest_WFChangeOffice365Domain : UnitTest_Workflow_Base
	{
		[TestMethod]
		public void WF_ChangeOffice365RegisteredDomain()
		{
			var changeOffice365Domain = new ChangeServiceDomain()
			{
                ServiceId = 2568,
				Variant = Aruba.Business.ReadModel.Enums.Office365DomainTypes.Third_Level_Aruba,
				AdminName = "test",
				DomainId = 1
			};

			var messageBrokerRequest = GetMessageBrokerRequest(changeOffice365Domain);
			var workflow = new WFChangeOffice365Domain(messageBrokerRequest);
			workflow.Run();

			Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
		}

		[TestMethod]
		public void WF_ChangeOffice365ArubaDomain()
		{
			var changeOffice365Domain = new ChangeServiceDomain()
			{
				ServiceId = 2223197,
				Variant = Aruba.Business.ReadModel.Enums.Office365DomainTypes.Second_Level_Custom_Aruba,
				AdminName = "test",
				DomainId = 5705818
			};

			var messageBrokerRequest = GetMessageBrokerRequest(changeOffice365Domain, "Aruba", "10773499@aruba.it");

			var workflow = new WFChangeOffice365Domain(messageBrokerRequest);
			workflow.Run();

			Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
		}

		[TestMethod]
		public void WF_ChangeOffice365ExternalDomain()
		{
			var changeOffice365Domain = new ChangeServiceDomain()
			{
				ServiceId = 2568,
				Variant = Aruba.Business.ReadModel.Enums.Office365DomainTypes.Second_Level_Custom_Aruba_External_Dns,
				AdminName = "dskdsfds",
				DomainId = 0,
				DomainName = "google.com",
                SubDomainName = null
            };

			var messageBrokerRequest = GetMessageBrokerRequest(changeOffice365Domain);
			var workflow = new WFChangeOffice365Domain(messageBrokerRequest);
			workflow.Run();

			Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
		}
	}
}