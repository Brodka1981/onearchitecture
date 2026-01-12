using Aruba.Business.DTO;
using Aruba.WebApi.Operator.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Routing;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_ChangeDataNoAuthController : UnitTest_WebApi_Base<ChangeDataNoAuthController>
    {


        [TestMethod]
        public void TEST_GetRequestAttachment_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetRequestAttachment");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            // Call WebAPi
            var apiResponse = Controller.GetRequestAttachment(new Guid(), "pippo");
            Assert.IsTrue(apiResponse.Success);
            //  Assert.IsTrue(apiResponse.Body.Dossiers.Count > 0);
        }



        [TestMethod]
        public void TEST_AddRequestAttachment_OK_SinglePart()
        {
            // Arrange
            string requestGuidString = "4C0AAD90-9D95-4969-BB4F-6C92EA0FF36C";
            Guid requestGuid = Guid.Parse(requestGuidString);
            string fileName = "test.pdf";
            // Usa un PDF minimale valido
            byte[] fileContent = Encoding.UTF8.GetBytes(
                "%PDcF-1.4\n" +
                "1 0 obj\n" +
                "<< /Type /Catalog /Pages 2 0 R >>\n" +
                "endobj\n" +
                "2 0 obj\n" +
                "<< /Type /Pages /Kids [3 0 R] /Count 1 >>\n" +
                "endobj\n" +
                "3 0 obj\n" +
                "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Contents 4 0 R /Resources <<>> >>\n" +
                "endobj\n" +
                "4 0 obj\n" +
                "<< /Length 44 >>\n" +
                "stream\n" +
                "BT /F1 12 Tf 100 700 Td (Hello, World!) Tj ET\n" +
                "endstream\n" +
                "endobj\n" +
                "xref\n" +
                "0 5\n" +
                "0000000000 65535 f \n" +
                "0000000010 00000 n \n" +
                "0000000055 00000 n \n" +
                "0000000100 00000 n \n" +
                "0000000170 00000 n \n" +
                "trailer\n" +
                "<< /Size 5 /Root 1 0 R >>\n" +
                "startxref\n" +
                "220\n" +
                "%%EOF"
            );

            // Configure controller
            ConfigureController(HttpMethod.Post, "AddRequestAttachment");
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            // Configura il request multipart
            SetupMultipartRequest(fileContent, fileName);

            // Act
            var apiResponse = Controller.AddRequestAttachment(requestGuid, fileName);

            // Assert
            Assert.IsTrue(apiResponse.Success, $"Expected Success to be true, but got: {apiResponse.ExceptionMessage}");

        }

        [TestMethod]
        public void TEST_AddRequestAttachment_OK_Multipart()
        {
            // Arrange
            string requestGuidString = "4C0AAD90-9D95-4969-BB4F-6C92EA0FF36C";
            Guid requestGuid = Guid.Parse(requestGuidString);
            string fileName = "large_test.pdf";
            // Crea un file PDF di 20 MB (simulato)
            byte[] fileContent = new byte[20 * 1024 * 1024];
            // Inizializza con un header PDF valido
            byte[] pdfHeader = Encoding.UTF8.GetBytes("%PDF-1.4\n");
            Array.Copy(pdfHeader, 0, fileContent, 0, pdfHeader.Length);

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            // Configura il request multipart
            SetupMultipartRequest(fileContent, fileName);

            // Act
            var apiResponse = Controller.AddRequestAttachment(requestGuid, fileName);

            // Assert
            Assert.IsTrue(apiResponse.Success, $"Expected Success to be true, but got: {apiResponse.ExceptionMessage}");

        }

        private void SetupMultipartRequest(byte[] fileContent, string fileName)
        {
            // Simula un request multipart con il file
            var stream = new MemoryStream(fileContent);
            var content = new StreamContent(stream);
            content.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
            {
                Name = "\"File\"",
                FileName = $"\"{fileName}\""
            };
            content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

            var multipartContent = new MultipartFormDataContent();
            multipartContent.Add(content);

            // Configura HttpRequestMessage per il controller
            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, "http://localhost/api/ChangeDataNoAuth/AddRequestAttachment")
            {
                Content = multipartContent
            };

            // Configura il contesto del controller
            var config = new HttpConfiguration();
            var route = config.Routes.MapHttpRoute("DefaultApi", "api/{controller}/{action}/{id}");
            var routeData = new HttpRouteData(route, new HttpRouteValueDictionary { { "controller", "ChangeDataNoAuth" }, { "action", "AddRequestAttachment" } });

            var controllerContext = new HttpControllerContext(config, routeData, httpRequestMessage);
            controllerContext.ControllerDescriptor = new HttpControllerDescriptor(config, "ChangeDataNoAuth", typeof(ChangeDataNoAuthController));

            Controller.ControllerContext = controllerContext;
            Controller.Request = httpRequestMessage;
        }
    }


}
