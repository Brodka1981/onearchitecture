using System.Collections.Generic;
using System.Net.Http;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.WebApi.CustArea.Controllers;
using DTO = Aruba.Business.DTO;

namespace UnitTestWebApi
{
	[TestClass]
	public class UnitTest_WebApi_CustomerDns : UnitTest_WebApi_Base<CustomerDnsController>
	{
		[TestMethod]
		public void GetReverseDns_OK()
		{
			// Configure controller
			ConfigureController(HttpMethod.Get, "GetReversDNS");

			DefaultUserAuthData.Login = "24884@aruba.it";
			DefaultUserAuthData.Password = "123aruba";

			// Authenticate login & get token
			var respAuth = Authenticate(DefaultUserAuthData);
			Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

			int? serviceType = null;
			int? serverId = null;
			string nameIpAddress = "149.205.41";
			var currentPage = 122;
			var pageSize = 5;
			var sortBy = "IPAddress";
			var sortMode = "Desc";

			// Call WebAPi
			var apiResponse = Controller.GetReversDNS(serviceType, serverId, nameIpAddress, currentPage, pageSize, sortBy, sortMode);

			Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
		}

		[TestMethod]
		public void GetMyDatacenterReverseDns_OK()
		{
			// Configure controller
			ConfigureController(HttpMethod.Get, "GetReversDNS");

			DefaultUserAuthData.Login = "10770965@aruba.it";
			DefaultUserAuthData.Password = "123456Abc!";

			// Authenticate login & get token
			var respAuth = Authenticate(DefaultUserAuthData);
			Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

			DTO.Enums.MyDatacenterModuleType serviceTypeID = DTO.Enums.MyDatacenterModuleType.Server;
			int serviceID = 51076;
			string searchString = "";

			// Call WebAPi
			var apiResponse = Controller.GetMyDatacenterReverseDNS((int)serviceTypeID, serviceID, searchString);

			Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
		}

		[TestMethod]
		public void PostSetReverseDNS_OK()
		{
			// Configure controller
			ConfigureController(HttpMethod.Post, "PostSetReverseDNS");

			DefaultUserAuthData.Login = "10770965@aruba.it";
			DefaultUserAuthData.Password = "123456Abc!";

			// Authenticate login & get token
			var respAuth = Authenticate(DefaultUserAuthData);
			Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

			// Prepare ApiRequest
			//var apiRequest = GetDefaultApiRequest();

			DTO.ReverseDNS.RDnsUpdateModel request = new DTO.ReverseDNS.RDnsUpdateModel()
			{
				IPAddressID = 10797,
				Hosts = new List<string> { "host4-24-254-10.static.arubacloud.fr", "sa23232sdsadas.it" }
			};

			// Call WebAPi
			var apiResponse = Controller.PostSetReverseDNS(request);

			Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
		}

		[TestMethod]
		public void PostMyDatacenterSetReverseDNS_OK()
		{
			// Configure controller
			ConfigureController(HttpMethod.Post, "PostMyDatacenterSetReverseDNS");

			DefaultUserAuthData.Login = "10770965@aruba.it";
			DefaultUserAuthData.Password = "123456Abc!";

			// Authenticate login & get token
			var respAuth = Authenticate(DefaultUserAuthData);
			Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

			// Prepare ApiRequest
			//var apiRequest = GetDefaultApiRequest();

			DTO.ReverseDNS.MyDatacenterRDnsUpdate request = new DTO.ReverseDNS.MyDatacenterRDnsUpdate()
			{
				IPAddressID = 10797,
				Hosts = new List<string> { "host4-24-254-10.static.arubacloud.fr", "sa23232sdsadas.it" },
				CustomName = ""
			};

			// Call WebAPi
			var apiResponse = Controller.PostMyDatacenterSetReverseDNS(request);

			Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
		}


		[TestMethod]
		public void GetReverseDnsDetail_OK()
		{
			// Configure controller
			ConfigureController(HttpMethod.Get, "GetReversDNSDetail");

			DefaultUserAuthData.Login = "24884@aruba.it";
			DefaultUserAuthData.Password = "123aruba";

			// Authenticate login & get token
			var respAuth = Authenticate(DefaultUserAuthData);
			Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

			var ipAddressID = 8089;

			// Call WebAPi
			var apiResponse = Controller.GetReversDNSDetails((int)ipAddressID);

			Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
		}
	}
}