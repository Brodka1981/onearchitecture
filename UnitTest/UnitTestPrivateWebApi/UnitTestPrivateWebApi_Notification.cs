//using System;
//using System.Configuration;
//using System.Collections.Generic;
//using System.Collections.ObjectModel;
//using System.Linq;
//using System.Net;
//using System.Net.Http;
//using System.Net.Mail;

//using Microsoft.VisualStudio.TestTools.UnitTesting;

//using Aruba.Business.ReadModel;
//using Aruba.Business.DTO;

//using Aruba.Notifications.Private.Controllers.Notifications;

//using UnitTest.Common.EF.ArubaNotification;

//using UnitTestPrivateWebApi.Fakes;
//using UnitTest.Common;


//namespace UnitTestWebApi
//{
//    [TestClass]
//    public class UnitTest_WebApi_Private_Notification : UnitTestPrivateWebApiBase
//    {
//        #region private properties

//        #region static

//        private static string MailChannel_SmtpClient_Host
//        {
//            get
//            {
//                var mailChannel_SmtpClient_Host = ConfigurationManager.AppSettings["MailChannel_SmtpClient_Host"];
//                if (string.IsNullOrWhiteSpace(mailChannel_SmtpClient_Host))
//                {
//                    throw new ConfigurationErrorsException("AppSetting 'MailChannel_SmtpClient_Host' is required");
//                }
//                return mailChannel_SmtpClient_Host;
//            }
//        }

//        private static int? MailChannel_SmtpClient_Port
//        {
//            get
//            {
//                var mailChannel_SmtpClient_Port = ConfigurationManager.AppSettings["MailChannel_SmtpClient_Port"];
//                if (string.IsNullOrWhiteSpace(mailChannel_SmtpClient_Port))
//                {
//                    return null;
//                }
//                return Convert.ToInt32(mailChannel_SmtpClient_Port);
//            }
//        }

//        private static string MailChannel_SmtpClient_FromAddress
//        {
//            get
//            {
//                var mailChannel_SmtpClient_FromAddress = ConfigurationManager.AppSettings["MailChannel_SmtpClient_FromAddress"];
//                if (string.IsNullOrWhiteSpace(mailChannel_SmtpClient_FromAddress))
//                {
//                    throw new ConfigurationErrorsException("AppSetting 'MailChannel_SmtpClient_FromAddress' is required");
//                }
//                return mailChannel_SmtpClient_FromAddress;
//            }
//        }
        
//        private static string MailChannel_SmtpClient_Username
//        {
//            get
//            {
//                return ConfigurationManager.AppSettings["MailChannel_SmtpClient_Username"];
//            }
//        }

//        private static string MailChannel_SmtpClient_Password
//        {
//            get
//            {
//                return  ConfigurationManager.AppSettings["MailChannel_SmtpClient_Password"];
//            }
//        }
       
//        #endregion

//        #endregion

//        #region Tests for method: PostNotificationEvent

//        [TestMethod]
//        public void TestPostNotificationEvent_Expired_OK()
//        {
//            this.TestPostNotificationEvent(true, false, false, false, false);
//        }
   
//        [TestMethod]
//        public void TestPostNotificationEvent_NotExpired_OK()
//        {
//            this.TestPostNotificationEvent(false, false, false, false, false);
//        }

//        [TestMethod]
//        public void TestPostNotificationEvent_Parameters_Less_KO()
//        {
//            this.TestPostNotificationEvent(false, true, false, false, false);
//        }

//        [TestMethod]
//        public void TestPostNotificationEvent_Parameters_More_KO()
//        {
//            this.TestPostNotificationEvent(false, false, true, false, false);
//        }

//        [TestMethod]
//        public void TestPostNotificationEvent_MailChannel_Exception()
//        {
//            this.TestPostNotificationEvent(false, false, false, true, false);
//        }

//        [TestMethod]
//        public void TestPostNotificationEvent_Template_NotExists()
//        {
//            this.TestPostNotificationEvent(false, false, false, false, true);
//        }

//        [TestMethod]
//        public void TestPostNotificationEvent_SmsChannel_NotImplementedException()
//        {
//            var controller = new NotificationsController();

//            ConfigureController(controller, HttpMethod.Post, "PostNotificationEvent");

//            var postDeliveryData_List = new List<PostDeliveryData>();
//            postDeliveryData_List.Add(new PostDeliveryData
//            {
//                ID = Guid.NewGuid(),
//                ChannelID = (int)Aruba.Business.DTO.Enums.DeliveryChannel.Sms,
//                Recipient = "toMailAddress1@test.test",
//            });
//            postDeliveryData_List.Add(new PostDeliveryData
//            {
//                ID = Guid.NewGuid(),
//                ChannelID = (int)Aruba.Business.DTO.Enums.DeliveryChannel.Mail,
//                Recipient = "toMailAddress2@test.test",
//            });

