using System;
using System.Configuration;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;

using UnitTest.Common.EF.ArubaNotification;

using UnitTest.Common;
using Aruba.Workflow.ArubaWF.WFNotification;
using Aruba.MessageBrokerSystem.Entities;
using Aruba;

using UnitTest.Common.EF.ArubaCommSys;
using Aruba.Business.DTO;

namespace UnitTestWorkflow
{
    public class SmtpClientWrapper_Fake : ISmtpClientWrapper
    {
        public int Send_Called_Count { get; private set; }
        public Action<int, MailMessage, string, int?, ICredentialsByHost> Send_Action { get; set; }

        public SmtpClientWrapper_Fake()
        {
            this.Send_Called_Count = 0;
        }

        public void Send(MailMessage mailMessage, string host, int? port, ICredentialsByHost credentialsByHost)
        {
            this.Send_Called_Count++;

            this.Send_Action(this.Send_Called_Count, mailMessage, host, port, credentialsByHost);
        }
    }

    [TestClass]
    public class UnitTest_WebApi_Private_Notification : UnitTest_Workflow_Base//UnitTest_WebApi_Base
    {
        #region private properties

        #region static

        private static string MailChannel_SmtpClient_Host
        {
            get
            {
                var mailChannel_SmtpClient_Host = ConfigurationManager.AppSettings["MailChannel_SmtpClient_Host"];
                if (string.IsNullOrWhiteSpace(mailChannel_SmtpClient_Host))
                {
                    throw new ConfigurationErrorsException("AppSetting 'MailChannel_SmtpClient_Host' is required");
                }
                return mailChannel_SmtpClient_Host;
            }
        }

        private static int? MailChannel_SmtpClient_Port
        {
            get
            {
                var mailChannel_SmtpClient_Port = ConfigurationManager.AppSettings["MailChannel_SmtpClient_Port"];
                if (string.IsNullOrWhiteSpace(mailChannel_SmtpClient_Port))
                {
                    return null;
                }
                return Convert.ToInt32(mailChannel_SmtpClient_Port);
            }
        }

        private static string MailChannel_SmtpClient_FromAddress
        {
            get
            {
                var mailChannel_SmtpClient_FromAddress = ConfigurationManager.AppSettings["MailChannel_SmtpClient_FromAddress"];
                if (string.IsNullOrWhiteSpace(mailChannel_SmtpClient_FromAddress))
                {
                    throw new ConfigurationErrorsException("AppSetting 'MailChannel_SmtpClient_FromAddress' is required");
                }
                return mailChannel_SmtpClient_FromAddress;
            }
        }

        private static string MailChannel_SmtpClient_Username
        {
            get
            {
                return ConfigurationManager.AppSettings["MailChannel_SmtpClient_Username"];
            }
        }

        private static string MailChannel_SmtpClient_Password
        {
            get
            {
                return ConfigurationManager.AppSettings["MailChannel_SmtpClient_Password"];
            }
        }

        #endregion

        #endregion

        #region Tests for method: PostNotificationEvent

        [TestMethod]
        public void TestPostNotificationEvent_Expired_OK()
        {
            this.TestPostNotificationEvent(true, false, false, false, false, false);
        }

        [TestMethod]
        public void TestPostNotificationEvent_NotExpired_OK()
        {
            this.TestPostNotificationEvent(false, false, false, false, false, false);
        }

        [TestMethod]
        public void TestPostNotificationEvent_Parameters_Less_KO()
        {
            this.TestPostNotificationEvent(false, true, false, false, false, false);
        }

        [TestMethod]
        public void TestPostNotificationEvent_Parameters_More_KO()
        {
            this.TestPostNotificationEvent(false, false, true, false, false, false);
        }

        [TestMethod]
        public void TestPostNotificationEvent_MailChannel_Exception()
        {
            this.TestPostNotificationEvent(false, false, false, true, false, false);
        }

        [TestMethod]
        public void TestPostNotificationEvent_Template_NotExists()
        {
            this.TestPostNotificationEvent(false, false, false, false, true, false);
        }

        [TestMethod]
        public void TestPostNotificationEvent_Template_MailFormat_Wrong()
        {
            this.TestPostNotificationEvent(false, false, false, false, false, true);
        }

        [TestMethod]
        public void TestPostNotificationEvent_SmsChannel_NotImplementedException()
        {
            var postDeliveryData_List = new List<DTO.PostDeliveryData>();
            postDeliveryData_List.Add(new DTO.PostDeliveryData
            {
                ID = Guid.NewGuid(),
                ChannelID = (int)Aruba.Business.DTO.Enums.DeliveryChannel.Sms,
                Recipient = "toMailAddress1@test.test",
            });
            postDeliveryData_List.Add(new DTO.PostDeliveryData
            {
                ID = Guid.NewGuid(),
                ChannelID = (int)Aruba.Business.DTO.Enums.DeliveryChannel.Mail,
                Recipient = "toMailAddress2@test.test",
            });

            try
            {
                var order = MockupFactory.GetFakeWebSolOrderPassValidation();

                // Incapsulate parameter in MessageBrokerRequest
                var messageBrokerRequest = GetMessageBrokerRequest(order, DefaultCompanyCodeWebSol, DefaultLoginWebSol);
                // Instantiate workflow 
                var workflow = new WFSendNotificationEvent(messageBrokerRequest);

                // Run workflow
                workflow.Run();

                Assert.IsTrue(workflow.Error.Message == MessageCodesNotification.ERR_POST_NOTIFICATION_EVENT.Message);
            }
            catch (Exception)
            {
                Assert.Fail();
            }
        }

