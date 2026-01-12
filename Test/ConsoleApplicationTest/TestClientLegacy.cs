// ATTENZIONE E' NECESSARIO CREARE UN NUOVO PROGETTO DI CONSOLE TEST PER USARE IL CLIENT LEGACY
// PERCHE' HA GLI STESSI NAMESPACE DEL NORMALE

//////using System;
//////using System.Collections.Generic;
//////using System.Linq;
//////using System.Text;
//////using System.Threading.Tasks;
//////using Aruba;

//////namespace ConsoleApplicationTest
//////{
//////    public class TestClientLegacy
//////    {
//////        public void Test()
//////        {
//////            Aruba.WebApi.ClientLegacy.WebApiCaller webApiCaller;

//////            // TEST LOGIN AND GET TOKEN
//////            webApiCaller = new Aruba.WebApi.ClientLegacy.WebApiCaller(Aruba.WebApi.ClientLegacy.WebApiCaller.enWebApiUrlType.Common);
//////            var apiRequestAuth = new Aruba.WebApi.ClientLegacy.ApiRequest<Aruba.WebApi.ClientLegacy.UserAuthData>();
//////            apiRequestAuth.ClientIP = "127.0.0.1";
//////            apiRequestAuth.AppName = "ConsoleApplicationTest - Legacy";
//////            apiRequestAuth.SessionID = Guid.NewGuid().ToString();
//////            apiRequestAuth.Version = "0.1.2";
//////            apiRequestAuth.Body = new Aruba.WebApi.ClientLegacy.UserAuthData();
//////            apiRequestAuth.Body.CompanyCode = "Aruba";
//////            apiRequestAuth.Body.Login = "admin-cart@aruba.it";
//////            apiRequestAuth.Body.Password = "123aruba";
//////            var apiResponseAuth = webApiCaller.Authenticate(apiRequestAuth);


//////            // TEST CALL GET
//////            webApiCaller = new Aruba.WebApi.ClientLegacy.WebApiCaller(Aruba.WebApi.ClientLegacy.WebApiCaller.enWebApiUrlType.Common);
//////            var apiRequest = new Aruba.WebApi.ClientLegacy.ApiRequest<Aruba.WebApi.ClientLegacy.DTO.Dummy>();
//////            apiRequest.ClientIP = "127.0.0.1";
//////            apiRequest.AppName = "ConsoleApplicationTest - Legacy";
//////            apiRequest.SessionID = Guid.NewGuid().ToString();
//////            apiRequest.Version = "0.1.2";
//////            apiRequest.AuthToken = apiResponseAuth.Body.SsoToken;
//////            apiRequest.Body = new Aruba.WebApi.ClientLegacy.DTO.Dummy() { DummyID = 1, Name = "Test", PrefixCode = "x" };
//////            var apiResponse = webApiCaller.CallEncodedWebApiGet<Aruba.WebApi.ClientLegacy.ReadModel.DummyInfo>(apiRequest, "Dummy", "Get", new Aruba.WebApi.ClientLegacy.QueryParameter("Id", 1));

//////            // TEST CALL POST
//////            webApiCaller = new Aruba.WebApi.ClientLegacy.WebApiCaller(Aruba.WebApi.ClientLegacy.WebApiCaller.enWebApiUrlType.Common);
//////            var apiRequestPost = new Aruba.WebApi.ClientLegacy.ApiRequest<Aruba.WebApi.ClientLegacy.DTO.Dummy>();
//////            apiRequestPost.ClientIP = "127.0.0.1";
//////            apiRequestPost.AppName = "ConsoleApplicationTest - Legacy";
//////            apiRequestPost.SessionID = Guid.NewGuid().ToString();
//////            apiRequestPost.Version = "0.1.2";
//////            apiRequestPost.AuthToken = apiResponseAuth.Body.SsoToken;
//////            apiRequestPost.Body = new Aruba.WebApi.ClientLegacy.DTO.Dummy() { DummyID = 1, Name = "Test", PrefixCode = "x" };
//////            var apiResponsePost = webApiCaller.CallEncodedWebApiPost<Aruba.WebApi.ClientLegacy.DTO.Dummy, Aruba.WebApi.ClientLegacy.ReadModel.DummyInfo>(apiRequestPost, "Dummy", "PostCustom");

//////        }

//////    }
//////}