//            try
//            {
//                controller.PostNotificationEvent(new PostNotificationEvent
//                {
//                    CompanyID = UnitTestPrivateWebApiBase.DefaultCompanyCodeWebSol,
//                    DeliveryData = postDeliveryData_List,
//                });

//                Assert.Fail();
//            }
//            catch (NotImplementedException notImplementedException)
//            {
//                Assert.IsTrue(notImplementedException.Message.ToLower() == "sms delivery type is not implemented");
//            }
//            catch (Exception)
//            {
//                Assert.Fail();
//            }
//        }
        
//        #endregion

//        #region private methods

//        private void TestPostNotificationEvent(bool isExpired, bool parameters_less_KO, bool parameters_more_KO, 
//            bool mailChannel_Exception, bool template_NotExists)
//        {

//                var languages_List = this.ArubaNotification_DbContext.Languages.ToList();

//                    // prepare db

//                    var parameters_List = new List<UnitTest.Common.EF.ArubaNotification.Parameters>();
//                    if (!parameters_less_KO)
//                    {
//                        parameters_List.Add(new UnitTest.Common.EF.ArubaNotification.Parameters
//                        {
//                            IsMandatory = true,
//                            ParameterName = "PAR1",
//                        });
//                    }
//                    parameters_List.Add(new UnitTest.Common.EF.ArubaNotification.Parameters
//                    {
//                        IsMandatory = true,
//                        ParameterName = "PAR2",
//                    });
//                    parameters_List.Add(new UnitTest.Common.EF.ArubaNotification.Parameters
//                    {
//                        IsMandatory = false,
//                        ParameterName = "PAR3",
//                    });

//                    this.ArubaNotification_DbContext.ParameterTypes.Add(new UnitTest.Common.EF.ArubaNotification.ParameterTypes
//                    {
//                        ParameterTypeID = Get_ParameterTypeID_NotExists(),
//                        Description = "UnitTest_ParameterTypes_Description",
//                        CreatedBy = "UnitTest_ParameterTypes_CreatedBy",
//                        CreatedOnUtc = DateTime.UtcNow,
//                        Parameters = parameters_List,
//                    });

//                    var notificationTemplate_List = new List<UnitTest.Common.EF.ArubaNotification.NotificationTemplate>();
//                    notificationTemplate_List.Add(new UnitTest.Common.EF.ArubaNotification.NotificationTemplate
//                    {
//                        ChannelID = (int)Aruba.Business.DTO.Enums.DeliveryChannel.Mail,
//                        TemplateContent = "test1 @PAR1@ test2 @PAR2@ test3 @PAR3@",
//                        TemplateTitle = "test1 title",
//                        LanguageID = (template_NotExists ? Get_LanguageID_NotExists() :
//                            languages_List[0].LanguageID)
//                    });
//                    notificationTemplate_List.Add(new UnitTest.Common.EF.ArubaNotification.NotificationTemplate
//                    {
//                        ChannelID = (int)Aruba.Business.DTO.Enums.DeliveryChannel.Mail,
//                        TemplateContent = "test1 test1 @PAR1@ test2 test2 @PAR2@ test3 test3 @PAR3@",
//                        TemplateTitle = "test1 test1 title",
//                        LanguageID = languages_List[1].LanguageID,
//                    });

//                    var notification = new UnitTest.Common.EF.ArubaNotification.Notification
//                    {
//                        NotificationID = Get_NotificationID_NotExists(),
//                        CompanyID = UnitTest_WebApi_Private_Notification.DefaultCompanyCodeWebSol,
//                        NotificationTypes = new UnitTest.Common.EF.ArubaNotification.NotificationTypes
//                        {
//                            NotificationTypeID = Get_NotificationTypesID_NotExists(),
//                            NotificationTypeDescription = "UnitTest_NotificationTypeDescription",
//                        },
//                        NotificationTemplate = notificationTemplate_List,
//                        Parameters = parameters_List,
//                        ProductID = 1,
//                        ProductFamilyID = 1,
//                        Description = "UnitTest_Notification_Description",
//                        CreatedBy = "UnitTest_Notification_CreatedBy",
//                        CreatedOnUtc = DateTime.UtcNow,
//                    };

//                    this.ArubaNotification_DbContext.Notification.Add(notification);
//                    this.ArubaNotification_DbContext.SaveChanges();

//                    // prepare request

//                    var postNotificationEventParameter_List = new List<PostNotificationEventParameter>();
//                    postNotificationEventParameter_List.Add(new PostNotificationEventParameter
//                    {
//                        Name = "PAR1",
//                        Value = "111",
//                    });
//                    postNotificationEventParameter_List.Add(new PostNotificationEventParameter
//                    {
//                        Name = "PAR2",
//                        Value = "222",
//                    });