        [TestMethod]
        public void TestPostNotificationEvent_PromotionalCloudEmail_ValidAccount()
        {
            var notification = MockupFactory.GetFakeNotificationEvent();

            notification.Username = "3641450@aruba.it";
            notification.UserID = 2828948;

            var messageBrokerRequest = GetMessageBrokerRequest(notification, notification.BrandCode, notification.Username);

            var workflow = new WFSendNotificationEvent(messageBrokerRequest);

            var emailsSent = 0;

            (workflow.Steps.First() as OPSendNotificationEvent).SmtpClientWrapper = new SmtpClientWrapper_Fake
            {
                Send_Action = (send_Called_Count, mailMessage, host, port, credentialsByHost) =>
                {
                    ++emailsSent;
                }
            };

            // Run workflow
            workflow.Run();

            Assert.IsTrue(emailsSent == 4); // (1 main email + 1 additional) x 2 email addresses
        }

        [TestMethod]
        public void TestPostNotificationEvent_ResourceContent_OK()
        {
            var notification = MockupFactory.GetFakeNotificationEvent();

            notification.Username = "1076185@aruba.it";
            notification.UserID = 455347;
            notification.NotificationTypeID = 112;
            notification.NotificationEventParameters = new List<Aruba.Business.DTO.PostNotificationEventParameter>()
            {
                new Aruba.Business.DTO.PostNotificationEventParameter() {Name = "CODICE", Value = "estatepazza30" }
            };
            notification.DeliveryData = new List<PostDeliveryData>() 
            {
                new PostDeliveryData
                {
                    ID = Guid.NewGuid(),
                    ChannelID = (int)Aruba.Business.DTO.Enums.DeliveryChannel.Mail,
                    Recipient = "n.eusebi@fastcode.it",
                }
            };

            var messageBrokerRequest = GetMessageBrokerRequest(notification, notification.BrandCode, notification.Username);

            var workflow = new WFSendNotificationEvent(messageBrokerRequest);

            // Run workflow
            workflow.Run();

        }

        [TestMethod]
        public void TestPostNotificationEvent_PromotionalCloudEmail_InvalidAccount()
        {
            var notification = MockupFactory.GetFakeNotificationEvent();

            notification.Username = "2373677@aruba.it";
            notification.UserID = 1567710;

            var messageBrokerRequest = GetMessageBrokerRequest(notification, notification.BrandCode, notification.Username);

            var workflow = new WFSendNotificationEvent(messageBrokerRequest);

            var emailsSent = 0;

            (workflow.Steps.First() as OPSendNotificationEvent).SmtpClientWrapper = new SmtpClientWrapper_Fake
            {
                Send_Action = (send_Called_Count, mailMessage, host, port, credentialsByHost) =>
                {
                    ++emailsSent;
                }
            };

            // Run workflow
            workflow.Run();

            Assert.IsTrue(emailsSent == 4); // (1 main email + 1 additional) x 2 email addresses
        }

        [TestMethod]
        public void TestPostNotificationEvent_PromotionalCloudEmail_TransientErrorHandling()
        {
            var notification = MockupFactory.GetFakeNotificationEvent();

            notification.Username = "3641450@aruba.it";
            notification.UserID = 2828948;

            var messageBrokerRequest = GetMessageBrokerRequest(notification, notification.BrandCode, notification.Username);

            var workflow = new WFSendNotificationEvent(messageBrokerRequest);

            var emailsSent = 0;

            (workflow.Steps.First() as OPSendNotificationEvent).SmtpClientWrapper = new SmtpClientWrapper_Fake
            {
                Send_Action = (send_Called_Count, mailMessage, host, port, credentialsByHost) =>
                {
                    if (emailsSent == 2) // break before sending 3rd mail (1st of additional notifications)
                    {
                        throw new Exception("Artifical exception");
                    }
                    ++emailsSent;
                }
            };

            // Run workflow
            workflow.Run();

            var op = (OPSendNotificationEvent)workflow.Steps.First();
            var state = op.GetObjectState<Aruba.Workflow.ArubaWF.WFNotification.OPSendNotificationEvent.NotificationEventSendingState>();

            workflow = new WFSendNotificationEvent(messageBrokerRequest);
            op = (OPSendNotificationEvent)workflow.Steps.First();
            op.SetObjectState(state);

            op.SmtpClientWrapper = new SmtpClientWrapper_Fake
            {
                Send_Action = (send_Called_Count, mailMessage, host, port, credentialsByHost) =>
                {
                    ++emailsSent;
                }
            };

            workflow.Run();

            Assert.IsTrue(emailsSent == 4); // (1 main email + 1 additional) x 2 email addresses
        }


