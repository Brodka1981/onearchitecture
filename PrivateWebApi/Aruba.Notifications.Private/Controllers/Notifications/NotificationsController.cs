using System;
using System.Linq;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Mail;
using System.Transactions;
using System.Web;
using System.Web.Http;

using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Entities;
using Aruba.Log;

using Aruba.Notifications.Private.App_Code.Validators;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.MessageBrokerSystem.Client;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Interfaces.Common;

namespace Aruba.Notifications.Private.Controllers.Notifications
{
    public class NotificationsController : ApiController
    {
        private ISmtpClientWrapper _SmtpClientWrapper;
        public ISmtpClientWrapper SmtpClientWrapper
        {
            get
            {
                if (_SmtpClientWrapper == null)
                {
                    _SmtpClientWrapper = new SmtpClientWrapper();
                }
                return _SmtpClientWrapper;
            }
            set
            {
                _SmtpClientWrapper = value;
            }
        }

        public static string MailChannel_SmtpClient_Host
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

        public static int? MailChannel_SmtpClient_Port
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

        public static string MailChannel_SmtpClient_Domain
        {
            get
            {
                return ConfigurationManager.AppSettings["MailChannel_SmtpClient_Domain"];
            }
        }


        public static string MailChannel_SmtpClient_Username
        {
            get
            {
                return ConfigurationManager.AppSettings["MailChannel_SmtpClient_Username"];
            }
        }

        public static string MailChannel_SmtpClient_Password
        {
            get
            {
                return ConfigurationManager.AppSettings["MailChannel_SmtpClient_Password"];
            }
        }

        public ApiResponse<PostNotificationEventResult> PostNotificationEvent([FromBody] PostNotificationEvent postNotificationEvent)
        {

            if (postNotificationEvent.DeliveryData.Any(pddr => pddr.ChannelID == (int)DeliveryChannel.Sms))
            {
                throw new NotImplementedException("Sms delivery type is not implemented");
            }

            var response = new ApiResponse<PostNotificationEventResult>();
            response.Success = false; 


            var notfReadModelInterface = new NOTF_ReadModelInterface(new UserContext());
            var commReadModelInterface = new COMM_ReadModelInterface(new UserContext());
            var custReadModelInterface = new CUST_ReadModelInterface(new UserContext());

            int brandID = commReadModelInterface.GetBrandIdFromCode(postNotificationEvent.BrandCode);
            int companyID = custReadModelInterface.GetCompanyIdByCode(postNotificationEvent.CompanyCode);

            // Get Notification Parameters        
            var notificationID = notfReadModelInterface.GetNotificationID(companyID, brandID,
                postNotificationEvent.ProductID, postNotificationEvent.ProductFamilyID, postNotificationEvent.NotificationTypeID);

            if (!notificationID.HasValue)
            {
                response.Success = false;
                response.SetMessageCode(MessageCodesNotification.ERR_NOTIFICATIONID_NOT_EXIST);
                return response;
            }

            var notificationParameters = notfReadModelInterface.GetNotificationParameters(notificationID.Value);
            if (notificationParameters == null || notificationParameters.Count().Equals(0))
            {
                response.Success = false;
                response.SetMessageCode(MessageCodesNotification.ERR_NOTIFICATIONPARAMETERS_NOT_EXIST);
                return response;
            }

            // Parameter Check
            CheckPostNotificationEventParameters_Result parametersCheck = NotificationValidator.Instance.CheckPostNotificationEventParameters(postNotificationEvent.NotificationEventParameters, notificationParameters);
            if (!parametersCheck.Success)
            {
                response.Success = false;
                response.SetMessageCode(parametersCheck.MessageCode);
                return response;
            }

            try
            {
                var messageBrokerRequest = CreateMessageBrokerRequest(postNotificationEvent);
                var brokerResponse = new Producer().EnqueueMessage(messageBrokerRequest);

                response = ApiControllerHelper.GetApiresponseFromMessageBrokerResponse<PostNotificationEventResult>(brokerResponse);
            }
            catch (Exception ex)
            {
                return new ApiResponse<PostNotificationEventResult>(MessageCodesNotification.ERR_POST_NOTIFICATION_EVENT)
                {
                    ExceptionMessage = ex.Message
                };
            }

            return response;
        }

