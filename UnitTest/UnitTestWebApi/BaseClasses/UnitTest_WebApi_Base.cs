using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Base : UnitTest.Common.UnitTest_WebApi_Base
    { }

    [TestClass]
    public class UnitTest_WebApi_Base<TController> : UnitTest_WebApi_Base
        where TController : ApiControllerBase, new()
    {      
        public TController Controller { get; private set; }

        public UnitTest_WebApi_Base()
        {
            Controller = new TController();
        }

        public void ConfigureController(HttpMethod httpMethod, string action)
        {
            ConfigureController(Controller, httpMethod, action);
        }

        public ApiResponse<AuthResult> Authenticate(UserAuthData userAuthData)            
        {
            return Authenticate(Controller, userAuthData);
        }

        public ApiResponse ValidateParameter<Tin>(Tin argument)
        {
            return ValidateParameter(Controller, argument);
        }

        public ApiRequest<Tin> GetDefaultApiRequest<Tin>(bool isAsync = false) where Tin : new()
        {
            return GetDefaultApiRequest<TController, Tin>(Controller, isAsync);
        }

        public ApiRequest GetDefaultApiRequest(bool isAsync = false)
        {
            return GetDefaultApiRequest<TController>(Controller, isAsync);
        }
    }
}
