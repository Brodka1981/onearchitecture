using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Business.Notifications.Model.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.DeliveryProvider.Entities;
using Aruba.Interfaces.DeliveryProvider.PushProvider;
using Aruba.Interfaces.Notifications.Model;
using Aruba.Interfaces.Notifications.Model.XMLParameters;
using Aruba.MessageBrokerSystem;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Notifications;
using Aruba.Workflow.Notifications.Notifications.Operations;
using Aruba.Workflow.Notifications.Releases.Operations;
using Aruba.Workflow.Notifications.UserDevices;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace UnitTestWorkflow
{

    [TestClass]
    public class UnitTest_WFNotificationsV2 : UnitTest_Workflow_Base
    {
        public UnitTest_WFNotificationsV2()
        {
            Aruba.Interfaces.Notifications.Model.MessageCodes.MessageCodes.Initialize();
        }


        [TestMethod]
        public void Test_Deserializing_MessageQueue_WFPutNotificationQueue()
        {
            //MessageQueue message = new MessageQueue() { 
            //MessageID = 18964662,
            //WorkflowClassAssembly = "Aruba.Workflow.Notifications",
            //WorkflowClassName = "Aruba.Workflow.Notifications.Notifications.WFPutNotificationQueue",
            //WorkflowParameters = "[{'Name':'PutNotificationQueue','Value':{'$type':'Aruba.Business.Notifications.Model.DTO.PutNotificationQueue, Aruba.Business.Notifications.Model','NotificationID':418,'QueueID':1}}]",
            //MessageBrokerRequest = "{'IsAsync':false,'MessageId':null,'ParentMessageId':null,'WorkflowClassAssembly':'Aruba.Workflow.Notifications','WorkflowClassName':'Aruba.Workflow.Notifications.Notifications.WFPutNotificationQueue','QueueConfigName':'NotificationsFast','WorkflowParameters':[{'Name':'PutNotificationQueue','Value':{'$type':'Aruba.Business.Notifications.Model.DTO.PutNotificationQueue, Aruba.Business.Notifications.Model','NotificationID':418,'QueueID':1}}],'ReferenceId':null,'ReferenceValue':null,'ClientIP':'127.0.0.1','AppName':'Test.Manual','SessionID':null,'RequestID':'fd67fae8-b5ae-4b6c-ba46-60a8a002c0a7','Controller':'Notifications','Action':'PutNotificationQueue','Version':null,'UserContext':{'UserID':554,'UserName':'fall.abdoullaj@aruba.it','UserStatus':1,'Provider':null,'ProviderLogin':null,'SubjectID':1,'SubjectCode':'ARUBA','SubjectTypeID':2,'SubjectType':2,'SubjectStatusID':1,'CompanyID':1,'CompanyCode':'ARUBA','CompanyTypeID':2,'CompanyType':2,'CompanyStatusID':1,'CompanyCompatibilityLevelId':2,'CompanyCompatibilityLevel':2,'CompanyCerberoCompanyId':1,'ParentCompanyBrandID':0,'ParentCompanyBrandCode':'PLATFORM','IDAnagraficaTechnorail':null,'IDLoginTechnorail':null,'UseCache':true},'Login':'fall.abdoullaj@aruba.it','CompanyID':1,'IsVolatile':null}",
            //IsAsync = false,
            //IsProcessed = false,
            //IsSuccess = false,
            //IsRunning = false,
            //IsToRetry = false,
            //NextAttempDelaySec = 600,
            //CurrentStep = 0,
            //MaxAttemps = 30,
            //CanReverse = null,
            //CanRetry = null,
            //IsReversing = false,
            //HasError = false,
            //Error = null,
            //HasReverseError = null,
            //ReverseError = null,
            //IsReversed = null,
            //InsertDate = DateTime.Now,
            //UpdateDate = DateTime.Now,
            //StartDate = DateTime.Now,
            //EndDate = DateTime.Now,
            //ClientIP = "127.0.0.1",
            //AppName = "Test.Manual",
            //Login = "fall.abdoullaj@aruba.it",
            //CompanyID = 1,
            //SessionID = null,
            //RequestID = "fd67fae8-b5ae-4b6c-ba46-60a8a002c0a7",
            //ReferenceId = null,
            //ReferenceValue = null,
            //Controller = "Notifications",
            //Action = "PutNotificationQueue",
            //Version = null,
            //QueueConfigName = "NotificationsFast",
            //Result = null,
            //ParentMessageID = null,
            //SysError = null,
            //InitialMsgProvider = "rabbitip.aruba.it:5672",
            //MsgProvider = "rabbitip.aruba.it:5672",
            //ServerIP = "10.150.26.22",
            //ConsoleID = "11",
            //CallerIP = "192.168.72.242",
            //CurrentAttemp = 0,
            //InsertedSec = null,
            //LastUpdateSec = null,



            //};
            Exception deserializeException;
            var messageBrokerRequest = "{'IsAsync':false,'MessageId':null,'ParentMessageId':null,'WorkflowClassAssembly':'Aruba.Workflow.Notifications','WorkflowClassName':'Aruba.Workflow.Notifications.Notifications.WFPutNotificationQueue','QueueConfigName':'NotificationsFast','WorkflowParameters':[{'Name':'PutNotificationQueue','Value':{'$type':'Aruba.Business.Notifications.Model.DTO.PutNotificationQueue, Aruba.Business.Notifications.Model','NotificationID':418,'QueueID':1}}],'ReferenceId':null,'ReferenceValue':null,'ClientIP':'127.0.0.1','AppName':'Test.Manual','SessionID':null,'RequestID':'89650b5d-943c-4084-a0e2-7bce61e32ef2','Controller':'Notifications','Action':'PutNotificationQueue','Version':null,'UserContext':{'UserID':554,'UserName':'fall.abdoullaj@aruba.it','UserStatus':1,'Provider':null,'ProviderLogin':null,'SubjectID':1,'SubjectCode':'ARUBA','SubjectTypeID':2,'SubjectType':2,'SubjectStatusID':1,'CompanyID':1,'CompanyCode':'ARUBA','CompanyTypeID':2,'CompanyType':2,'CompanyStatusID':1,'CompanyCompatibilityLevelId':2,'CompanyCompatibilityLevel':2,'CompanyCerberoCompanyId':1,'ParentCompanyBrandID':0,'ParentCompanyBrandCode':'PLATFORM','IDAnagraficaTechnorail':null,'IDLoginTechnorail':null,'UseCache':true},'Login':'fall.abdoullaj@aruba.it','CompanyID':1,'IsVolatile':null}";
            var message = RuntimeAssemblyResolver.DeserializeMessage(messageBrokerRequest, out deserializeException);



            //var existingMessageQueue = DAL.ArubaMessageBrokerDal.GetMessageQueue(messageId);
            Assert.IsNotNull(message);
        }


        [TestMethod]
        public void Test_WFPutNotificationQueue()
        {
            var op = new OPPutNotificationQueue(new DTO.PutNotificationQueue
            {
                NotificationID = 418,
                QueueID = 1
            });

            op.UserContext = GetUserContext("ARUBA", "admin-infrastructure@aruba.it");
            op.Run();

            // Test result
            Assert.IsTrue(op.Result.Success, "Workflow not success: {0}", "");

        }


        [TestMethod]
        public void Test_PutNotification()
        {
            var op = new OPPutNotification(new DTO.PutNotificationInternal
            {
                CertificationType = CertificationTypes.None,
                Description = "Avviso scadenza a 30gg servizio TEST2",
                IsScoped = false,
                MaxRetries = 10,
                NotificationID = 290,
                ServiceTypeID = 59,
                NotificationTypeID = 68,
                QueueID = 2,
                Senders = new List<DTO.NotificationSender>(),
                Parameters = new List<DTO.Parameter>
                {
                    new DTO.Parameter()
                    {
                        IsMandatory = true,
                        Note = "",
                        ParameterName = "DETTAGLIO",
                        ParameterTypeID = 11,
                        ToObfuscate = false
                    },
                    new DTO.Parameter()
                    {
                        IsMandatory = true,
                        Note = "",
                        ParameterName = "DETTAGLIO.COSTO",
                        ParameterTypeID = 4,
                        ToObfuscate = false
                    },
                    new DTO.Parameter()
                    {
                        IsMandatory = true,
                        Note = "",
                        ParameterName = "DETTAGLIO.DESC",
                        ParameterTypeID = 1,
                        ToObfuscate = false
                    },
                    new DTO.Parameter()
                    {
                        IsMandatory = true,
                        Note = "",
                        ParameterName = "DETTAGLIO.QTA",
                        ParameterTypeID = 2,
                        ToObfuscate = false
                    },
                    new DTO.Parameter()
                    {
                        IsMandatory = true,
                        Note = "",
                        ParameterName = "IDORDINE",
                        ParameterTypeID = 1,
                        ToObfuscate = false
                    },
                }
            });
            op.UserContext = GetUserContext("ARUBA", "admin-infrastructure@aruba.it");
            op.Run();

            // Test result
            Assert.IsTrue(op.Result.Success, "Workflow not success: {0}", "");
        }

        [TestMethod]
        public void Test_OperatorAreaPushNotifications()
        {
            OperatorAreaNotificationsHelper.SendNotification(null,
                    OperatorAreaNotificationsTypes.PostRelease,
                    new
                    {
                        sessionId = "nosession",
                        release = "release_test",
                        user = "user_test"
                    });
        }

        [TestMethod]
        public void Test_OperatorAreaPushNotifications_WithArray()
        {
            OperatorAreaNotificationsHelper.SendNotification(null,
                    OperatorAreaNotificationsTypes.SaveNotificationTemplates,
                    new
                    {
                        user = "user_test",
                        sessionId = "nosession",
                        notificationType = "NotifocationType_Test",
                        serviceType = "ServiceType_Test",
                        templates = new[]
                        {
                            new
                            {
                                channel = "Mail",
                                language = "IT"
                            },
                            new
                            {
                                channel = "Push",
                                language = "EN"
                            }
                        }
                    });
        }

        [TestMethod]
        public void Test_WFSendNotificationTemplatePush()
        {
            var dto = new DTO.OPSendNotificationTemplate()
            {
                ChannelID = 3,
                Recipient = "f-1U8Cur-NU:APA91bHOj3HU6l5FBq2DtFoVSOS343UjVkJLqMzuHb0YZX8JTdUjLdFyXG0LpU3Fh26300J-v-h4yIOc0l0Cd4jAoyY6lt-d7XIpS7kLf887a-We6tEcsdcsUFQNHOUTqSQt1A4BbteE",
                Sender = "",
                MessageFormatId = (int)MessageFormats.PlainText,
                ServiceTypeID = 67,
                TemplatedContent = "{\r\n  \"notification\": {\r\n    \"title\": \"\",\r\n    \"body\": \"{\\n  \\\"data\\\": {\\n    \\\"environment\\\": \\\"DEV\\\",\\n    \\\"sessionID\\\": \\\"nosession\\\",\\n    \\\"timestamp\\\": \\\"2019-04-16T00:00:00.000Z\\\",\\n    \\\"eventType\\\": \\\"CheckForNewReleases\\\",\\n    \\\"title\\\": \\\"Release pubblicata\\\",\\n    \\\"body\\\": \\\"Il @RELEASEDATE:\\\"dd/MM/yyyy HH:mm:ss\\\"@ è stata pubblicata la Release 'test_rel'.\\\",\\n    \\\"link\\\": \\\"/#!/notificationsV2/releases/test_rel\\\",\\n    \\\"icon\\\": \\\"/Content/OperatorArea/Images/Notifications/release-64x64.png\\\"\\n  }\\n}\"\r\n  }\r\n}",
                TemplatedTitle = "",
                Parameters = new List<RM.NotificationParameter>()
                {
                    new RM.NotificationParameter { ParameterName = "ENVIRONMENT", ParameterValue = "dev", ParameterTypeID = 1, ToObfuscate = false},
                    new RM.NotificationParameter { ParameterName = "SESSIONID", ParameterValue = "nosession", ParameterTypeID = 1, ToObfuscate = false},
                    new RM.NotificationParameter { ParameterName = "TIMESTAMP", ParameterValue = "2019-04-09T00:00:00.000Z", ParameterTypeID = 3, ToObfuscate = false},
                    new RM.NotificationParameter { ParameterName = "RELEASE", ParameterValue = "release_test", ParameterTypeID = 1, ToObfuscate = false},
                    new RM.NotificationParameter { ParameterName = "USER", ParameterValue = "user_test", ParameterTypeID = 1, ToObfuscate = false},
                },
                Attachments = null,
                BaseTemplatedContent = null,
                CertificationType = CertificationTypes.None,
                MasterTemplateID = null,
                LanguageIsoCode = null,
                NotificationID = 181
            };

            var unescapedTemplate = Regex.Unescape(dto.TemplatedContent);
            

            var opSendNotification = new OPSendNotificationTemplate(dto);
            opSendNotification.UserContext = GetUserContext("ARUBA", "simone.fantini@aruba.it");
            opSendNotification.Run();

            // Test result
            Assert.IsTrue(opSendNotification.Result.Success, "Workflow not success: {0}", "");
        }

        [TestMethod]
        public void Test_WFSendNotificationTemplate()
        {
            var dto = new DTO.OPSendNotificationTemplate()
            {
                ChannelID = 1,
                Recipient = "s.fantini@fastcode.it",
                Sender = "comunicazioni@aruba.it",
                MessageFormatId = (int)MessageFormats.Html,
                ServiceTypeID = 63,
                TemplatedContent = "<div>\n  ciao\n  @ORDERID@\n   <br />\n  \n  {SNIPPET:ESec_Payment_Info|@ORDERID@}\n  \n  {FOR value IN DETTAGLI}\n  <div>\n    Descrizione: <span>@value.DESC@</span>\n    Qta: @value.QTA@<br />\n    Costo: @value.COSTO:\"N2\"@\n  </div>\n  {/END FOR DETTAGLI}\n  \n  grazie\n  \n</div>",
                TemplatedTitle = "Benvenuto ITA",
                Parameters = new List<RM.NotificationParameter>()
                {
                    new RM.NotificationParameter { ParameterName = "NOME", ParameterValue = "simo", ParameterTypeID = 1, ToObfuscate = false},
                    new RM.NotificationParameter { ParameterName = "ORDERID", ParameterValue = "1", ParameterTypeID = 2, ToObfuscate = false},
                    new RM.NotificationParameter { ParameterName = "DETTAGLI", ParameterValue = "[\n  {\n    \"COSTO\": \"5\",\n    \"DESC\": \"sss\",\n    \"QTA\": \"1\"\n  }\n]", ParameterTypeID = 11, ToObfuscate = false},
                    new RM.NotificationParameter { ParameterName = "DETTAGLI.COSTO", ParameterValue = null, ParameterTypeID = (int)ParameterTypes.Decimal, ToObfuscate = false},
                    new RM.NotificationParameter { ParameterName = "DETTAGLI.DESC", ParameterValue = null, ParameterTypeID = (int)ParameterTypes.String, ToObfuscate = false},
                    new RM.NotificationParameter { ParameterName = "DETTAGLI.QTA", ParameterValue = null, ParameterTypeID = (int)ParameterTypes.Int, ToObfuscate = false},
                },
                Attachments = null,
                BaseTemplatedContent = null,
                CertificationType = CertificationTypes.None,
                MasterTemplateID = 1,
                LanguageIsoCode = "it",
                NotificationID = 129
            };

            var opSendNotification = new OPSendNotificationTemplate(dto);
            opSendNotification.Run();

            // Test result
            Assert.IsTrue(opSendNotification.Result.Success, "Workflow not success: {0}", "");
        }

        [TestMethod]
        public void Test_WFSaveNotificationTemplates()
        {
            var dto = new List<DTO.SaveNotificationTemplateItemInternal>
                {
                    new DTO.SaveNotificationTemplateItemInternal
                    {
                        IsScoped = false,
                        ToDelete = false,
                        NotificationID = 129,
                        LanguageID = 1,
                        ChannelID = 3,
                        FormatID = 1,
                        TemplateTitle = "",
                        TemplateContent = "{\n  data: {\n    orderid: \"@ORDERID@\"\n  }\n}",
                        Attachments = new List<string>(),
                        Note = "test push",
                        MasterTemplateID = null,
                    },
                    new DTO.SaveNotificationTemplateItemInternal
                    {
                        IsScoped = false,
                        ToDelete = false,
                        NotificationID = 129,
                        LanguageID = 3,
                        ChannelID = 3,
                        FormatID = 1,
                        TemplateTitle = "Hi customer!",
                        TemplateContent = "Where are u from?",
                        Attachments = new List<string>(),
                        Note = "test push",
                        MasterTemplateID = null,
                    }
                };

            var op = new OPSaveNotificationTemplates(dto);
            op.UserContext = new UserContext() { UserName = "admin-infrastructure@aruba.it" };
            op.Run();
            Assert.IsTrue(op.Result.Success);
        }

        [TestMethod]
        public void TestFCMErrors()
        {
            var json = "{\r\n\t\"error\": {\r\n\t\t\"code\": 400,\r\n\t\t\"message\": \"Request contains an invalid argument.\",\r\n\t\t\"status\": \"INVALID_ARGUMENT\",\r\n\t\t\"details\": [{\r\n\t\t\t\t\"@type\": \"type.googleapis.com/google.firebase.fcm.v1.FcmError\",\r\n\t\t\t\t\"errorCode\": \"INVALID_ARGUMENT\"\r\n\t\t\t}, {\r\n\t\t\t\t\"@type\": \"type.googleapis.com/google.rpc.BadRequest\",\r\n\t\t\t\t\"fieldViolations\": [{\r\n\t\t\t\t\t\t\"field\": \"message.token\",\r\n\t\t\t\t\t\t\"description\": \"Invalid registration token\"\r\n\t\t\t\t\t}\r\n\t\t\t\t]\r\n\t\t\t}\r\n\t\t]\r\n\t}\r\n}";
            var fcmError = JsonConvert.DeserializeObject<FCMError>(json, new FCMErrorsJsonConverter());
            var result = FCMErrorExtensions.IsUnregisteredTokenError(fcmError);
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void Test_WFSendNotificationPUSH()
        {
            var dto = new DTO.OPSendNotificationTemplate()
            {
                Retries = 0,
                MaxRetries = 10,
                ChannelID = 3,
                Recipient = "cRgOX8wkaSc:APA91bFWGvL9wi87iijudd4L5nHuZGNZOjxPZdrfN9LvvzwVWyV1lBVgU3J303ulITf3t05m4ATD_sCIIjAf3Iqfkplb8XzXchKNo3pBWIxxN6yj1KbdhwspkOf0_LUrQ3b9yikGWiTi",
                MessageFormatId = (int)MessageFormats.PlainText,
                ServiceTypeID = 63,
                TemplatedTitle = "Hai un nuovo ordine",
                TemplatedContent = @"
{
    ""notification"": {
    ""title"": ""Nuovo ordine"",
    ""body"": ""Ordine @ORDERID@ generato con successo!""
    },
    ""data"": {
    ""orderID"": ""@ORDERID@"",
    ""name"": ""@NOME@""
    }
}",
                LanguageIsoCode = "",
                Sender = "???",
                NotificationID = 129,
                Parameters = new List<RM.NotificationParameter>
                {
                    new RM.NotificationParameter() { ParameterName = "ORDERID", ParameterTypeID = 1, ParameterValue = "1", ToObfuscate = false},
                    new RM.NotificationParameter() { ParameterName = "NOME", ParameterTypeID = 1, ParameterValue = "Simo", ToObfuscate = false},
                },
                Attachments = null,
                CertificationType = 0,
                MasterTemplateID = null,
                BaseTemplatedContent = null,
            };

            var opSendNotification = new OPSendNotificationTemplate(dto);
            opSendNotification.UserContext = new UserContext
            {
                UserName = "admin-infrastructure@aruba.it"
            };
            opSendNotification.Run();

            // Test result
            Assert.IsTrue(opSendNotification.Result.Success, "Workflow not success: {0}", "");
        }

        [TestMethod]
        public void Test_EscapeSingleQuote()
        {
            JToken json = JToken.Parse(" {      \"test\": \"testValue\",      \"id\": \"65656565\"   }");
            var escapedNormalJson = HMSProvider.EscapeSingleQuotes(json);
            Assert.AreEqual(json.ToString().Trim(), escapedNormalJson.ToString().Trim());


            JToken jsonWithSingleQuote = JToken.Parse(" {      \"test\": \"test'Value\",      \"id\": \"6565'6565\"   }");
            var escapedSingleQuotedJson = HMSProvider.EscapeSingleQuotes(jsonWithSingleQuote);
            var expectedJson = JObject.Parse("{      \"test\": \"test\\\\'Value\",      \"id\": \"6565\\\\'6565\"   }");
            Assert.AreEqual(expectedJson.ToString().Trim(), escapedSingleQuotedJson.ToString().Trim());

        }

        [TestMethod]
        public void Test_CreatePayload()
        {
            string payLoad = HMSProvider.CreatePayload(
                "{    \"apns\": {      \"payload\": {        \"aps\": {          \"alert\": \"Test 'di Lay\",          \"sound\": \"\",          \"content-available\": 1        }      }    },    \"android\": {      \"data\": {        \"text\": \"Test di Lay\"      }    },    \"data\": {      \"cid\": \"\",      \"id\": \"\",      \"pid\": \"0\"    }  }",
                new PushRecipient("Token", "AKgZcWFBysVaZrempOUV3ytgTSlFsf6QHo8Dl7e2HHfVu-OAg8oeE3iWNjw7EPLU4IzGJFHzlqSHh-RMfVYCeudZtKpyg9ZcVe6V0rpUWcwqEJDs3v1qrLWMH_REa5OBMg")
                );

            Assert.AreEqual(
                "{\"message\":{\"apns\":{\"payload\":{\"aps\":{\"alert\":\"Test \\\\'di Lay\",\"sound\":\"\",\"content-available\":1}},\"hms_options\":{\"target_user_type\":1}},\"android\":{\"data\":\"{'text':'Test di Lay','cid':'','id':'','pid':'0'}\"},\"data\":\"{'cid':'','id':'','pid':'0'}\",\"token\":[\"AKgZcWFBysVaZrempOUV3ytgTSlFsf6QHo8Dl7e2HHfVu-OAg8oeE3iWNjw7EPLU4IzGJFHzlqSHh-RMfVYCeudZtKpyg9ZcVe6V0rpUWcwqEJDs3v1qrLWMH_REa5OBMg\"]}}",
                payLoad);
        }

        [TestMethod]
        public void Test_HMSProvider_AndroidNotValorized()
        {
            var model = new NOTIFICATIONV2_ModelInterface(null);
            var config = model.GetSendingProviderInfo(77, 3, CertificationTypes.None);
            var provider = new ArubaPushProvider(config.ProviderConfig);
            var msg = new Message
            {
                Title = "",
                // OLD HMS Content = "{    \"apns\": {      \"payload\": {        \"aps\": {          \"alert\": \"Test di Lay\",          \"sound\": \"\",          \"content-available\": 1        }      }    },    \"android\": {      \"data\": {        \"text\": \"Test di Lay\"      }    },    \"data\": {      \"cid\": \"test valore\",      \"id\": \"test valore \",      \"pid\": \"0\"    }  }",
                Content = "{    \"apns\": {      \"payload\": {        \"aps\": {          \"alert\": \"Test di Lay\",          \"sound\": \"\",          \"content-available\": 1        }    }  },    \"data\": {    \"text\": \"Test di Lay\",  \"cid\": \"test valore\",      \"id\": \"test valore \",      \"pid\": \"0\"    }  }",

                Format = MessageFormats.PlainText,
                Recipient = "<Recipient><Type>Token</Type><Value>AKgZcWFBysVaZrempOUV3ytgTSlFsf6QHo8Dl7e2HHfVu-OAg8oeE3iWNjw7EPLU4IzGJFHzlqSHh-RMfVYCeudZtKpyg9ZcVe6V0rpUWcwqEJDs3v1qrLWMH_REa5OBMg</Value><Provider>HMS</Provider></Recipient>"
            };
            var result = provider.Send(msg);
        }

        [TestMethod]
        public void Test_HMSProvider_AndroidValorized()
        {
            var model = new NOTIFICATIONV2_ModelInterface(null);
            var config = model.GetSendingProviderInfo(77, 3, CertificationTypes.None);
            var provider = new ArubaPushProvider(config.ProviderConfig);
            var msg = new Message
            {
                Title = "",
                Content = "{    \"apns\": {      \"payload\": {        \"aps\": {          \"alert\": \"Test di Lay\",          \"sound\": \"\",          \"content-available\": 1        }      }    },    \"android\": {      \"data\": {        \"text\": \"Test di L'ay\"      }    },    \"data\": {      \"cid\": \"test valore 2\",      \"id\": \"test valore2 \",      \"pid\": \"1\"    }  }",
                //NEW HMS Content = "{    \"apns\": {      \"payload\": {        \"aps\": {          \"alert\": \"Test di Lay\",          \"sound\": \"\",          \"content-available\": 1        }    }  },    \"data\": {    \"text\": \"Test di Lay\",  \"cid\": \"test valore\",      \"id\": \"test valore \",      \"pid\": \"0\"    }  }",

                Format = MessageFormats.PlainText,
                Recipient = "<Recipient><Type>Token</Type><Value>AKgZcWFBysVaZrempOUV3ytgTSlFsf6QHo8Dl7e2HHfVu-OAg8oeE3iWNjw7EPLU4IzGJFHzlqSHh-RMfVYCeudZtKpyg9ZcVe6V0rpUWcwqEJDs3v1qrLWMH_REa5OBMg</Value><Provider>HMS</Provider></Recipient>"
            };
            var result = provider.Send(msg);
        }

        [TestMethod]
        public void Test_TEMP()
        {
            var model = new NOTIFICATIONV2_ModelInterface(null);
            var config = model.GetSendingProviderInfo(76, 3, CertificationTypes.None);
            var provider = new ArubaPushProvider(config.ProviderConfig);
            var msg = new Message
            {
                Title = "",
                Content = "{\"apns\": {\"payload\": {\"aps\": {\"sound\": \"default\",\"content-available\": 1,\"alert\" : {\"title\": \"Autorizza l'accesso alla webmail PEC\",\"subtitle\": \"Identificativo transazione: @TRANSACTION_ID@\"}}}},\"android\": {\"data\" : {\"text\": \"Autorizza l'accesso alla webmail PEC\",\"subtext\": \"Identificativo transazione: @TRANSACTION_ID@\"}},\"data\": {\"notificationtype\": \"1\",\"nonce\": \"@TRANSACTION_NONCE@\",\"state\": \"@STATE@\",\"idLogin\": \"@ID_LOGIN@\",\"applicativo\": \"@APPLICATION@\",\"username\": \"@USERNAME@\",\"dispositivo\": \"@DEVICE@\",\"nazione\": \"@COUNTRY@\",\"ip\": \"@IP@\"}}",
                //NEW HMS Content = "{    \"apns\": {      \"payload\": {        \"aps\": {          \"alert\": \"Test di Lay\",          \"sound\": \"\",          \"content-available\": 1        }    }  },    \"data\": {    \"text\": \"Test di Lay\",  \"cid\": \"test valore\",      \"id\": \"test valore \",      \"pid\": \"0\"    }  }",

                Format = MessageFormats.PlainText,
                Recipient = "<Recipient><Type>Token</Type><Value>AKgZcWFBysVaZrempOUV3ytgTSlFsf6QHo8Dl7e2HHfVu-OAg8oeE3iWNjw7EPLU4IzGJFHzlqSHh-RMfVYCeudZtKpyg9ZcVe6V0rpUWcwqEJDs3v1qrLWMH_REa5OBMg</Value><Provider>HMS</Provider></Recipient>"
            };
            var result = provider.Send(msg);
        }


        [TestMethod]
        public void Test_FCMProvider()
        {
            var model = new NOTIFICATIONV2_ModelInterface(null);
            var config = model.GetSendingProviderInfo(77, 3, CertificationTypes.None);
            var provider = new ArubaPushProvider(config.ProviderConfig);
            var msg = new Message
            {
                Title = "Test",
                Content = "{    \"apns\": {      \"payload\": {        \"aps\": {\"alert\": \"Alert content\",          \"sound\": \"\",          \"content-available\": 1        }    }  },    \"data\": {    \"text\": \"Test di Lay\",  \"cid\": \"test valore\",      \"id\": \"test valore \",      \"pid\": \"0\"    }  }",
                Format = MessageFormats.PlainText,
                Recipient = "<Recipient><Type>Token</Type><Value>f7nAM_vhBEEMkGURYMGOqB:APA91bHRC5GnMW_s0qym1vkyG1tYMDPGXIi5y5UwRDwJcMBP7xzh5kXo1Jr2szw8tIK2i5OuYtS17abmo6ug86DOfPwtyKxG0cNwfS1TyXhIvzGBFlhXN_C7Q0-JTM-Ku2dFXyMrE7lZ</Value><Provider>FCM</Provider></Recipient>"
            };
            var result = provider.Send(msg);
        }

        [TestMethod]
        public void Test_FCMProviderParsing()
        {
            var config = "{\"FCM\":{\"Enabled\": true,\"ServiceAccountKey\":{\"IsCrypted\":true,\"SecureData\":\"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\"},\"ServerKey\":{\"IsCrypted\":true,\"SecureData\":\"3l8aaPxQaon8x3AVPnx07M17N8wJ+h4N8M3VRJI0oUfC4/PsbGsD4bAUJpJ64zyA9sVbgQ9xDJNTdLNbO9AEa2GW149Q0o5w9y3kTlI5/eI9PqDMdNSHi1sVXEmm1yYj0TdsjsLe0ukZj3hRpDlCQJVHd9vsKkz77nO7Z+60rwHksgELdNMK4KpCBqBfx+5t5gtF87IZ1x0B54+65WevrA==\"}},\"HMS\":{\"Enabled\":false}}";
            var provider = new ArubaPushProvider(config);
            Assert.IsNotNull(provider);
        }

        [TestMethod]
        public void Test_GetAndroidData()
        {
            string noJsonValorized          = "{    \"apns\": {      \"payload\": {        \"aps\": {          \"alert\": \"Test di Lay\",          \"sound\": \"\",          \"content-available\": 1        }      }    },    \"android\": {        },      }";
            string onlyMessageDataValorized = "{    \"apns\": {      \"payload\": {        \"aps\": {          \"alert\": \"Test di Lay\",          \"sound\": \"\",          \"content-available\": 1        }    }  },    \"data\": {    \"text\": \"Test di Lay\",  \"cid\": \"test valore\",      \"id\": \"test valore \",      \"pid\": \"0\"    }  }";
            string onlyAndroidDataValorized = "{    \"apns\": {      \"payload\": {        \"aps\": {          \"alert\": \"Test di Lay\",          \"sound\": \"\",          \"content-available\": 1        }      }    },    \"android\": {      \"data\": {        \"text\": \"Test di Lay\"      }    } }";
            string bothValorized            = "{    \"apns\": {      \"payload\": {        \"aps\": {          \"alert\": \"Test di Lay\",          \"sound\": \"\",          \"content-available\": 1        }      }    },    \"android\": {      \"data\": {        \"text\": \"Test di Lay androiddata\"      }    },    \"data\": {    \"text\": \"Test di Lay messagedata\",  \"cid\": \"test valore\",      \"id\": \"test valore \",      \"pid\": \"1\"    }  }";

            var noJsonValorizedObject = JsonConvert.DeserializeObject<JObject>(noJsonValorized);
            var onlyAndroidDataValorizedObject = JsonConvert.DeserializeObject<JObject>(onlyAndroidDataValorized);
            var onlyMessageDataValorizedObject = JsonConvert.DeserializeObject<JObject>(onlyMessageDataValorized);
            var bothValorizedObject = JsonConvert.DeserializeObject<JObject>(bothValorized);

            JToken noJsonValorizedResult = HMSProvider.GetAndroidData(noJsonValorizedObject);
            JToken onlyAndroidDataValorizedResult = HMSProvider.GetAndroidData(onlyAndroidDataValorizedObject);
            JToken onlyMessageDataValorizedResult = HMSProvider.GetAndroidData(onlyMessageDataValorizedObject);
            JToken bothValorizedResult = HMSProvider.GetAndroidData(bothValorizedObject);

            Assert.AreEqual(null, noJsonValorizedResult);
            Assert.AreEqual("{\r\n  \"data\": \"{'text':'Test di Lay'}\"\r\n}", onlyAndroidDataValorizedResult.ToString());
            Assert.AreEqual(null, onlyMessageDataValorizedResult);
            Assert.AreEqual("{\r\n  \"data\": \"{'text':'Test di Lay messagedata','cid':'test valore','id':'test valore ','pid':'1'}\"\r\n}", bothValorizedResult.ToString());
            //var messageData = JsonConvert.DeserializeObject<JObject>(content);
        }


        [TestMethod]
        public void Test_GetMessageData()
        {
            string onlyMessageDataValorized = " {    \"text\": \"Test di Lay\",  \"cid\": \"test valore\",      \"id\": \"test valore \",      \"pid\": \"0\"    }";
            var onlyMessageData = JsonConvert.DeserializeObject<JObject>(onlyMessageDataValorized);
            string resultOnlymessageData = HMSProvider.GetMessageData(onlyMessageData);

            Assert.AreEqual("{'text':'Test di Lay','cid':'test valore','id':'test valore ','pid':'0'}", resultOnlymessageData);

        }
        [TestMethod]
        public void Test_SubscribeToTopic()
        {
            var dto = new DTO.SubscribeToTopic
            {
                DeviceID = "c00N4Afv8As:APA91bGP2Zg-cxo8DknOYHJcFQ6qQsoJ4p5KsZKFtFzfuGSv8xjk0ie6uqwjj2IYs8BWmSFYkSsL82bZQnE9cXW8ZdEOljA9kUdqQdwvUp_-iQ1esM2PmIDX-LayWkqlUMhWuWATU8jx",
                ServiceTypeCode = "TEST1",
                TopicName = "NotificationsV2",
                Provider = "FCM"
            };

            var op = new OPSubscribeToTopic(dto);
            op.UserContext = new UserContext() { UserName = "admin-infrastructure@aruba.it" };
            op.Run();
        }

        [TestMethod]
        public void Test_UnsubscribeFromTopic()
        {
            var model = new NOTIFICATIONV2_ModelInterface(null);
            var config = model.GetSendingProviderInfo(63, 3, CertificationTypes.None);
            var provider = new ArubaPushProvider(config.ProviderConfig);
            provider.UnsubscribeFromTopic(
                "/topics/movies",
                "c00N4Afv8As:APA91bGP2Zg-cxo8DknOYHJcFQ6qQsoJ4p5KsZKFtFzfuGSv8xjk0ie6uqwjj2IYs8BWmSFYkSsL82bZQnE9cXW8ZdEOljA9kUdqQdwvUp_-iQ1esM2PmIDX-LayWkqlUMhWuWATU8jx",
                "FCM");
        }

        [TestMethod]
        [ExpectedException(typeof(WorkflowOperationException), AllowDerivedTypes = true)]
        public void Test_SendNotificationBL_ShouldFailForArrayParameterTypeMismatch()
        {
            var userContext = GetUserContext("ARUBA", "admin-infrastructure@aruba.it");
            var bl = new SendNotificationBL(userContext);
            var dto = new DTO.SendNotification
            {
                Addresses = new List<string> { "s.fantini@fastcode.it" },
                NotificationTypeCode = "SollecitoPag",
                ServiceTypeCode = "TEST1",
                Parameters = new DTO.SendNotificationParametersCollection
                {
                    new DTO.SendNotificationParameter { ParameterName = "NOME", ParameterValue = "test" },
                    new DTO.SendNotificationParameter { ParameterName = "ORDERID", ParameterValue = "1" },
                }
            };
            dto.Parameters.Add(new DTO.SendNotificationParameter
            {
                ParameterName = "DETTAGLI",
                ParameterValue = JsonConvert.SerializeObject(new object[]
                {
                    new
                    {
                        COSTO = "2.50",
                        DESC = "AA",
                        QTA = "1"
                    },
                    new
                    {
                        COSTO = "XXX",
                        DESC = "AA",
                        QTA = "1"
                    },
                })
            });
            bl.BuildSendNotificationWorkflowDTO(dto);
        }

        [TestMethod]
        [ExpectedException(typeof(WorkflowOperationException), AllowDerivedTypes = true)]
        public void Test_SendNotificationBL_ShouldFailForParameterTypeMismatch()
        {
            var userContext = GetUserContext("ARUBA", "admin-infrastructure@aruba.it");
            var bl = new SendNotificationBL(userContext);
            var dto = new DTO.SendNotification
            {
                Addresses = new List<string> { "s.fantini@fastcode.it" },
                NotificationTypeCode = "SollecitoPag",
                ServiceTypeCode = "TEST1",
                Parameters = new DTO.SendNotificationParametersCollection
                {
                    new DTO.SendNotificationParameter { ParameterName = "NOME", ParameterValue = "test" },
                    new DTO.SendNotificationParameter { ParameterName = "ORDERID", ParameterValue = "XXX" },
                }
            };
            dto.Parameters.Add(new DTO.SendNotificationParameter
            {
                ParameterName = "DETTAGLI",
                ParameterValue = JsonConvert.SerializeObject(new object[]
                {
                    new
                    {
                        COSTO = "1.90",
                        DESC = "AA",
                        QTA = "1"
                    }
                })
            });
            bl.BuildSendNotificationWorkflowDTO(dto);
        }

        [TestMethod]
        public void Test_SendNotificationBL()
        {
            var userContext = GetUserContext("ARUBA", "admin-infrastructure@aruba.it");
            var bl = new SendNotificationBL(userContext);
            var dto = new DTO.SendNotification
            {
                Addresses = new List<string> { "s.fantini@fastcode.it" },
                NotificationTypeCode = "SollecitoPag",
                ServiceTypeCode = "TEST1",
                Parameters = new DTO.SendNotificationParametersCollection
                {
                    new DTO.SendNotificationParameter { ParameterName = "NOME", ParameterValue = "test" },
                    new DTO.SendNotificationParameter { ParameterName = "ORDERID", ParameterValue = "1" },
                }
            };
            dto.Parameters.Add(new DTO.SendNotificationParameter
            {
                ParameterName = "DETTAGLI",
                ParameterValue = JsonConvert.SerializeObject(new object[]
                {
                    new
                    {
                        COSTO = "1",
                        DESC = "AA",
                        QTA = "1"
                    }
                })
            });
            bl.BuildSendNotificationWorkflowDTO(dto);
        }

        [TestMethod]
        public void TestSendNotificationBL_DateTimeValidation()
        {
            SendNotificationBL.ValidateParametersTypes(
                new DTO.SendNotificationParametersCollection
                {
                    new DTO.SendNotificationParameter { ParameterName = "DATA", ParameterValue = "2019-04-09T00:00:00.00" }
                },
                new List<RM.Parameter>
                {
                    new RM.Parameter { ParameterName = "DATA", ParameterTypeID = (int)ParameterTypes.DateTime}
                }
            );

        }

        [TestMethod]
        public void Test_CheckForNewReleases()
        {
            var dto = new DTO.CheckForNewReleases
            {
                SchedulerName = "NOTIFICATIONSV2_MONGODB_SYNC"
            };

            var op = new OPCheckForNewReleases(dto);
            op.Run();

            Assert.IsTrue(op.Result.Success);
        }
    }

}