//                    if (parameters_more_KO)
//                    {
//                        postNotificationEventParameter_List.Add(new PostNotificationEventParameter
//                        {
//                            Name = "PAR4",
//                            Value = "444",
//                        });
//                    }

//                    var postDeliveryData_List = new List<PostDeliveryData>();
//                    postDeliveryData_List.Add(new PostDeliveryData
//                    {
//                        ID = Guid.NewGuid(),
//                        ChannelID = (int)Aruba.Business.DTO.Enums.DeliveryChannel.Mail,
//                        Recipient = "toMailAddress1@test.test", 
//                    });
//                    postDeliveryData_List.Add(new PostDeliveryData
//                    {
//                        ID = Guid.NewGuid(),
//                        ChannelID = (int)Aruba.Business.DTO.Enums.DeliveryChannel.Mail,
//                        Recipient = "toMailAddress2@test.test",
//                    });

//                    var postNotificationEvent = new PostNotificationEvent
//                    {
//                        Username = "UnitTest_PostNotificationEvent",
//                        CompanyID = UnitTestPrivateWebApiBase.DefaultCompanyCodeWebSol,
//                        NotificationTypeID = notification.NotificationTypeID,
//                        ProductID = notification.ProductID.Value,
//                        ProductFamilyID = notification.ProductFamilyID.Value,
//                        OrderID = 666,
//                        ServiceID = 1,
//                        ServiceTypeID = 2,
//                        UserID = 3,
//                        LanguageID = languages_List[0].LanguageID,
//                        IsExpired = isExpired,
//                        NotificationEventParameters = postNotificationEventParameter_List,
//                        DeliveryData = postDeliveryData_List,
//                    };

//                    // init SmtpClientWrapper
//                    var controller = new NotificationsController();
//                    controller.SmtpClientWrapper = new SmtpClientWrapper_Fake
//                    {
//                        Send_Action = (send_Called_Count, mailMessage, host, port, credentialsByHost) =>
//                        {
//                            if (mailChannel_Exception && send_Called_Count == 1)
//                            {
//                                throw new SmtpException("Send Exception (" + send_Called_Count.ToString() + ")");
//                            }

//                            var mailBody = notificationTemplate_List[0].TemplateContent;
//                            foreach (var parameters in parameters_List)
//                            {
//                                var parameterValue = postNotificationEvent.NotificationEventParameters
//                                        .Where(p => p.Name == parameters.ParameterName)
//                                        .Select(p => p.Value).SingleOrDefault();

//                                mailBody = mailBody.Replace(
//                                    "@" + parameters.ParameterName + "@", parameterValue);
//                            }

//                            Assert.AreEqual(UnitTest_WebApi_Private_Notification.MailChannel_SmtpClient_Host, host);
//                            Assert.AreEqual(UnitTest_WebApi_Private_Notification.MailChannel_SmtpClient_Port, port);

//                            Assert.AreEqual(UnitTest_WebApi_Private_Notification.MailChannel_SmtpClient_Username,
//                                ((NetworkCredential)credentialsByHost).UserName);

//                            Assert.AreEqual(UnitTest_WebApi_Private_Notification.MailChannel_SmtpClient_Password,
//                                ((NetworkCredential)credentialsByHost).Password);

//                            Assert.AreEqual(UnitTest_WebApi_Private_Notification.MailChannel_SmtpClient_FromAddress,
//                                mailMessage.From.Address);

//                            Assert.AreEqual(postDeliveryData_List[send_Called_Count - 1].Recipient,
//                                mailMessage.To[0].Address);

//                            Assert.AreEqual(notificationTemplate_List[0].TemplateTitle, mailMessage.Subject);

//                            Assert.AreEqual(mailBody, mailMessage.Body);
//                        }
//                    };

//                    // send request
//                    ConfigureController(controller, HttpMethod.Post, "PostNotificationEvent");

//                    var apiResponse = controller.PostNotificationEvent(postNotificationEvent);

//                    // assert
//                    if (!parameters_less_KO && !parameters_more_KO)
//                    {
//                        Assert.AreEqual(!apiResponse.Body.DeliveryData.Any(dd=>!dd.Success), apiResponse.Success);

//                        Assert.AreEqual(postDeliveryData_List.Count, apiResponse.Body.DeliveryData.Count());

//                        Assert.AreEqual(template_NotExists?0: postDeliveryData_List.Count,
//                            ((SmtpClientWrapper_Fake)controller.SmtpClientWrapper).Send_Called_Count);

//                        for (var i = 0; i < postDeliveryData_List.Count; i++)
//                        {
//                            var deliveryData_Response = apiResponse.Body.DeliveryData
//                                .Where(dd => dd.ID == postDeliveryData_List[i].ID).SingleOrDefault();