        private static MessageBrokerRequest CreateMessageBrokerRequest(PostNotificationEvent parameter)
        {
            var messageBrokerRequest = new MessageBrokerRequest();

            messageBrokerRequest.UserContext = ModelInterfaceBase.GetUserContext(parameter.CompanyCode, parameter.Username);

            messageBrokerRequest.Controller = "NotificationsPrivate"; // Should be ignored
            messageBrokerRequest.Action = "POST"; // Should be ignored

            messageBrokerRequest.WorkflowClassAssembly = "Aruba.Workflow.ArubaWF";
            messageBrokerRequest.WorkflowClassName = "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent";

            messageBrokerRequest.AddWorkflowParameter(parameter);

            messageBrokerRequest.IsAsync = false;

            messageBrokerRequest.ClientIP = "127.0.0.1"; //HttpContext.Current.Request.UserHostAddress;
            messageBrokerRequest.AppName = "PrivateWebApi";
            
            messageBrokerRequest.SessionID = Guid.NewGuid().ToString();
            messageBrokerRequest.RequestID = Guid.NewGuid().ToString();

            return messageBrokerRequest;
        }



        //public ApiResponse<PostNotificationEventResult> PostNotificationEvent([FromBody] PostNotificationEvent postNotificationEvent)
        //{
        //    if (postNotificationEvent.DeliveryData.Any(pddr => pddr.ChannelID == (int)DeliveryChannel.Sms))
        //    {
        //        throw new NotImplementedException("Sms delivery type is not implemented");
        //    }

        //    var response = new ApiResponse<PostNotificationEventResult>();
        //    response.Success = false;

        //    //if (postNotificationEvent.NotificationTypeID <= 0) // TODO ???
        //    //{
        //    //    response.SetMessageCode(MessageCodesNotification.VLD_NOTIFICATION_NOTIFICATIONTYPEID_GT_ZERO);
        //    //    response.ExceptionMessage = "TODO";
        //    //    return response;
        //    //}

        //    //if (postNotificationEvent.ProductFamilyID <= 0)  TODO ??

        //    //if (postNotificationEvent.ProductID <= 0) TODO ??            

        //    //if (postNotificationEvent.CompanyID <= 0)  TODO ??

        //    NOTF_ReadModelInterface notfReadModelInterface = new NOTF_ReadModelInterface(postNotificationEvent.CompanyID);

        //    // Get Notification Parameters        
        //    var notificationID = notfReadModelInterface.GetNotificationID(postNotificationEvent.CompanyID, postNotificationEvent.BrandID,
        //        postNotificationEvent.ProductID, postNotificationEvent.ProductFamilyID, postNotificationEvent.NotificationTypeID);

        //    if (!notificationID.HasValue)
        //    {
        //        response.Success = false;
        //        response.SetMessageCode(MessageCodesNotification.ERR_NOTIFICATIONID_NOT_EXIST);
        //        return response;
        //    }

        //    var notificationParameters = notfReadModelInterface.GetNotificationParameters(notificationID.Value);
        //    if (notificationParameters == null || notificationParameters.Count().Equals(0))
        //    {
        //        response.Success = false;
        //        response.SetMessageCode(MessageCodesNotification.ERR_NOTIFICATIONPARAMETERS_NOT_EXIST);
        //        return response;
        //    }

        //    // Parameter Check
        //    CheckPostNotificationEventParameters_Result parametersCheck = NotificationValidator.Instance.CheckPostNotificationEventParameters(postNotificationEvent.NotificationEventParameters, notificationParameters);
        //    if (!parametersCheck.Success)
        //    {
        //        response.Success = false;
        //        response.SetMessageCode(parametersCheck.MessageCode);
        //        return response;
        //    }

        //    var managementModel = new NOTF_ModelInterface(postNotificationEvent.CompanyID);
        //    managementModel.InsertNotificationEvent(postNotificationEvent, notificationID.Value, postNotificationEvent.Username);

        //    var postDeliveryData_Results = new List<PostDeliveryDataResult>();
        //    foreach (var deliveryData in postNotificationEvent.DeliveryData)
        //    {
        //        var delivery_Success = true;
        //        var delivery_Message = default(string);

        //        var template = notfReadModelInterface.GetNotificationTemplate(
        //               notificationID.Value, postNotificationEvent.LanguageID, deliveryData.ChannelID);

        //        if (template == null)
        //        {
        //            delivery_Message = "Template not exists [ NotificationID (" + notificationID.Value + "), ChannelID (" +
        //                deliveryData.ChannelID + ") and LanguageID (" + postNotificationEvent.LanguageID + ") ]";

        //            delivery_Success = false;
        //        }

