using Aruba.Business.DTO;
using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Interfaces.Notifications.Model.XMLParameters;
using Aruba.WebApi.Notifications.Controllers.NotificationConfigs;
using Aruba.WebApi.Notifications.Controllers.Notifications;
using Aruba.WebApi.Notifications.Controllers.Release;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using DTO = Aruba.Business.Notifications.Model.DTO;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_NotificationV2_NotificationConfigs : UnitTest_WebApi_Base<NotificationConfigsController>
    {
        private const string DESCRIPTION = "PLEASE DO NOT REMOVE";

        private static readonly UserAuthData NotificationsAuthData = new UserAuthData
        {
            CompanyCode = "ARUBA",
            Login = "admin-infrastructure@aruba.it",
            Password = "123456Ab",
        };

        [TestMethod]
        public void TestPostDeliveryProviderFCM_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostDeliveryProvider");

            // Authenticate login & get token
            var respAuth = Authenticate(NotificationsAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi   
            var cryptedConfig = "{\"ServiceAccountKey\":{\"IsCrypted\":true,\"SecureData\":\"7h6nPmkjTCMwBWYtrpl6VO3bXTRUnO8woEtXP0VequuERkJkfYwdQXinFVf+L73PA3c+giPBm/X8zy24u6m+3Dm6slke6+wbeS6FenlUBpm+IbL0EuJrXs0s175pJnwAFnn5ErXpicVhb1Pc6e7+jbPj1CHfKPDMotcznCs2SZ5HBSXumPj5AdIQmOO0WrtSkIHwgQPSFvziFByLwolwMFV9WSsFgHjah2FjbvRbQNKvk7RP7AFWR6eOq11jHY8clqCG4sf3tk6MY6tH3btrj7SscU6XYaAAxyVLxV2miLoJPHn/I15jLhh320y5DPAKHCjCCE7SYgQ9JZPFksflpNFUS/iQmjLAJMhS353tfGAltQxGsevc3aCIcIcn/7ocYt1iWQiJ+1uzD+zR/Qvuj136g3VhCIGikDBHdS2+2Q/ih/yQ5P95ez4bWZ2hC1gUgodc8hakiqjVff7mFcTykumLkxxNddrsy4F32CYNqyKAyTw37JhXHXETOI0fmD3Lza3QZ8kYUr/gnY8QoefFyCOBbpH1pL+MKjKzDJHoMRAWIPr0bwmbEq+CQJ9Oc+Ef88/sizP28wpr/NJUA9cm0HbyF5Qol7PEiBjq0tutLDQaYmXqKsPpafwSAii2rpRRNPEZjOB7vA9tfbsTTrKPO56Cd0PB1M2BWpkg/SXfj/jplmOOHeK6wmF7GsibgG4d\"}}";
            var dto = new DTO.PostDeliveryProvider
            {
                CertificationTypeID = 0,
                Description = "FCM Test",
                Name = "FCM Test",
                ProviderTypeID = 3,
                ProviderConfig = cryptedConfig
            };
            var apiResponse = Controller.PostDeliveryProvider(dto);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }

    [TestClass]
    public class UnitTest_WebApi_NotificationV2_Releases : UnitTest_WebApi_Base<ReleaseController>
    {
        private const string DESCRIPTION = "PLEASE DO NOT REMOVE";

        private static readonly UserAuthData NotificationsAuthData = new UserAuthData
        {
             CompanyCode = "ARUBA",
             Login = "admin-infrastructure@aruba.it",
             Password = "123456Ab",
        };

        [TestMethod]
        public void TestExportSql_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "ExportSql");

            // Authenticate login & get token
            var respAuth = Authenticate(NotificationsAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.ExportSql("TEST Alessio");           
        }

        [TestMethod]
        public void TestGetReleases_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetReleases");

            // Authenticate login & get token
            var respAuth = Authenticate(NotificationsAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            
            // Call WebAPi
            var apiResponse = Controller.GetReleases(pageNum: 1,
                pageSize: 10,
                contains: null,
                notificationTypeCode: null,
                serviceTypeCode: null,
                statusId: null,
                sortBy: null,
                sortMode: null);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestPostRelease_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostRelease");

            // Authenticate login & get token
            var respAuth = Authenticate(NotificationsAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var dto = new DTO.PostRelease
            {
                Description = "Test release description",
                ExternalUrl = null,
                ReleaseCode = "0.99",
                StatusId = null,
                ReleaseName = "TEST_REL",
            };
            var apiResponse = Controller.PostRelease(dto);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body > 0, "Release id <= 0");
        }

    }

    [TestClass]
    public class UnitTest_WebApi_NotificationV2_Notifications : UnitTest_WebApi_Base<NotificationsController>
    {
        private const string DESCRIPTION = "PLEASE DO NOT REMOVE";

        private static readonly UserAuthData NotificationsAuthData = new UserAuthData
        {
            CompanyCode = "ARUBA",
            Login = "admin-infrastructure@aruba.it",
            Password = "123456Ab",
        };

        [TestMethod]
        public void TestPostNotificationTemplate_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostNotificationTemplate");

            // Authenticate login & get token
            var respAuth = Authenticate(NotificationsAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi               
            var dto = new DTO.PostNotificationTemplate()
            {
                ChannelID = (int)DeliveryChannels.Push,
                LanguageID = 1,
                TemplateTitle = "",
                TemplateContent = "{\r\n  \"data\": {\r\n    \"environment\": \"@ENVIRONMENT@\",\r\n    \"sessionID\": \"@SESSIONID@\",\r\n    \"timestamp\": \"@TIMESTAMP:NOENCODE@\",\r\n    \"eventType\": \"CheckForNewReleases\",\r\n    \"title\": \"Release pubblicata\",\r\n    \"body\": \"Il @RELEASEDATE:\"dd/MM/yyyy HH\uD83C\uDDF2\uD83C\uDDF2ss\"@ \u00E8 stata pubblicata la Release '@RELEASE@'.\",\r\n    \"link\": \"/#!/notificationsV2/releases/@RELEASE@\",\r\n    \"icon\": \"/Content/OperatorArea/Images/Notifications/release-64x64.png\"\r\n  }\r\n}",
                NotificationID = 181,
                Note = "test"
            };
            var apiResponse = Controller.PostNotificationTemplate(dto);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestSaveNotificationTemplates_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "SaveNotificationTemplates");

            // Authenticate login & get token
            var respAuth = Authenticate(NotificationsAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi               
            var dto = new DTO.SaveNotificationTemplates
            {
                Items = new System.Collections.Generic.List<DTO.SaveNotificationTemplateItem>
                {
                    new DTO.SaveNotificationTemplateItem
                    {
                        ToDelete = false,
                        NotificationID = 129,
                        LanguageID = 1,
                        ChannelID = 3,
                        FormatID = 1,
                        TemplateTitle = "",
                        TemplateContent = "{\n  data: {\n    orderid: \"@ORDERID@\"\n  }\n}",
                        Attachments = null,
                        Note = "test push",
                        MasterTemplateID = null,
                    },
                    new DTO.SaveNotificationTemplateItem
                    {
                        ToDelete = false,
                        NotificationID = 129,
                        LanguageID = 3,
                        ChannelID = 3,
                        FormatID = 1,
                        TemplateTitle = "Hi customer!",
                        TemplateContent = "Where are u from?",
                        Attachments = null,
                        Note = "test push",
                        MasterTemplateID = null,
                    }
                }
            };
            var apiResponse = Controller.SaveNotificationTemplates(dto);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestSendNotification_With_ReplyTO_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "SendNotification");

            // Authenticate login & get token
            var respAuth = Authenticate(NotificationsAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi               
            var dto = new DTO.SendNotification
            {
                Recipients = new List<DTO.Recipient>
                {
                    new DTO.Recipient() { Address = "ciccio2@ciccio.it", AddressType = DeliveryAddress.ADDRESSTYPE_MAIL }
                },
                LanguageIsoCode = "IT",
                NotificationTypeCode = "AvvisoScadenza1",
                ServiceTypeCode = "TEST2",
                ReplyTo = "replyTo@prova.it"
                //Parameters = new DTO.SendNotificationParametersCollection()
                //{
                //    new DTO.SendNotificationParameter{ ParameterName = "DETTAGLI", ParameterValue = "" }

                //}
            };

            var apiResponse = Controller.SendNotification(dto);

            // NotificationsController contr = new NotificationsController();

            //var apiResponse = contr.SendNotification(dto);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void TestSendNotification_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "SendNotification");

            // Authenticate login & get token
            var respAuth = Authenticate(NotificationsAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi               
            var dto = new DTO.SendNotification
            {
                Recipients = new List<DTO.Recipient>
                {
                    new DTO.Recipient() { Address = "ciccio", AddressType = DeliveryAddress.ADDRESSTYPE_PUSHTO_USER}
                },
                LanguageIsoCode = "IT",
                NotificationTypeCode = "SollecitoPag",
                ServiceTypeCode = "TEST1"
            };

            var apiResponse = Controller.SendNotification(dto);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestSendNotificationTemplate_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "SendNotificationTemplate");

            // Authenticate login & get token
            var respAuth = Authenticate(NotificationsAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi               
            var dto = new DTO.SendNotificationTemplate
            {
                Address = "f-1U8Cur-NU:APA91bHOj3HU6l5FBq2DtFoVSOS343UjVkJLqMzuHb0YZX8JTdUjLdFyXG0LpU3Fh26300J-v-h4yIOc0l0Cd4jAoyY6lt-d7XIpS7kLf887a-We6tEcsdcsUFQNHOUTqSQt1A4BbteE",
                ChannelID = 3,
                LanguageID = 1, //default
                NotificationID = 181,                
                Parameters = new DTO.SendNotificationParametersCollection()
                {
                    new DTO.SendNotificationParameter { ParameterName = "ENVIRONMENT", ParameterValue = "DEV"},
                    new DTO.SendNotificationParameter { ParameterName = "RELEASE", ParameterValue = "test_rel"},
                    new DTO.SendNotificationParameter { ParameterName = "RELEASEDATE", ParameterValue = "2019-04-16T00:00:00.000Z"},
                    new DTO.SendNotificationParameter { ParameterName = "SESSIONID", ParameterValue = "nosession"},
                    new DTO.SendNotificationParameter { ParameterName = "TIMESTAMP", ParameterValue = "2019-04-16T00:00:00.000Z"},
                }
            };

            var apiResponse = Controller.SendNotificationTemplate(dto);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostNotificationTemplateDraft()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostNotificationTemplateDraft");

            // Authenticate login & get token
            var respAuth = Authenticate(NotificationsAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi               
            var dto = new DTO.PostNotificationTemplateDraft
            {
                ChannelID = (int)DeliveryChannels.Email,
                Note = "test",
                NotificationID = 129,
                StatusID = 1,
                LanguageID = 1,
                TemplateContent = "Ciao @TEST_PAR@",
                TemplateTitle = "Prova"
            };

            var apiResponse = Controller.PostNotificationTemplateDraft(dto);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }


        [TestMethod]
        public void Test_GetDeliveryData()
        {
            //var result = Aruba.WebApi.Client.Notifications.NotificationsCaller.GetDeliveryData(1, 10, startDate: DateTime.Now.AddDays(-10), sortBy: "DeliveryDataID", sortMode: "DESC");
            
            var result = Aruba.WebApi.Client.Notifications.NotificationsCaller.GetDeliveryData(1, 1, recipient: "paola.fiorucci@consultant.aruba.it",
                    serviceTypeCode : "DCSERVICE" ,
                    notificationTypeCode :"AttivaLicenzePleskSD" , 
                    orderId: "87127808", 
                    serviceId : 49931 ,
                    uniqueContextCode :"serverdedicati-49931-AttivaLicenzePleskSD-11998c85"
                , sortBy: "NOTIFICATIONEVENTID", sortMode: "ASC");


            Assert.IsNotNull(result);

            if (result.Items.Any())
            {
                var item = result.Items.First();
                var details = Aruba.WebApi.Client.Notifications.NotificationsCaller.GetDeliveryDataDetails(item.DeliveryDataID);
                Assert.IsNotNull(details);
            }
        }

    }
}