//                            Assert.IsNotNull(deliveryData_Response);

//                            if (template_NotExists)
//                            {
//                                Assert.IsFalse(deliveryData_Response.Success);

//                                Assert.IsTrue(deliveryData_Response.Message.ToLower().Contains("template not exists"));
//                            }
//                            else if (mailChannel_Exception && i == 0)
//                            {
//                                Assert.IsFalse(deliveryData_Response.Success);

//                                Assert.AreEqual("Send Exception (" + (i + 1) + ")", deliveryData_Response.Message);
//                            }
//                            else
//                            {
//                                Assert.IsTrue(deliveryData_Response.Success);
//                            }
//                        }

//                        var notificationEvent = this.ArubaNotification_DbContext.NotificationEvent
//                            .Where(ne => ne.NotificationID == notification.NotificationID)
//                            .SingleOrDefault();

//                        Assert.IsNotNull(notificationEvent);

                      
//                        Assert.AreEqual(postNotificationEvent.CompanyID, notificationEvent.CompanyID);
//                        Assert.AreEqual(postNotificationEvent.IsExpired, notificationEvent.IsExpired);
//                        Assert.AreEqual(postNotificationEvent.UserID, notificationEvent.CustomerID);                        
//                        Assert.AreEqual(postNotificationEvent.ServiceID, notificationEvent.ServiceID);
//                        Assert.AreEqual(postNotificationEvent.OrderID, notificationEvent.OrderID);

//                        Assert.IsNotNull(notificationEvent.NotifiedOnUtc);

//                        Assert.IsNull(notificationEvent.ReadOnUtc);
//                        Assert.AreEqual(false, notificationEvent.IsRead);

//                        Assert.IsNull(notificationEvent.ModifiedBy);
//                        Assert.IsNull(notificationEvent.ModifiedOnUtc);

//                        Assert.AreEqual(postNotificationEvent.Username, notificationEvent.CreatedBy);
//                        Assert.IsNotNull(notificationEvent.CreatedOnUtc);

//                        var notificationEventParameters_List = this.ArubaNotification_DbContext.NotificationEventParameters
//                            .Where(nep => nep.NotificationEventID == notificationEvent.NotificationEventID)
//                            .ToList();

//                        Assert.AreEqual(postNotificationEventParameter_List.Count, notificationEventParameters_List.Count);

//                        foreach (var notificationEventParameter in notificationEventParameters_List)
//                        {
//                            var postNotificationEventParameter = postNotificationEventParameter_List
//                                .Where(nep =>  nep.Name == notificationEventParameter.ParameterName &&
//                                    nep.Value == notificationEventParameter.ParameterValue)
//                                .SingleOrDefault();

//                            Assert.IsNotNull(postNotificationEventParameter);

//                            Assert.AreEqual(notification.NotificationID, notificationEventParameter.NotificationID);

//                            Assert.IsNull(notificationEventParameter.ModifiedBy);
//                            Assert.IsNull(notificationEventParameter.ModifiedOnUtc);

//                            Assert.AreEqual(postNotificationEvent.Username, notificationEvent.CreatedBy);
//                            Assert.IsNotNull(notificationEventParameter.CreatedOnUtc);
//                        }

//                        var deliverData_List = this.ArubaNotification_DbContext.DeliverData
//                            .Where(dd => dd.NotificationEventID  == notificationEvent.NotificationEventID)
//                            .ToList();

//                        Assert.AreEqual(postDeliveryData_List.Count, deliverData_List.Count);

//                        foreach (var deliverData in deliverData_List)
//                        {
//                            var postDeliveryData = postDeliveryData_List
//                                .Where(pdd => pdd.ID == deliverData.ID)
//                                .SingleOrDefault();
                          
//                            Assert.IsNotNull(postDeliveryData);

//                            Assert.AreEqual(postDeliveryData.Recipient, deliverData.Recipient);
//                            Assert.AreEqual(postDeliveryData.ChannelID, deliverData.ChannelID);

//                            var deliveryStatus_Expected = Aruba.Business.DTO.Enums.DeliveryStatus.Delivered;
//                            if (template_NotExists || (mailChannel_Exception && deliverData.ID == postDeliveryData_List[0].ID))
//                            {
//                                deliveryStatus_Expected = Aruba.Business.DTO.Enums.DeliveryStatus.Failed;
//                            }

//                            Assert.AreEqual((int)deliveryStatus_Expected, deliverData.StatusID);
//                        }
//                    }
//                    else
//                    {
//                        Assert.IsFalse(apiResponse.Success);

//                        Assert.IsFalse(this.ArubaNotification_DbContext.NotificationEvent
//                           .Any(ne => ne.NotificationID == notification.NotificationID));
//                    }
//        }

//        #endregion
//    }
//}