        //        if (delivery_Success)
        //        {
        //            string mailBody = template.TemplateContent;

        //            foreach (var notificationEventParameter in notificationParameters)
        //            {
        //                var postNotificationEventParameterValue = postNotificationEvent.NotificationEventParameters
        //                    .Where(nep => nep.Name == notificationEventParameter.ParameterName)
        //                    .Select(nep => nep.Value)
        //                    .SingleOrDefault();

        //                mailBody = mailBody.Replace("@" + notificationEventParameter.ParameterName + "@",
        //                    postNotificationEventParameterValue);
        //            }

        //            var mailMessage = new MailMessage
        //            {
        //                Subject = template.TemplateTitle,
        //                Body = mailBody,
        //                From = new MailAddress(NotificationsController.MailChannel_SmtpClient_FromAddress)
        //            };

        //            mailMessage.To.Add(new MailAddress(deliveryData.Recipient));

        //            var networkCredential = default(NetworkCredential);
        //            if (!string.IsNullOrWhiteSpace(NotificationsController.MailChannel_SmtpClient_Username))
        //            {
        //                networkCredential = new NetworkCredential
        //                (
        //                    NotificationsController.MailChannel_SmtpClient_Username,
        //                    NotificationsController.MailChannel_SmtpClient_Password
        //                );

        //                networkCredential.Domain = NotificationsController.MailChannel_SmtpClient_Domain;
        //            }

        //            try
        //            {
        //                this.SmtpClientWrapper.Send(mailMessage,
        //                    NotificationsController.MailChannel_SmtpClient_Host,
        //                    NotificationsController.MailChannel_SmtpClient_Port,
        //                    networkCredential
        //                );
        //            }
        //            catch (SmtpException smtpException)
        //            {
        //                Logger.LogAppError(HttpContext.Current, smtpException);

        //                delivery_Message = smtpException.Message;
        //                delivery_Success = false;
        //            }
        //        }

        //        managementModel.UpdateDeliveryStatus(deliveryData.ID,
        //            delivery_Success ? DeliveryStatus.Delivered : DeliveryStatus.Failed, postNotificationEvent.Username);

        //        postDeliveryData_Results.Add(new PostDeliveryDataResult
        //        {
        //            ID = deliveryData.ID,
        //            Success = delivery_Success,
        //            Message = delivery_Message,
        //        });
        //    }

        //    response.Success = !postDeliveryData_Results.Any(pdd => !pdd.Success);
        //    response.Body = new PostNotificationEventResult
        //    {
        //        DeliveryData = postDeliveryData_Results.ToArray(),
        //    };

        //    return response;
        //}


        //public ApiResponse<Dictionary<int, bool>> PostNotificationEvent([FromBody] List<Aruba.Business.DTO.DedicatedServer> dedicatedServers)
        //{
        //    var result = new ApiResponse<Dictionary<int, bool>>();
        //    result.Success = false;

        //    var managementModel = new NOTF_ModelInterface(null);

        //    var insertResults = new Dictionary<int, bool>();

        //    foreach (Aruba.Business.DTO.DedicatedServer dedicatedServer in dedicatedServers)
        //    {
        //        try
        //        {
        //            managementModel.InsertNotificationEvent(dedicatedServer);

        //            insertResults.Add(dedicatedServer.ID, true);
        //        }
        //        catch
        //        {
        //            insertResults.Add(dedicatedServer.ID, false);
        //        }
        //    }

        //    result.Success = true;
        //    result.Body = insertResults;

        //    return result;
        //}


        public ApiResponse<bool> GetNotificationEvents([FromBody] Aruba.Business.ReadModel.NotificationEvent[] events)
        {
            var result = new ApiResponse<bool>();

            result.Body = events.Length > 1;
            result.Success = true;
            return result;
        }

    }

    public class SmtpClientWrapper : ISmtpClientWrapper
    {
        public void Send(MailMessage mailMessage, string host, int? port, System.Net.ICredentialsByHost credentialsByHost)
        {
            using (var smtpClient = new SmtpClient())
            {
                smtpClient.Host = host;

                if (port.HasValue)
                {
                    smtpClient.Port = port.Value;
                }

                if (credentialsByHost != null)
                {
                    smtpClient.Credentials = credentialsByHost;
                }

                smtpClient.Send(mailMessage);
            }
        }
    }

    public interface ISmtpClientWrapper
    {
        void Send(MailMessage mailMessage, string host, int? port, System.Net.ICredentialsByHost credentialsByHost);
    }
}