        [TestMethod]
        public void TestPostNotificationEvent_Attachment()
        {


            var deliveryData = new List<DTO.PostDeliveryData>();
            deliveryData.Add(new DTO.PostDeliveryData() { ID = Guid.NewGuid(), Recipient = "teststaging@staff.aruba.it", ChannelID = 1 });

            var companyCode = "ARUBA";
            var brandCode = "Aruba";
            int languageId = 1;
            int notificationTypeId = (int)DTO.Enums.NotificationType.Cloud_Recharge_Order_Confirmation_Mail;

            var notificationEvent = new DTO.PostNotificationEvent();
            notificationEvent.CompanyCode = companyCode;
            notificationEvent.BrandCode = brandCode;
            notificationEvent.NotificationTypeID = notificationTypeId;
         
            notificationEvent.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
            {
                new DTO.PostNotificationEventParameter() { Name = "ORDERID", Value = "555555" },
                new DTO.PostNotificationEventParameter() { Name = "TOTAL", Value = "1" },
                new DTO.PostNotificationEventParameter() { Name = "TOTALWITHVAT", Value = "2" },
                new DTO.PostNotificationEventParameter() { Name = "ORDERDATE", Value = "11/11/2016" }
            };

            notificationEvent.Username = "";// UserContext.UserName;
            notificationEvent.LanguageID = languageId;
            notificationEvent.OrderID = 222222;// Parameter.OrderID;
            notificationEvent.UserID =111111;//Parameter.CustomerID;
            notificationEvent.ServiceID = 222222;//Parameter.CloudComputingID;


            notificationEvent.DeliveryData = deliveryData;


            var AdditionalAttachAbsoluteFileNames = new List<string>();
            AdditionalAttachAbsoluteFileNames.Add(@"C:\temp\Test.log");
            notificationEvent.AdditionalAttachAbsoluteFileNames = AdditionalAttachAbsoluteFileNames;
            

            var messageBrokerRequest = GetMessageBrokerRequest(notificationEvent, notificationEvent.BrandCode, notificationEvent.Username);

            var workflow = new WFSendNotificationEvent(messageBrokerRequest);

            workflow.Run();


        }

        [TestMethod]
        public void TestNotificationEvent_OptionalSender()
        {
            var deliveryData = new List<DTO.PostDeliveryData>();
            deliveryData.Add(new DTO.PostDeliveryData
            {
                ChannelID = 1,
                Recipient = "test.dev@staff.aruba.it",
                Sender="unittest1@staff.aruba.it",
                ID = Guid.NewGuid()
            });
            deliveryData.Add(new DTO.PostDeliveryData
            {
                ChannelID = 1,
                Recipient = "test.dev@staff.aruba.it",
                Sender = "unittest2@staff.aruba.it",
                IsCopy = true,
                SubjectCopyPrefix = "(copia) ",
                ID = Guid.NewGuid()
            });
            deliveryData.Add(new DTO.PostDeliveryData
            {
                ChannelID = 1,
                Recipient = "test.dev@staff.aruba.it",
                IsCopy = true,
                SubjectCopyPrefix = "(copia 2) ",
                ID = Guid.NewGuid()
            });


            

            var notificationEvent = new DTO.PostNotificationEvent();
            notificationEvent.DeliveryData = deliveryData;
            notificationEvent.CompanyCode = "ARUBA";
            notificationEvent.BrandCode = "Aruba";

            notificationEvent.NotificationTypeID = 18;

         
            //Built Notification DTO
            notificationEvent.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
            {

                new DTO.PostNotificationEventParameter() {Name = "FIRSTNAME", Value = "0" },
                new DTO.PostNotificationEventParameter() {Name = "LASTNAME", Value =  "0" },
                new DTO.PostNotificationEventParameter() {Name = "FISCALCODE", Value =  "0" },
                new DTO.PostNotificationEventParameter() {Name = "VATNUMBER", Value =   "0" },
                new DTO.PostNotificationEventParameter() {Name = "ADDRESS", Value =   "0" },
                new DTO.PostNotificationEventParameter() {Name = "CITY", Value =  "0" },
                new DTO.PostNotificationEventParameter() {Name = "PROVINCE", Value =   "0" },
                new DTO.PostNotificationEventParameter() {Name = "ZIPCODE", Value =   "0" },
                new DTO.PostNotificationEventParameter() {Name = "PHONE", Value =   "0" },
                new DTO.PostNotificationEventParameter() {Name = "FAX", Value =   "0" },
                new DTO.PostNotificationEventParameter() {Name = "EMAIL", Value =  "0" },


                new DTO.PostNotificationEventParameter() {Name = "ORDERDETAILS", Value =  "0" },                   
                new DTO.PostNotificationEventParameter() {Name = "PARTIALTOT", Value = "0" },
                new DTO.PostNotificationEventParameter() {Name = "MONTHS", Value =  "0" },
                new DTO.PostNotificationEventParameter() {Name = "TOTMONTHS", Value =  "0" },
                new DTO.PostNotificationEventParameter() {Name = "ACTIVATION", Value =  "0" },
                new DTO.PostNotificationEventParameter() {Name = "ORDERID", Value =  "0" },
                new DTO.PostNotificationEventParameter() {Name = "DATE", Value =  "0" },
                new DTO.PostNotificationEventParameter() {Name = "TOTAL", Value =  "0" },
                new DTO.PostNotificationEventParameter() {Name = "TOTALWITHVAT", Value =  "0" },
                new DTO.PostNotificationEventParameter() {Name = "SERVERTYPE", Value =  "0" },
                new DTO.PostNotificationEventParameter() {Name = "ACTIVATIONUPGACC", Value =  "0" },
                new DTO.PostNotificationEventParameter() {Name = "MAILSUBJECT", Value =  "0" },
            };


            notificationEvent.Username = "UnitTest";
            notificationEvent.LanguageID = 1;
            notificationEvent.OrderID = null;
            notificationEvent.UserID = 0;
            notificationEvent.ServiceID = null;

            var messageBrokerRequest = GetMessageBrokerRequest(notificationEvent, DefaultCompanyCode, DefaultLogin);

            var workflow = new WFSendNotificationEvent(messageBrokerRequest);
            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }

        #endregion

        #region private methods

        private void TestPostNotificationEvent(bool isExpired, bool parameters_less_KO, bool parameters_more_KO,
            bool mailChannel_Exception, bool template_NotExists, bool template_mailformat_wrong)
        {
            ArubaNotification_DbContext ArubaNotification_DbContext = new ArubaNotification_DbContext();

            NOTF_ReadModelInterface NOTF_ReadModelInterface = new NOTF_ReadModelInterface(ModelInterfaceBase.GetUserContext(DefaultCompanyCodeWebSol, DefaultLoginWebSol));

            var languages_List = ArubaNotification_DbContext.Languages.ToList();

            // prepare db

            var parameters_List = new List<Parameters>();
            if (!parameters_less_KO)
            {
                parameters_List.Add(new Parameters
                {
                    IsMandatory = true,
                    ParameterName = "PAR1",
                });
            }
            parameters_List.Add(new Parameters
            {
                IsMandatory = true,
                ParameterName = "PAR2",
            });
            parameters_List.Add(new Parameters
            {
                IsMandatory = false,
                ParameterName = "PAR3",
            });

            ArubaNotification_DbContext.ParameterTypes.Add(new ParameterTypes
            {
                ParameterTypeID = UnitTest_WFUtils.Instance.Get_Notf_ParameterTypeID_NotExists(),
                Description = "UnitTest_ParameterTypes_Description",
                CreatedBy = "UnitTest_ParameterTypes_CreatedBy",
                CreatedOnUtc = DateTime.UtcNow,
                Parameters = parameters_List,
            });

            var notificationTemplate_List = new List<UnitTest.Common.EF.ArubaNotification.NotificationTemplate>();
            notificationTemplate_List.Add(new UnitTest.Common.EF.ArubaNotification.NotificationTemplate
            {
                ChannelID = (int)Aruba.Business.DTO.Enums.DeliveryChannel.Mail,
                TemplateContent = "test1 @PAR1@ test2 @PAR2@ test3 @PAR3@",
                TemplateTitle = "test1 title",
                LanguageID = (template_NotExists ? UnitTest_WFUtils.Instance.Get_Notf_LanguageID_NotExists() :
                    languages_List[0].LanguageID),
                MailFormat = template_mailformat_wrong ? "_wrongformat_" : Aruba.Business.ReadModel.Enums.MailFormat.PlainText.ToString(),
            });
            notificationTemplate_List.Add(new UnitTest.Common.EF.ArubaNotification.NotificationTemplate
            {
                ChannelID = (int)Aruba.Business.DTO.Enums.DeliveryChannel.Mail,
                TemplateContent = "test1 test1 @PAR1@ test2 test2 @PAR2@ test3 test3 @PAR3@",
                TemplateTitle = "test1 test1 title",
                LanguageID = languages_List[1].LanguageID,
                MailFormat = Aruba.Business.ReadModel.Enums.MailFormat.Html.ToString(),
            });

            var notification = new UnitTest.Common.EF.ArubaNotification.Notification
            {
                NotificationID = UnitTest_WFUtils.Instance.Get_Notf_NotificationID_NotExists(),
                CompanyID = NOTF_ReadModelInterface.CompanyID,// DefaultCompanyCodeWebSol,
                NotificationTypes = new UnitTest.Common.EF.ArubaNotification.NotificationTypes
                {
                    NotificationTypeID = UnitTest_WFUtils.Instance.Get_Notf_NotificationTypesID_NotExists(),
                    NotificationTypeDescription = "UnitTest_NotificationTypeDescription",
                },
                NotificationTemplate = notificationTemplate_List,
                Parameters = parameters_List,
                ProductID = 1,
                ProductFamilyID = 1,
                BrandID = 1,
                Description = "UnitTest_Notification_Description",
                CreatedBy = "UnitTest_Notification_CreatedBy",
                CreatedOnUtc = DateTime.UtcNow,
            };

            ArubaNotification_DbContext.Notification.Add(notification);
            ArubaNotification_DbContext.SaveChanges();

            // prepare request

            var postNotificationEventParameter_List = new List<DTO.PostNotificationEventParameter>();
            postNotificationEventParameter_List.Add(new DTO.PostNotificationEventParameter
            {
                Name = "PAR1",
                Value = "111",
            });
            postNotificationEventParameter_List.Add(new DTO.PostNotificationEventParameter
            {
                Name = "PAR2",
                Value = "222",
            });

            if (parameters_more_KO)
            {
                postNotificationEventParameter_List.Add(new DTO.PostNotificationEventParameter
                {
                    Name = "PAR4",
                    Value = "444",
                });
            }

            var postDeliveryData_List = new List<DTO.PostDeliveryData>();
            postDeliveryData_List.Add(new DTO.PostDeliveryData
            {
                ID = Guid.NewGuid(),
                ChannelID = (int)Aruba.Business.DTO.Enums.DeliveryChannel.Mail,
                Recipient = "toMailAddress1@test.test",
            });
            postDeliveryData_List.Add(new DTO.PostDeliveryData
            {
                ID = Guid.NewGuid(),
                ChannelID = (int)Aruba.Business.DTO.Enums.DeliveryChannel.Mail,
                Recipient = "toMailAddress2@test.test",
            });

            var postNotificationEvent = new DTO.PostNotificationEvent
            {
                Username = "UnitTest_PostNotificationEvent",
                CompanyCode = DefaultCompanyCodeWebSol,
                NotificationTypeID = notification.NotificationTypeID,
                ProductID = notification.ProductID.Value,
                ProductFamilyID = notification.ProductFamilyID.Value,
                OrderID = 666,
                ServiceID = 1,
                ServiceTypeID = 2,
                UserID = 3,
                BrandCode = "WebSolutions",
                LanguageID = languages_List[0].LanguageID,
                IsExpired = isExpired,
                NotificationEventParameters = postNotificationEventParameter_List,
                DeliveryData = postDeliveryData_List,
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(postNotificationEvent, DefaultCompanyCodeWebSol, DefaultLoginWebSol);
            // Instantiate workflow 
            var workflow = new WFSendNotificationEvent(messageBrokerRequest);

            // init SmtpClientWrapper
            (workflow.Steps.First() as OPSendNotificationEvent).SmtpClientWrapper = new SmtpClientWrapper_Fake
            {
                Send_Action = (send_Called_Count, mailMessage, host, port, credentialsByHost) =>
                {
                    if (mailChannel_Exception && send_Called_Count == 1)
                    {
                        throw new SmtpException(String.Format("Send Exception ({0})", send_Called_Count));
                    }

                    var mailBody = notificationTemplate_List[0].TemplateContent;
                    foreach (var parameters in parameters_List)
                    {
                        var parameterValue = postNotificationEvent.NotificationEventParameters
                                .Where(p => p.Name == parameters.ParameterName)
                                .Select(p => p.Value).SingleOrDefault();

                        mailBody = mailBody.Replace(
                            "@" + parameters.ParameterName + "@", parameterValue);
                    }

                    Assert.AreEqual(UnitTest_WebApi_Private_Notification.MailChannel_SmtpClient_Host, host);
                    Assert.AreEqual(UnitTest_WebApi_Private_Notification.MailChannel_SmtpClient_Port, port);

                    Assert.AreEqual(UnitTest_WebApi_Private_Notification.MailChannel_SmtpClient_Username,
                        ((NetworkCredential)credentialsByHost).UserName);

                    Assert.AreEqual(UnitTest_WebApi_Private_Notification.MailChannel_SmtpClient_Password,
                        ((NetworkCredential)credentialsByHost).Password);

                    Assert.AreEqual(UnitTest_WebApi_Private_Notification.MailChannel_SmtpClient_FromAddress,
                        mailMessage.From.Address);

                    Assert.AreEqual(postDeliveryData_List[send_Called_Count - 1].Recipient,
                        mailMessage.To[0].Address);

                    Assert.AreEqual(notificationTemplate_List[0].TemplateTitle, mailMessage.Subject);

                    Assert.AreEqual(mailBody, mailMessage.Body);
                }
            };

            // Run workflow
            workflow.Run();

            var workflowResult = workflow.Result;

            if (template_mailformat_wrong)
            {
                Assert.IsTrue(workflow.Error.MessageCode.Code == MessageCodesNotification.ERR_NOTIFICATIONTEMPLATE_WRONG_MAILFORMAT.Code);
                return;
            }

            // assert
            if (workflowResult != null && !parameters_less_KO && !parameters_more_KO)
            {
                Assert.AreEqual(postDeliveryData_List.Count, workflowResult.DeliveryData.Count());

                Assert.AreEqual(template_NotExists ? 0 : postDeliveryData_List.Count,
                    ((SmtpClientWrapper_Fake)(workflow.Steps.First() as OPSendNotificationEvent).SmtpClientWrapper).Send_Called_Count);

                for (var i = 0; i < postDeliveryData_List.Count; i++)
                {
                    var deliveryData_Response = workflowResult.DeliveryData
                        .Where(dd => dd.ID == postDeliveryData_List[i].ID).SingleOrDefault();

                    Assert.IsNotNull(deliveryData_Response);

                    if (template_NotExists)
                    {
                        Assert.IsFalse(deliveryData_Response.Success);

                        Assert.IsTrue(deliveryData_Response.Message.ToLower().Contains("template not exists"));
                    }
                    else if (mailChannel_Exception && i == 0)
                    {
                        Assert.IsFalse(deliveryData_Response.Success);

                        Assert.AreEqual(String.Format("Send Exception ({0})", (i + 1)), deliveryData_Response.Message);
                    }
                    else
                    {
                        Assert.IsTrue(deliveryData_Response.Success);
                    }
                }

                var notificationEvent = ArubaNotification_DbContext.NotificationEvent
                    .Where(ne => ne.NotificationID == notification.NotificationID)
                    .SingleOrDefault();

                Assert.IsNotNull(notificationEvent);

                //Assert.AreEqual(postNotificationEvent.CompanyID, notificationEvent.CompanyID);
                Assert.AreEqual(postNotificationEvent.IsExpired, notificationEvent.IsExpired);
                Assert.AreEqual(postNotificationEvent.UserID, notificationEvent.CustomerID);
                Assert.AreEqual(postNotificationEvent.ServiceID, notificationEvent.ServiceID);
                Assert.AreEqual(postNotificationEvent.OrderID, notificationEvent.OrderID);

                Assert.IsNotNull(notificationEvent.NotifiedOnUtc);

                Assert.IsNull(notificationEvent.ReadOnUtc);
                Assert.AreEqual(false, notificationEvent.IsRead);

                Assert.IsNull(notificationEvent.ModifiedBy);
                Assert.IsNull(notificationEvent.ModifiedOnUtc);

                Assert.AreEqual(postNotificationEvent.Username, notificationEvent.CreatedBy);
                Assert.IsNotNull(notificationEvent.CreatedOnUtc);

                var notificationEventParameters_List = ArubaNotification_DbContext.NotificationEventParameters
                    .Where(nep => nep.NotificationEventID == notificationEvent.NotificationEventID)
                    .ToList();

                Assert.AreEqual(postNotificationEventParameter_List.Count, notificationEventParameters_List.Count);

                foreach (var notificationEventParameter in notificationEventParameters_List)
                {
                    var postNotificationEventParameter = postNotificationEventParameter_List
                        .Where(nep => nep.Name == notificationEventParameter.ParameterName &&
                            nep.Value == notificationEventParameter.ParameterValue)
                        .SingleOrDefault();

                    Assert.IsNotNull(postNotificationEventParameter);

                    Assert.AreEqual(notification.NotificationID, notificationEventParameter.NotificationID);

                    Assert.IsNull(notificationEventParameter.ModifiedBy);
                    Assert.IsNull(notificationEventParameter.ModifiedOnUtc);

                    Assert.AreEqual(postNotificationEvent.Username, notificationEvent.CreatedBy);
                    Assert.IsNotNull(notificationEventParameter.CreatedOnUtc);
                }

                var deliverData_List = ArubaNotification_DbContext.DeliverData
                    .Where(dd => dd.NotificationEventID == notificationEvent.NotificationEventID)
                    .ToList();

                Assert.AreEqual(postDeliveryData_List.Count, deliverData_List.Count);

                foreach (var deliverData in deliverData_List)
                {
                    var postDeliveryData = postDeliveryData_List
                        .Where(pdd => pdd.ID == deliverData.ID)
                        .SingleOrDefault();

                    Assert.IsNotNull(postDeliveryData);

                    Assert.AreEqual(postDeliveryData.Recipient, deliverData.Recipient);
                    Assert.AreEqual(postDeliveryData.ChannelID, deliverData.ChannelID);

                    var deliveryStatus_Expected = Aruba.Business.DTO.Enums.DeliveryStatus.Delivered;
                    if (template_NotExists || (mailChannel_Exception && deliverData.ID == postDeliveryData_List[0].ID))
                    {
                        deliveryStatus_Expected = Aruba.Business.DTO.Enums.DeliveryStatus.Failed;
                    }

                    Assert.AreEqual((int)deliveryStatus_Expected, deliverData.StatusID);
                }
            }
            else
            {
                Assert.IsFalse(ArubaNotification_DbContext.NotificationEvent
                   .Any(ne => ne.NotificationID == notification.NotificationID));
            }

        }

        #endregion

        [TestMethod]
        public void Test_WFSendNotificationSMS()
        {
            var postNotificationEvent = new Aruba.Business.DTO.PostNotificationEvent();
            postNotificationEvent.CompanyCode = "ARUBA";
            postNotificationEvent.BrandCode = "Aruba";
            postNotificationEvent.Username = "123456@aruba.it";
            postNotificationEvent.LanguageID = 1;
            postNotificationEvent.OrderID = 123456;
            //Built Notification DTO
            postNotificationEvent.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
                {
                            new PostNotificationEventParameter { Name = "ACTIVATIONCODE", Value = "aaaaa" },
                            new PostNotificationEventParameter { Name = "PROFILENAME", Value = "bbbbb" }
                 };



            var notificationType = 65; // (int)DTO.Enums.NotificationType.SMS_Send_Activation_Code;
            var smsNumber = "+3934 000000";
            var deliveryData = new List<DTO.PostDeliveryData>();
            deliveryData.Add(new DTO.PostDeliveryData() { ID = Guid.NewGuid(), Recipient = smsNumber, ChannelID = (int)DTO.Enums.DeliveryChannel.Sms });
            postNotificationEvent.NotificationTypeID = (int)notificationType;
            postNotificationEvent.DeliveryData = deliveryData;

            var notificationSms = new OPSendNotificationEvent(postNotificationEvent);

            notificationSms.Run();
            var notificationSmsErrorMessage = "";
            var resultDelivery = notificationSms.Result.DeliveryData.First();
            var notificationSmsSuccess = resultDelivery.Success;
            if (!notificationSmsSuccess)
            {
                notificationSmsErrorMessage = resultDelivery.Message;
            }
            // Test result
            Assert.IsTrue(notificationSmsSuccess, "Workflow success: {0}", "");
        }
        

        [TestMethod]
        public void Test_WFSendNotification()
        {
            var postNotificationEvent = new Aruba.Business.DTO.PostNotificationEvent();
            postNotificationEvent.CompanyCode = "ARUBA";
            postNotificationEvent.BrandCode = "Aruba";
            postNotificationEvent.Username = "123456@aruba.it";
            postNotificationEvent.LanguageID = 1;
            postNotificationEvent.OrderID = 123456;
            //Built Notification DTO
            postNotificationEvent.NotificationEventParameters =  new List<DTO.PostNotificationEventParameter>()
            {
                new PostNotificationEventParameter { Name = "ORDERID", Value = "111111111" },
                new PostNotificationEventParameter { Name = "VOUCHER_IT", Value = "True" }
            };

            var notificationType = 82; //(int)DTO.Enums.NotificationType.Cloud_Recharge_Order_Confirmation_Mail;
            //string wF_Assembly = "Aruba.Workflow.ArubaWF";
            //string wF_Class = "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent";

            var deliveryData = new List<Aruba.Business.DTO.PostDeliveryData>();
            deliveryData.Add(new Aruba.Business.DTO.PostDeliveryData() { ID = Guid.NewGuid(), Recipient = "m.pagliarani@fastcode.it", ChannelID = 1 });
            postNotificationEvent.NotificationTypeID = (int)notificationType;
            postNotificationEvent.DeliveryData = deliveryData;
            var notificationSms = new OPSendNotificationEvent(postNotificationEvent);
            notificationSms.Run();
            var resultDelivery = notificationSms.Result.DeliveryData.First();

            // Test result
            Assert.IsTrue(resultDelivery.Success, "Workflow not success: {0}", "");
        }

        [TestMethod]
        public void Test_WFSendNotification_2()
        {
            var postNotificationEvent = new Aruba.Business.DTO.PostNotificationEvent();
            postNotificationEvent.CompanyCode = "ARUBA";
            postNotificationEvent.BrandCode = "Aruba";
            postNotificationEvent.Username = "admin-cart@aruba.it";
            postNotificationEvent.LanguageID = 1;
            postNotificationEvent.OrderID = 123456;
            //Built Notification DTO
            postNotificationEvent.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
            {
                new PostNotificationEventParameter { Name = "ORDERID", Value = "53780827" },
                new PostNotificationEventParameter { Name = "USERNAME", Value = "AFR-22420" },
                new PostNotificationEventParameter { Name = "CLOUDPASSWORD", Value = "jt826s6zlWjZOwjDFvmhKg==" , IsCrypted=true},
                new PostNotificationEventParameter { Name = "COMPANY_TECH_PANEL_URL", Value = "https: //admin.dc1.arubacloud.fr" },
                new PostNotificationEventParameter { Name = "CUSTOMER_AREA_LINK", Value = "http: //panier.arubacloud.fr/LoginReservedArea.aspx" },
                new PostNotificationEventParameter { Name = "CUSTOMER_CARE_EMAIL", Value = "cloudit@staff.aruba.it" },
                new PostNotificationEventParameter { Name = "USER_LANG", Value = "fr-FR" }
            };

            var notificationType = 79;

            var deliveryData = new List<Aruba.Business.DTO.PostDeliveryData>();
            deliveryData.Add(new Aruba.Business.DTO.PostDeliveryData() { ID = Guid.NewGuid(), Recipient = "0000000000@fastcode.it", ChannelID = 1 });
            deliveryData.Add(new Aruba.Business.DTO.PostDeliveryData() { ID = Guid.NewGuid(), Recipient = "+393400000000", ChannelID = 2 });
            postNotificationEvent.NotificationTypeID = (int)notificationType;
            postNotificationEvent.DeliveryData = deliveryData;
            var notificationSms = new OPSendNotificationEvent(postNotificationEvent);

            //var json = JsonSerializer.ObjectToString(postNotificationEvent);

           // json = "[{'Name':'PostNotificationEvent','Value':{'$type':'Aruba.Business.DTO.PostNotificationEvent, Aruba.Business.DTO','NotificationTypeID':79,'CompanyCode':'ARUBA','BrandCode':'Aruba','ProductID':null,'ProductFamilyID':null,'Username':'admin-cart@aruba.it','UserID':0,'ServiceTypeID':null,'ServiceID':null,'OrderID':null,'IsExpired':false,'UseCidAttachments':false,'LanguageID':1,'ContractCode':null,'UniqueContextCode':null,'NotificationEventParameters':[{'Name':'ORDERID','Value':'53780827','IsCrypted':false},{'Name':'USERNAME','Value':'AFR-22420','IsCrypted':false},{'Name':'CLOUDPASSWORD','Value':'jt826s6zlWjZOwjDFvmhKg==','IsCrypted':true},{'Name':'COMPANY_TECH_PANEL_URL','Value':'https://admin.dc1.arubacloud.fr','IsCrypted':false},{'Name':'CUSTOMER_AREA_LINK','Value':'http://panier.arubacloud.fr/LoginReservedArea.aspx','IsCrypted':false},{'Name':'CUSTOMER_CARE_EMAIL','Value':'cloudit@staff.aruba.it','IsCrypted':false},{'Name':'USER_LANG','Value':'fr-FR','IsCrypted':false}],'DeliveryData':[{'ID':'dc7d3b29-e2b0-4d0b-a219-f43a84ab6f46','ChannelID':1,'Recipient':'m.cibien@fastcode.it','IsCopy':false,'SubjectCopyPrefix':null,'Sender':null},{'ID':'4095a1fb-96ff-46a6-96eb-e80058a2fff5','ChannelID':2,'Recipient':'+393487009793','IsCopy':false,'SubjectCopyPrefix':null,'Sender':null}],'AdditionalAttachAbsoluteFileNames':null}}]";

            notificationSms.Run();
            var resultDelivery = notificationSms.Result.DeliveryData.First();

            // Test result
            Assert.IsTrue(resultDelivery.Success, "Workflow not success: {0}", "");
        }

        [TestMethod]
        public void Test_WFSendNotification_3()
        {
            var postNotificationEvent = new Aruba.Business.DTO.PostNotificationEvent();
            postNotificationEvent.CompanyCode = "ARUBA";
            postNotificationEvent.BrandCode = "Aruba";
            postNotificationEvent.Username = "24884@aruba.it";
            postNotificationEvent.LanguageID = 1;
            //Built Notification DTO
            postNotificationEvent.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
            {
                new DTO.PostNotificationEventParameter() {Name = "USERNAMESMS", Value = "PROFILE 2131"},
                        new DTO.PostNotificationEventParameter() {Name = "METODOPAGAMENTO", Value = "CreditCard"},
                        new DTO.PostNotificationEventParameter() {Name = "CREDITCARDNUMBER", Value = "43*****"},
                        new DTO.PostNotificationEventParameter() {Name = "PAYPALACCOUNT", Value = "43*****"},
            };

            var notificationType = (int)DTO.Enums.NotificationType.SMS_Activated_Autorecharge;
            //string wF_Assembly = "Aruba.Workflow.ArubaWF";
            //string wF_Class = "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent";

            var deliveryData = new List<Aruba.Business.DTO.PostDeliveryData>();
            deliveryData.Add(new Aruba.Business.DTO.PostDeliveryData() { ID = Guid.NewGuid(), Recipient = "test.dev@staff.aruba.it", ChannelID = 1 });
            postNotificationEvent.NotificationTypeID = (int)notificationType;
            postNotificationEvent.DeliveryData = deliveryData;
            var notificationSms = new OPSendNotificationEvent(postNotificationEvent);
            notificationSms.Run();
            var resultDelivery = notificationSms.Result.DeliveryData.First();
            
        }

    }

}
