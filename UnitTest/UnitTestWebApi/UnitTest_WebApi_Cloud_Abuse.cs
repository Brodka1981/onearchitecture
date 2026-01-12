using Aruba.Business.DTO;
using Aruba.Workflow.WebApi.Controllers.Authentication;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using Aruba.WebApi.Cloud.Controllers.Abuse;
using Aruba;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace UnitTestWebApi.Cloud.Abuse
{
    [TestClass]
    public class UnitTest_WebApi_Cloud_Abuse : UnitTest_WebApi_Base<AbuseController>
    {
        [TestMethod]
        public void Test_GetAbuseCloud_NoFilter_OK()
        {
            GetAbuseCloudRequest request = new GetAbuseCloudRequest();
            request.PageNum = 1;
            request.PageSize = 10;
            //request.ResultSet = GetAbuseCloudResultSet.Full;

            ConfigureController(HttpMethod.Post, "GetAbuseCloud");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloud(request);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0} {1}", apiResponse.ResultMessage, apiResponse.ExceptionMessage);

            Assert.IsNotNull(apiResponse.Body);
            Assert.IsNotNull(apiResponse.Body.Items);

            Assert.AreNotEqual(0, apiResponse.Body.Items.Count);
        }

        [TestMethod]
        public void Test_GetAbuseCloud_Lite_OK()
        {
            GetAbuseCloudRequest request = new GetAbuseCloudRequest();
            request.PageNum = 1;
            request.PageSize = 10;
            request.ResultSet = GetAbuseCloudResultSet.Lite;

            ConfigureController(HttpMethod.Post, "GetAbuseCloud");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloud(request);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0} {1}", apiResponse.ResultMessage, apiResponse.ExceptionMessage);

            Assert.IsNotNull(apiResponse.Body);
            Assert.IsNotNull(apiResponse.Body.Items);

            Assert.AreNotEqual(0, apiResponse.Body.Items.Count);

            Assert.IsFalse(apiResponse.Body.Items.Where(r => r.Note != null && r.Note.Count > 0).ToList().Any());
        }

        [TestMethod]
        public void Test_GetAbuseCloud_Full_OK()
        {
            GetAbuseCloudRequest request = new GetAbuseCloudRequest();
            request.PageNum = 1;
            request.PageSize = 10;
            request.IDSegnalazione = 2607;
            request.ResultSet = GetAbuseCloudResultSet.Full;
            
            ConfigureController(HttpMethod.Post, "GetAbuseCloud");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloud(request);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0} {1}", apiResponse.ResultMessage, apiResponse.ExceptionMessage);

            Assert.IsNotNull(apiResponse.Body);
            Assert.IsNotNull(apiResponse.Body.Items);

            Assert.AreNotEqual(0, apiResponse.Body.Items.Count);

            Assert.IsTrue(apiResponse.Body.Items.Where(r => r.Note != null && r.Note.Count > 0).ToList().Any());
        }

        [TestMethod]
        public void Test_GetAbuseCloud_FilterIp_OK()
        {
            GetAbuseCloudRequest request = new GetAbuseCloudRequest();
            request.PageNum = 1;
            request.PageSize = 10;
            
            request.IPAddresses.Add("217.253.28.242");

            ConfigureController(HttpMethod.Post, "GetAbuseCloud");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloud(request);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0} {1}", apiResponse.ResultMessage, apiResponse.ExceptionMessage);

            Assert.IsNotNull(apiResponse.Body);
            Assert.IsNotNull(apiResponse.Body.Items);

            Assert.AreNotEqual(0, apiResponse.Body.Items.Count);
        }

        [TestMethod]
        public void Test_GetAbuseCloud_FilterLogin_KO()
        {
            GetAbuseCloudRequest request = new GetAbuseCloudRequest();
            request.PageNum = 1;
            request.PageSize = 10;
            request.ResultSet = GetAbuseCloudResultSet.Full;
            request.Login = "asdasd";

            ConfigureController(HttpMethod.Post, "GetAbuseCloud");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloud(request);
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesCloud.VLD_CLOUD_ABUSE_LOGIN_WRONG.Code);
        }

        [TestMethod]
        public void Test_GetAbuseCloud_FilterUsername_KO()
        {
            GetAbuseCloudRequest request = new GetAbuseCloudRequest();
            request.PageNum = 1;
            request.PageSize = 10;
            request.ResultSet = GetAbuseCloudResultSet.Full;
            request.Username = "asdasd";

            ConfigureController(HttpMethod.Post, "GetAbuseCloud");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloud(request);
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesCloud.VLD_CLOUD_ABUSE_USERNAME_WRONG.Code);
        }

        [TestMethod]
        public void Test_GetAbuseCloud_BodyNull_KO()
        {
            ConfigureController(HttpMethod.Post, "GetAbuseCloud");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloud(null);
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesCloud.VLD_CLOUD_ABUSE_BODY_NULL.Code);
        }

        [TestMethod]
        public void Test_GetAbuseCloud_IDSegnalazione_Less_Zero_KO()
        {
            GetAbuseCloudRequest request = new GetAbuseCloudRequest();
            request.PageNum = 1;
            request.PageSize = 10;
            request.ResultSet = GetAbuseCloudResultSet.Full;
            request.IDSegnalazione = -1;

            ConfigureController(HttpMethod.Post, "GetAbuseCloud");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloud(request);
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesCloud.VLD_CLOUD_ABUSE_IDSEGNALAZIONE_LESS_ZERO.Code);
        }

        [TestMethod]
        public void Test_GetAbuseCloud_IPAddress_Wrong_Format_KO()
        {
            GetAbuseCloudRequest request = new GetAbuseCloudRequest();
            request.PageNum = 1;
            request.PageSize = 10;
            request.ResultSet = GetAbuseCloudResultSet.Full;
            request.IPAddresses.Add("127.0.1");

            ConfigureController(HttpMethod.Post, "GetAbuseCloud");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloud(request);
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesCloud.VLD_CLOUD_ABUSE_IPADDRESS_WRONG_FORMAT.Code);
        }

        [TestMethod]
        public void Test_GetAbuseCloud_IDStatoSegnalazione_Enum_Not_Defined_KO()
        {
            GetAbuseCloudRequest request = new GetAbuseCloudRequest();
            request.PageNum = 1;
            request.PageSize = 10;
            request.ResultSet = GetAbuseCloudResultSet.Full;
            request.IDsStatoSegnalazione.Add(10);

            ConfigureController(HttpMethod.Post, "GetAbuseCloud");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloud(request);
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesCloud.VLD_CLOUD_ABUSE_IDSTATOSEGNALAZIONE_ENUM_NOT_DEFINED.Code);
        }

        [TestMethod]
        public void Test_GetAbuseCloud_DataCreazione_Wrong_Range_KO()
        {
            GetAbuseCloudRequest request = new GetAbuseCloudRequest();
            request.PageNum = 1;
            request.PageSize = 10;
            request.ResultSet = GetAbuseCloudResultSet.Full;
            request.DataCreazione.From = DateTime.Now.AddDays(-2);
            request.DataCreazione.To = DateTime.Now.AddDays(-3);

            ConfigureController(HttpMethod.Post, "GetAbuseCloud");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloud(request);
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesCloud.VLD_CLOUD_ABUSE_DATACREAZIONE_WRONG_RANGE.Code);
        }

        [TestMethod]
        public void Test_GetAbuseCloud_DataCreazione_From_Future_KO()
        {
            GetAbuseCloudRequest request = new GetAbuseCloudRequest();
            request.PageNum = 1;
            request.PageSize = 10;
            request.ResultSet = GetAbuseCloudResultSet.Full;
            request.DataCreazione.From = DateTime.Now.AddDays(1);

            ConfigureController(HttpMethod.Post, "GetAbuseCloud");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloud(request);
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesCloud.VLD_CLOUD_ABUSE_DATE_IN_FUTURE.Code);
        }

        [TestMethod]
        public void Test_GetAbuseCloud_DataCreazione_To_Future_KO()
        {
            GetAbuseCloudRequest request = new GetAbuseCloudRequest();
            request.PageNum = 1;
            request.PageSize = 10;
            request.ResultSet = GetAbuseCloudResultSet.Full;
            request.DataCreazione.To = DateTime.Now.AddDays(1);

            ConfigureController(HttpMethod.Post, "GetAbuseCloud");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloud(request);
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesCloud.VLD_CLOUD_ABUSE_DATE_IN_FUTURE.Code);
        }

        [TestMethod]
        public void Test_GetAbuseCloud_DataModifica_Future_KO()
        {
            GetAbuseCloudRequest request = new GetAbuseCloudRequest();
            request.PageNum = 1;
            request.PageSize = 10;
            request.ResultSet = GetAbuseCloudResultSet.Full;
            request.DataModifica = DateTime.Now.AddDays(1);
            
            ConfigureController(HttpMethod.Post, "GetAbuseCloud");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloud(request);
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesCloud.VLD_CLOUD_ABUSE_DATE_IN_FUTURE.Code);
        }

        [TestMethod]
        public void Test_GetAbuseCloud_DataCancellazione_Future_KO()
        {
            GetAbuseCloudRequest request = new GetAbuseCloudRequest();
            request.PageNum = 1;
            request.PageSize = 10;
            request.ResultSet = GetAbuseCloudResultSet.Full;
            request.DataCancellazione = new DateRange() {From = DateTime.Now.AddDays(1)};

            ConfigureController(HttpMethod.Post, "GetAbuseCloud");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloud(request);
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesCloud.VLD_CLOUD_ABUSE_DATE_IN_FUTURE.Code);
        }

        [TestMethod]
        public void Test_GetAbuseCloud_DataInvioMailAbuso_Future_KO()
        {
            GetAbuseCloudRequest request = new GetAbuseCloudRequest();
            request.PageNum = 1;
            request.PageSize = 10;
            request.ResultSet = GetAbuseCloudResultSet.Full;
            request.DataInvioMailAbuso = DateTime.Now.AddDays(1);

            ConfigureController(HttpMethod.Post, "GetAbuseCloud");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloud(request);
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesCloud.VLD_CLOUD_ABUSE_DATE_IN_FUTURE.Code);
        }

        [TestMethod]
        public void Test_GetAbuseCloud_DataInvioMailDettagliAbuso_Future_KO()
        {
            GetAbuseCloudRequest request = new GetAbuseCloudRequest();
            request.PageNum = 1;
            request.PageSize = 10;
            request.ResultSet = GetAbuseCloudResultSet.Full;
            //request.DataInvioMailDettagliAbuso = DateTime.Now.AddDays(1);

            ConfigureController(HttpMethod.Post, "GetAbuseCloud");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloud(request);
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesCloud.VLD_CLOUD_ABUSE_DATE_IN_FUTURE.Code);
        }

        [TestMethod]
        public void Test_GetAbuseCloud_PaginationOpt_KO()
        {
            GetAbuseCloudRequest request = new GetAbuseCloudRequest();
            request.PageNum = -1;
            request.PageSize = 10;

            ConfigureController(HttpMethod.Post, "GetAbuseCloud");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloud(request);
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesCloud.VLD_CLOUD_ABUSE_PAGINATION_WRONG_OPT.Code);
        }

        [TestMethod]
        public void Test_GetAbuseCloud_Ips_NoPag_OK()
        {
            ConfigureController(HttpMethod.Get, "GetAbuseCloudIps");

            var auth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(auth.Success, "Web api authentication error: {0}", auth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloudIPs(null, 1, null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0} {1}", apiResponse.ResultMessage, apiResponse.ExceptionMessage);

            Assert.IsNotNull(apiResponse.Body);
            Assert.IsNotNull(apiResponse.Body.Items);
            Assert.AreNotEqual(0, apiResponse.Body.Items.Count);
            Assert.IsTrue(apiResponse.Body.Items.Count == apiResponse.Body.TotalItems);
        }

        [TestMethod]
        public void Test_GetAbuseCloud_Ips_Pag_OK()
        {
            ConfigureController(HttpMethod.Get, "GetAbuseCloudIps");

            var auth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(auth.Success, "Web api authentication error: {0}", auth.ResultMessage);

            var pageNum = 1;
            var pageSize = 10;

            var apiResponse = Controller.GetAbuseCloudIPs(null, 1, null, pageNum, pageSize);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0} {1}", apiResponse.ResultMessage, apiResponse.ExceptionMessage);

            Assert.IsNotNull(apiResponse.Body, "Response body null");
            Assert.IsNotNull(apiResponse.Body.Items, "Response body items null");
            Assert.AreNotEqual(0, apiResponse.Body.Items.Count, "Items count is 0");
            Assert.IsTrue(apiResponse.Body.Items.Count <= pageSize, "Items count > page size");
        }

        [TestMethod]
        public void Test_GetAbuseCloud_Ips_DataDisconnessione_Future_KO()
        {
            ConfigureController(HttpMethod.Get, "GetAbuseCloudIps");

            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloudIPs(null, 1, DateTime.Now.AddDays(1));
            Assert.IsFalse(apiResponse.Success);
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesCloud.VLD_CLOUD_ABUSE_DATE_IN_FUTURE.Code);
        }

        [TestMethod]
        public void Test_GetAbuseCloud_Notes_NoPag_OK()
        {
            ConfigureController(HttpMethod.Get, "GetAbuseCloudNotes");

            var auth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(auth.Success, "Web api authentication error: {0}", auth.ResultMessage);

            var apiResponse = Controller.GetAbuseCloudNotes(null, 1);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0} {1}", apiResponse.ResultMessage, apiResponse.ExceptionMessage);

            Assert.IsNotNull(apiResponse.Body);
            Assert.IsNotNull(apiResponse.Body.Items);
            Assert.AreNotEqual(0, apiResponse.Body.Items.Count);
            Assert.IsTrue(apiResponse.Body.Items.Count == apiResponse.Body.TotalItems);
        }

        [TestMethod]
        public void Test_GetAbuseCloud_Notes_Pag_OK()
        {
            ConfigureController(HttpMethod.Get, "GetAbuseCloudNotes");

            var auth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(auth.Success, "Web api authentication error: {0}", auth.ResultMessage);

            var pageNum = 1;
            var pageSize = 20;

            var apiResponse = Controller.GetAbuseCloudNotes(2908, null, pageNum, pageSize);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0} {1}", apiResponse.ResultMessage, apiResponse.ExceptionMessage);

            Assert.IsNotNull(apiResponse.Body, "Response body null");
            Assert.IsNotNull(apiResponse.Body.Items, "Response body items null");
            Assert.AreNotEqual(0, apiResponse.Body.Items.Count, "Items count is 0");
            Assert.IsTrue(apiResponse.Body.Items.Count <= pageSize, "Items count > page size");
        }

        [TestMethod]
        public void Test_InsertCloudAbuseRequest_OK()
        {
            ConfigureController(HttpMethod.Post, "PostAbuseCloud");
            var respAuth = Authenticate(DefaultUserAuthData);
            var request = new AbuseCloud()
            {
                //DataInvioMailDettagliAbuso = null,
                //DataInvioMailAbuso = null,
                DataInvioMailAbuso = null,
                //DataRispostaDettagliAbuso = null,
                DataRispostaAbuso = null,
                //DataUltimaSegnalazione = null,
                Emergency = false,
                IDLogin = 7906153,
                IDSegnalazione = null,
                IDStatoCloud = 1,                
                IDTipoAttacco = 1,
                Login = "ARU-1001",
                Operatore = "giacomobe",
                //StatoCloud = "OK",
                //StatoSegnalazione = "OK",
                UserID = 22455,
                Username = "ARU-23455",
                Dettaglio = "Test Dettaglio Insert"
            };
            request.Ips.Add(new AbuseIPAddress() { DataCenter = 1, IPAddress = "192.168.2.3", VMUniqueName = "VM1" });
            request.Note.Add(new AbuseNota() { Nota = "nota 1", Operatore = "ARU-1001" });
            var apiResponse = Controller.PostAbuseCloud(request);
            Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_InsertCloudAbuseRequest_KO()
        {
            ConfigureController(HttpMethod.Post, "PostAbuseCloud");
            var respAuth = Authenticate(DefaultUserAuthData);
            var request = new AbuseCloud()
            {
                //DataInvioMailDettagliAbuso = null,
                //DataInvioMailAbuso = null,
                DataInvioMailAbuso = null,
                //DataRispostaDettagliAbuso = null,
                DataRispostaAbuso = null,
                //DataUltimaSegnalazione = null,
                Emergency = false,
                IDLogin = 7906153,
                IDSegnalazione = null,
                IDStatoCloud = 1,                
                IDTipoAttacco = 1,
                Login = "ARU-1001",
                Operatore = "giacomobe",
                //StatoCloud = "OK",
                //StatoSegnalazione = "OK",
                UserID = 22455,
                Username = "ARU-23455",
                Dettaglio = "Test Dettaglio Insert"
            };
            request.Ips.Add(new AbuseIPAddress() { DataCenter = 1, IPAddress = "192.168.2", VMUniqueName = "VM1" });
            request.Note.Add(new AbuseNota() { Nota = "nota 1", Operatore = "ARU-1001" });
            var apiResponse = Controller.PostAbuseCloud(request);
            Assert.IsFalse(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_UpdateCloudAbuseRequest_KO()
        {
            ConfigureController(HttpMethod.Put, "PutAbuseCloud");
            var respAuth = Authenticate(DefaultUserAuthData);
            var request = new AbuseCloud()
            {
                //DataInvioMailDettagliAbuso = null,
                DataInvioMailAbuso = null,
                //DataRispostaDettagliAbuso = null,
                DataRispostaAbuso = null,
                Emergency = false,
                IDLogin = 7906153,
                IDSegnalazione = null,
                IDStatoCloud = 1,                
                IDTipoAttacco = 1,
                Login = "ARU-1001",
                Operatore = "giacomobe",
                UserID = 22455,
                Username = "ARU-23455",
                Dettaglio = "Test Dettaglio Edit"
            };
            request.Ips.Add(new AbuseIPAddress() { DataCenter = 1, IPAddress = "192.168.2.3", VMUniqueName = "VM1" });
            request.Note.Add(new AbuseNota() { Nota = "nota 1", Operatore = "ARU-1001" });
            var apiResponse = Controller.PutAbuseCloud(request);
            Assert.IsFalse(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_UpdateCloudAbuseRequest_OK()
        {
            ConfigureController(HttpMethod.Put, "PutAbuseCloud");
            var respAuth = Authenticate(DefaultUserAuthData);
            var request = new AbuseCloud()
            {
                //DataInvioMailDettagliAbuso = null,
                DataInvioMailAbuso = null,
                //DataRispostaDettagliAbuso = null,
                DataRispostaAbuso = null,
                Emergency = false,
                IDLogin = 7906153,
                IDSegnalazione = 4,
                IDStatoCloud = 1,                
                IDTipoAttacco = 1,
                Login = "ARU-1001",
                Operatore = "giacomobe",
                UserID = 22455,
                Username = "ARU-23455",
                Dettaglio = "Test Dettaglio Edit"
            };
            request.Ips.Add(new AbuseIPAddress() { DataCenter = 1, IPAddress = "192.168.2.3", VMUniqueName = "VM1" });
            request.Note.Add(new AbuseNota() { Nota = "nota 1", Operatore = "ARU-1001" });
            var apiResponse = Controller.PutAbuseCloud(request);
            Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_UpdateCloudAbuseIPRequest_KO()
        {
            ConfigureController(HttpMethod.Put, "PutAbuseCloud");
            var respAuth = Authenticate(DefaultUserAuthData);
            var request = new AbuseIPAddress()
            {
                IPAddress = "127.0.0.5",
                DataCenter = 1,
                IDSegnalazione = 32,
                VMUniqueName = "ciaone"
            };
            var apiResponse = Controller.PutAbuseCloud_IP(request);
            Assert.IsFalse(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_UpdateCloudAbuseIPRequest_OK()
        {
            ConfigureController(HttpMethod.Put, "PutAbuseCloud");
            var respAuth = Authenticate(DefaultUserAuthData);
            var request = new AbuseIPAddress()
            {
                IPAddress = "127.0.0.5",
                DataCenter = 1,
                IDSegnalazione = 4,
                VMUniqueName = "ciaone",
                IDIp = 62
            };
            var apiResponse = Controller.PutAbuseCloud_IP(request);
            Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_UpdateCloudAbuseNotaRequest_KO()
        {
            ConfigureController(HttpMethod.Put, "PutAbuseCloud");
            var respAuth = Authenticate(DefaultUserAuthData);
            var request = new AbuseNota()
            {
                IDSegnalazione = 32,
                Nota = "nota modificata",
                Operatore = "giacomobe."
            };
            var apiResponse = Controller.PutAbuseCloud_Note(request);
            Assert.IsFalse(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_UpdateCloudAbuseNotaRequest_OK()
        {
            ConfigureController(HttpMethod.Put, "PutAbuseCloud");
            var respAuth = Authenticate(DefaultUserAuthData);
            var request = new AbuseNota()
            {
                IDNota = 63,
                IDSegnalazione = 4,
                Nota = "nota modificata",
                Operatore = "giacomobe."
            };
            var apiResponse = Controller.PutAbuseCloud_Note(request);
            Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_AddCloudAbuseIPRequest_KO()
        {
            ConfigureController(HttpMethod.Put, "PostAbuseCloud_IP");
            var respAuth = Authenticate(DefaultUserAuthData);
            var request = new AbuseIPAddress()
            {
                IPAddress = "127.0.0.5",
                DataCenter = 1,
                //IDSegnalazione = 32,
                VMUniqueName = "ciaone"
            };
            var apiResponse = Controller.PostAbuseCloud_IP(request);
            Assert.IsFalse(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_AddCloudAbuseIPRequest_OK()
        {
            ConfigureController(HttpMethod.Put, "PostAbuseCloud_IP");
            var respAuth = Authenticate(DefaultUserAuthData);
            var request = new AbuseIPAddress()
            {
                IPAddress = "127.0.0.5",
                DataCenter = 1,
                IDSegnalazione = 4,
                VMUniqueName = "ciaone"
            };
            var apiResponse = Controller.PostAbuseCloud_IP(request);
            Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_DelCloudAbuseIPRequest_KO()
        {
            ConfigureController(HttpMethod.Put, "DeleteAbuseCloud_IP");
            var respAuth = Authenticate(DefaultUserAuthData);
            int request = 0;
            var apiResponse = Controller.DeleteAbuseCloud_IP(request);
            Assert.IsFalse(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_DelCloudAbuseIPRequest_OK()
        {
            ConfigureController(HttpMethod.Put, "DeleteAbuseCloud_IP");
            var respAuth = Authenticate(DefaultUserAuthData);
            int request = 62;
            var apiResponse = Controller.DeleteAbuseCloud_IP(request);
            Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_DelCloudAbuseIPAlreadyDeletedRequest_OK()
        {
            ConfigureController(HttpMethod.Put, "DeleteAbuseCloud_IP");
            var respAuth = Authenticate(DefaultUserAuthData);
            int request = 1;
            var apiResponse = Controller.DeleteAbuseCloud_IP(request);
            Assert.IsFalse(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_AddCloudAbuseNotaRequest_KO()
        {
            ConfigureController(HttpMethod.Put, "PostAbuseCloud_Note");
            var respAuth = Authenticate(DefaultUserAuthData);
            var request = new AbuseNota()
            {
                IDSegnalazione = 0,
                Nota = "nota aggiunta",
                Operatore = "giacomobe."
            };
            var apiResponse = Controller.PutAbuseCloud_Note(request);
            Assert.IsFalse(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_AddCloudAbuseNotaRequest_OK()
        {
            ConfigureController(HttpMethod.Put, "PostAbuseCloud_Note");
            var respAuth = Authenticate(DefaultUserAuthData);
            var request = new AbuseNota()
            {
                IDSegnalazione = 4,
                Nota = "nota aggiunta",
                Operatore = "giacomobe."
            };
            var apiResponse = Controller.PostAbuseCloud_Note(request);
            Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_DelCloudAbuseNotaRequest_KO()
        {
            ConfigureController(HttpMethod.Put, "DeleteAbuseCloud_Note");
            var respAuth = Authenticate(DefaultUserAuthData);
            int request = 0;
            var apiResponse = Controller.DeleteAbuseCloud_Note(request);
            Assert.IsFalse(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_DelCloudAbuseNotaRequest_OK()
        {
            ConfigureController(HttpMethod.Put, "DeleteAbuseCloud_Note");
            var respAuth = Authenticate(DefaultUserAuthData);
            int request = 62;
            var apiResponse = Controller.DeleteAbuseCloud_Note(request);
            Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_DelCloudAbuseRequest_KO()
        {
            ConfigureController(HttpMethod.Delete, "DeleteAbuseCloud");
            var respAuth = Authenticate(DefaultUserAuthData);
            int request = 0;
            var apiResponse = Controller.DeleteAbuseCloud(request);
            Assert.IsFalse(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_DelCloudAbuseRequest_OK()
        {
            ConfigureController(HttpMethod.Delete, "DeleteAbuseCloud");
            var respAuth = Authenticate(DefaultUserAuthData);
            int request = 62;
            var apiResponse = Controller.DeleteAbuseCloud(request);
            Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_SetUserSuspended_OK()
        {
            ConfigureController(HttpMethod.Get, "SetUserSuspended");
            var respAuth = Authenticate(DefaultUserAuthData);
            int idSegnalazione = 450;
            var request = new DTO.SetUserSuspendedAbuseRequest()
            {
                IDSegnalazione = idSegnalazione,
                SoftSuspend = true
            };
            var apiResponse = Controller.SetUserSuspended(request);
            Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);            
        }

        [TestMethod]
        public void Test_SetUserSuspended_LessThanZero_IDSegnalazione_KO()
        {
            ConfigureController(HttpMethod.Get, "SetUserSuspended");
            var respAuth = Authenticate(DefaultUserAuthData);
            int idSegnalazione = -1;
            var request = new DTO.SetUserSuspendedAbuseRequest()
            {
                IDSegnalazione = idSegnalazione
            };
            var apiResponse = Controller.SetUserSuspended(request);
            Assert.IsFalse(apiResponse.Success, "Expected false Success");
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesCloud.VLD_CLOUD_ABUSE_IDSEGNALAZIONE_LESS_ZERO.Code);
        }

        [TestMethod]
        public void Test_SetUserSuspended_NotValid_IDSegnalazione_KO()
        {
            ConfigureController(HttpMethod.Get, "SetUserSuspended");
            var respAuth = Authenticate(DefaultUserAuthData);
            int idSegnalazione = 1999999;
            var request = new DTO.SetUserSuspendedAbuseRequest()
            {
                IDSegnalazione = idSegnalazione
            };
            var apiResponse = Controller.SetUserSuspended(request);
            Assert.IsFalse(apiResponse.Success, "Expected false Success");
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesCloud.VLD_CLOUD_ABUSE_SET_USER_SUSPENDED_ID_SEGNALAZIONE_NOT_VALID.Code);
        }

        [TestMethod]
        public void Test_SetUserSuspended_NotValidStatus_Segnalazione_KO()
        {
            ConfigureController(HttpMethod.Get, "SetUserSuspended");
            var respAuth = Authenticate(DefaultUserAuthData);
            int idSegnalazione = 1;
            var request = new DTO.SetUserSuspendedAbuseRequest()
            {
                IDSegnalazione = idSegnalazione
            };
            var apiResponse = Controller.SetUserSuspended(request);
            Assert.IsFalse(apiResponse.Success, "Expected false Success");
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesCloud.VLD_CLOUD_ABUSE_SEGNALAZIONE_NOT_OPEN.Code);
        }

        [TestMethod]
        public void Test_SetUserSuspended_NotValidStatus_User_KO()
        {
            ConfigureController(HttpMethod.Get, "SetUserSuspended");
            var respAuth = Authenticate(DefaultUserAuthData);
            int idSegnalazione = 10;
            var request = new DTO.SetUserSuspendedAbuseRequest()
            {
                IDSegnalazione = idSegnalazione
            };
            var apiResponse = Controller.SetUserSuspended(request);
            Assert.IsFalse(apiResponse.Success, "Expected false Success");
            Assert.IsTrue(apiResponse.ResultCode == MessageCodesCloud.VLD_CLOUD_ABUSE_SET_USER_STATUS_NOT_VALID.Code);
        }

        [TestMethod]
        public void Test_SetCloseGracefully_KO()
        {
            ConfigureController(HttpMethod.Post, "SetCloseGracefully");
            var respAuth = Authenticate(DefaultUserAuthData);
            int idSegnalazione = 34253245;
            var apiResponse = Controller.SetCloseGracefully(idSegnalazione);
            Assert.IsFalse(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_SetCloseGracefully_OK()
        {
            ConfigureController(HttpMethod.Post, "SetCloseGracefully");
            var respAuth = Authenticate(DefaultUserAuthData);
            int idSegnalazione = 3914;
            var apiResponse = Controller.SetCloseGracefully(idSegnalazione);
            Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_SetCloseNegative_KO()
        {
            ConfigureController(HttpMethod.Post, "SetCloseNegative");
            var respAuth = Authenticate(DefaultUserAuthData);
            int idSegnalazione = 3914;
            var apiResponse = Controller.SetCloseNegative(idSegnalazione);
            Assert.IsFalse(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_SetCloseNegative_OK()
        {
            ConfigureController(HttpMethod.Post, "SetCloseNegative");
            var respAuth = Authenticate(DefaultUserAuthData);
            int idSegnalazione = 3914;
            var apiResponse = Controller.SetCloseNegative(idSegnalazione);
            Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_AbuseCloudPostSupportRequest_KO()
        {
            ConfigureController(HttpMethod.Post, "PostAskmeRequest");
            var respAuth = Authenticate(DefaultUserAuthData);
            int idSegnalazione = 545255435;
            var apiResponse = Controller.SetCloseNegative(idSegnalazione);
            Assert.IsFalse(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_AbuseCloudPostSupportRequest_OK()
        {
            ConfigureController(HttpMethod.Post, "PostAskmeRequest");
            var respAuth = Authenticate(DefaultUserAuthData);
            int idSegnalazione = 10;
            var apiResponse = Controller.SetCloseNegative(idSegnalazione);
            Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetAbuseTipiAttacco_OK()
        {
            ConfigureController(HttpMethod.Get, "GetAbuseTipiAttacco");
            var respAuth = Authenticate(DefaultUserAuthData);
            var apiResponse = Controller.GetAbuseTipiAttacco();
            Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.Count >= 3, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetAbuseStatiSegnalazioni_OK()
        {
            ConfigureController(HttpMethod.Get, "GetAbuseStatiSegnalazioni");
            var respAuth = Authenticate(DefaultUserAuthData);
            var apiResponse = Controller.GetAbuseStatiSegnalazioni();
            Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.Count >= 7, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetAbuseSettings_OK()
        {
            ConfigureController(HttpMethod.Get, "GetAbuseSettings");
            var respAuth = Authenticate(DefaultUserAuthData);
            var apiResponse = Controller.GetAbuseSettings();
            Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.Count >= 2, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetAbuseCloudUserStatuses_OK()
        {
            ConfigureController(HttpMethod.Get, "GetAbuseCloudUserStatuses");
            var respAuth = Authenticate(DefaultUserAuthData);
            var apiResponse = Controller.GetAbuseCloudUserStatuses();
            Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.Count >= 2, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetAbuseTipiSegnalazione_OK()
        {
            ConfigureController(HttpMethod.Get, "GetAbuseTipiSegnalazione");
            var respAuth = Authenticate(DefaultUserAuthData);
            var apiResponse = Controller.GetAbuseTipiSegnalazione();
            Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.Count >= 2, apiResponse.ResultMessage);
        }

        //[TestMethod]
        //public void Test_PostAskmeComment_KO()
        //{
            //ConfigureController(HttpMethod.Post, "PostAskmeComment");
            //var respAuth = Authenticate(DefaultUserAuthData);
            //int idSegnalazione = 3914;
            //var apiResponse = Controller.PostAskmeComment(
            //    new AskmeCommentPostDTO(){
            //        IDSegnalazione = idSegnalazione,
            //    AskmeTicketId = 807, Text = "testo di test bla bla bla"}
            //);
            //Assert.IsFalse(apiResponse.Success, apiResponse.ResultMessage);
        //}

        //[TestMethod]
        //public void Test_PostAskmeComment_OK()
        //{
            //ConfigureController(HttpMethod.Post, "PostAskmeComment");
            //var respAuth = Authenticate(DefaultUserAuthData);
            //int idSegnalazione = 3941;
            //var apiResponse = Controller.PostAskmeComment(
            //    new AskmeCommentPostDTO()
            //    {
            //        IDSegnalazione = idSegnalazione,
            //        AskmeTicketId = 848,
            //        Text = "testo di test bla bla bla"
            //    }
            //);
            //Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
            // test with actual IDSegnalazione - AskmeTicketId data


            //ConfigureController(HttpMethod.Post, "PostAskmeComment");
            //var respAuth = Authenticate(DefaultUserAuthData);
            //int idSegnalazione = 20;
            //var apiResponse = Controller.PostAskmeComment(new AskmeCommentPostDTO() { IDSegnalazione = idSegnalazione, AskmeTicketId = 1100, Text = "testo di test" });
            //Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
        //}

        [TestMethod]
        public void Test_GetAbuseSTD_Stati_OK()
        {
            ConfigureController(HttpMethod.Get, "GetAbuseSTD_Stati");
            var respAuth = Authenticate(DefaultUserAuthData);
            var apiResponse = Controller.GetAbuseSTD_Stati();
            Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.Count >= 2, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_AbuseBlockVM_KO()
        {
            ConfigureController(HttpMethod.Get, "SetAbuseBlockVM");
            var respAuth = Authenticate(DefaultUserAuthData);
            int idSegnalazione = 2911;
            var request = new DTO.SetAbuseBlockVMRequest()
            {
                IDSegnalazione = idSegnalazione
            };
            var apiResponse = Controller.SetAbuseBlockVM(request);
            Assert.IsFalse(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_AbuseBlockVM_OK()
        {
            ConfigureController(HttpMethod.Get, "SetAbuseBlockVM");
            var respAuth = Authenticate(DefaultUserAuthData);
            int idSegnalazione = 450;
            var request = new DTO.SetAbuseBlockVMRequest()
            {
                IDSegnalazione = idSegnalazione
            };
            var apiResponse = Controller.SetAbuseBlockVM(request);
            Assert.IsTrue(apiResponse.Success, apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_DeleteAbuseCloud_Note_OK()
        {
            ConfigureController(HttpMethod.Delete, "DeleteAbuseCloud_Note");

            var auth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(auth.Success, "Web api authentication error: {0}", auth.ResultMessage);

            var apiResponse = Controller.DeleteAbuseCloud_Note(5751);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0} {1}", apiResponse.ResultMessage, apiResponse.ExceptionMessage);
        }
    }
}
