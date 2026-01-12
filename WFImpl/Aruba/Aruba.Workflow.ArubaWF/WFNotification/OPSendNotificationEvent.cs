using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text.RegularExpressions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFNotification
{
    public class OPSendNotificationEvent : OperationBase<DTO.PostNotificationEvent, ReadModel.PostNotificationEventResult, NullWorkflowOperationValidator<DTO.PostNotificationEvent>>
    {
        private const int MaxSmsSize = 160;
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


        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        #region Settings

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

        private static string SmsChannel_SmsClient_From
        {
            get
            {
                var SmsChannel_SmsClient_From = ConfigurationManager.AppSettings.Get("SmsChannel_SmsClient_From").ToStringEx();
                return SmsChannel_SmsClient_From;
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

        #endregion

        public OPSendNotificationEvent(DTO.PostNotificationEvent parameter) : base(parameter) { }

        private COMM_ReadModelInterface commReadModelInterface;
        private NOTF_ReadModelInterface notfReadModelInterface;
        private CUST_ReadModelInterface custReadModelInterface;

        private Dictionary<string, bool> emailConsentCache = new Dictionary<string, bool>();
        private Dictionary<string, bool> validationConditionCache = new Dictionary<string, bool>();

        public class NotificationEventSendingState
        {
            public Dictionary<int, InsertNotificationEventResult> InsertNotificationEventResults { get; set; }
            public Dictionary<int, DTO.PostNotificationEvent> AdditionalNotificationEvents { get; set; }
        }

        private bool CanSendAdditionalNotification(AdditionalNotificationInfo additionalNotification, DTO.PostNotificationEvent notificationEvent, DTO.PostDeliveryData deliveryData)
        {
            if (deliveryData.IsCopy)
            {
                return false;
            }

            if (additionalNotification.MustHavePrvCons)
            {
                var deliveryEmail = deliveryData.Recipient.ToUpperInvariantSmart();
                bool userEmailConsent;

                if (!emailConsentCache.TryGetValue(deliveryEmail, out userEmailConsent))
                {
                    userEmailConsent = emailConsentCache[deliveryEmail] = custReadModelInterface.GetUserMailConsent(deliveryData.Recipient);
                }

                if (!userEmailConsent)
                {
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(additionalNotification.ValidIf))
            {
                bool validationConditionState;
                if (!validationConditionCache.TryGetValue(additionalNotification.ValidIf, out validationConditionState))
                {
                    validationConditionState = validationConditionCache[additionalNotification.ValidIf] =
                        NotificationValidator.Instance.ValidateNotificationCondition(additionalNotification.ValidIf, notificationEvent);
                }

                if (!validationConditionState)
                {
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(additionalNotification.NotValidIf))
            {
                bool validationConditionState;
                if (!validationConditionCache.TryGetValue(additionalNotification.NotValidIf, out validationConditionState))
                {
                    validationConditionState = validationConditionCache[additionalNotification.NotValidIf] = 
                        NotificationValidator.Instance.ValidateNotificationCondition(additionalNotification.NotValidIf, notificationEvent);
                }

                if (validationConditionState)
                {
                    return false;
                }
            }

            return true;
        }

        private DTO.PostNotificationEvent GetNotificationEventForAdditionalNotification(DTO.PostNotificationEvent mainNotificationEvent, int additionalNotificationEventTypeID)
        {
            var deliveryData = new List<DTO.PostDeliveryData>();
            var eventParameters = new List<DTO.PostNotificationEventParameter>();

            foreach (var data in mainNotificationEvent.DeliveryData)
            {
                deliveryData.Add(new DTO.PostDeliveryData
                {
                    ChannelID = data.ChannelID,
                    ID = Guid.NewGuid(),
                    IsCopy = data.IsCopy,
                    Recipient = data.Recipient,
                    Sender = data.Sender,
                    SubjectCopyPrefix = data.SubjectCopyPrefix
                });
            }

            foreach (var parameter in mainNotificationEvent.NotificationEventParameters)
            {
                eventParameters.Add(new DTO.PostNotificationEventParameter
                {
                    Name = parameter.Name,
                    Value = parameter.Value
                });
            }

            return new DTO.PostNotificationEvent
            {
                BrandCode = mainNotificationEvent.BrandCode,
                CompanyCode = mainNotificationEvent.CompanyCode,
                IsExpired = mainNotificationEvent.IsExpired,
                LanguageID = mainNotificationEvent.LanguageID,
                NotificationTypeID = additionalNotificationEventTypeID,
                OrderID = mainNotificationEvent.OrderID,
                ProductFamilyID = mainNotificationEvent.ProductFamilyID,
                ProductID = mainNotificationEvent.ProductID,
                ServiceID = mainNotificationEvent.ServiceID,
                ServiceTypeID = mainNotificationEvent.ServiceTypeID,
                UserID = mainNotificationEvent.UserID,
                Username = mainNotificationEvent.Username,
                DeliveryData = deliveryData,
                NotificationEventParameters = eventParameters
            };
        }

        public override void Run()
        {
            try
            {

                commReadModelInterface = new COMM_ReadModelInterface(UserContext);
                notfReadModelInterface = new NOTF_ReadModelInterface(UserContext);
                custReadModelInterface = new CUST_ReadModelInterface(UserContext);

                if (string.IsNullOrEmpty(Parameter.BrandCode))
                    Parameter.BrandCode = "Aruba";

                int brandID = commReadModelInterface.GetBrandIdFromCode(Parameter.BrandCode);
                int companyID = custReadModelInterface.GetCompanyIdByCode(Parameter.CompanyCode);

                Parameter.LanguageID = GetLanguageIdForNotification(Parameter.LanguageID, Parameter.UserID);

                if (GetObjectState<NotificationEventSendingState>() == null)
                {
                    SetObjectState(new NotificationEventSendingState
                    {
                        AdditionalNotificationEvents = null,
                        InsertNotificationEventResults = new Dictionary<int, InsertNotificationEventResult>()
                    });
                }

                var notification = notfReadModelInterface.GetNotifications(null, companyID, brandID,
                        Parameter.ProductID, Parameter.ProductFamilyID, Parameter.NotificationTypeID).FirstOrDefault();

                if (notification == null)
                {
                    throw new WorkflowOperationException(MessageCodesNotification.ERR_NOTIFICATION_NOT_EXIST);
                }

                var mainNotificationResult = SendNotification(notification, Parameter);

                var additionalNotifications = notfReadModelInterface.GetAdditionalNotifications(notification.NotificationID);
                if (additionalNotifications.Count > 0)
                {
                    // this must be done in two iterations because we need to ensure that we are saving integral operation state
                    var operationState = GetObjectState<NotificationEventSendingState>();
                    if (operationState.AdditionalNotificationEvents == null)
                    {
                        var additionalNotificationEvents = new Dictionary<int, DTO.PostNotificationEvent>();

                        foreach (var additionalNotification in additionalNotifications)
                        {
                            additionalNotificationEvents[additionalNotification.NotificationID] = GetNotificationEventForAdditionalNotification(Parameter, additionalNotification.NotificationTypeID);
                        }

                        // we need to preserve exactly the same notification events for additional notifications to use them in case of failure
                        operationState.AdditionalNotificationEvents = additionalNotificationEvents;
                        SetObjectState(operationState);
                    }

                    foreach (var additionalNotification in additionalNotifications)
                    {
                        SendNotification(additionalNotification, operationState.AdditionalNotificationEvents[additionalNotification.NotificationID]);
                    }
                }


                Result = mainNotificationResult;
            }
            catch (WorkflowOperationException e)
            {
                throw e;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesNotification.ERR_POST_NOTIFICATION_EVENT)
                {
                    SystemException = e
                };
            }
        }

        private PostNotificationEventResult SendNotification(NotificationInfo notification, DTO.PostNotificationEvent notificationEvent)
        {
            try
            {
                var isAdditionalNotification = notification is AdditionalNotificationInfo;

                var notificationParameters = notfReadModelInterface.GetNotificationParameters(notification.NotificationID);

                if (notificationParameters == null || notificationParameters.Count().Equals(0) && !isAdditionalNotification)
                {
                    throw new WorkflowOperationException(MessageCodesNotification.ERR_NOTIFICATIONPARAMETERS_NOT_EXIST);
                }

                if (isAdditionalNotification)
                {
                    // only for additional notifications: strip down input parameters to only those needed by notification
                    var neededNotificationParameters = notificationParameters.Select(parameter => parameter.ParameterName.ToUpperInvariantSmart()).ToList();
                    var neededEventParameters = new List<DTO.PostNotificationEventParameter>();

                    if (neededNotificationParameters.Count > 0)
                    {
                        foreach (var parameter in notificationEvent.NotificationEventParameters)
                        {
                            if (neededNotificationParameters.Contains(parameter.Name.ToUpperInvariantSmart()))
                            {
                                neededEventParameters.Add(parameter);
                            }
                        }
                    }

                    notificationEvent.NotificationEventParameters = neededEventParameters;
                }

                // Parameter Check
                CheckPostNotificationEventParameters_Result parametersCheck = NotificationValidator.Instance.CheckPostNotificationEventParameters(notificationEvent.NotificationEventParameters, notificationParameters);
                if (!parametersCheck.Success)
                {
                    throw new WorkflowOperationException(parametersCheck.MessageCode);
                }
                
                var managementModel = new NOTF_ModelInterface(UserContext);
                Func<bool, InsertNotificationEventResult> getCurrentInsertNotificationEventResult = (isAdditional) =>
                {
                    InsertNotificationEventResult currentInsertNotificationEventResult = null;

                    var operationState = GetObjectState<NotificationEventSendingState>();
                    if (!operationState.InsertNotificationEventResults.TryGetValue(notification.NotificationID, out currentInsertNotificationEventResult))
                    {
                        currentInsertNotificationEventResult = operationState.InsertNotificationEventResults[notification.NotificationID] =
                            managementModel.InsertNotificationEvent(notificationEvent, notification.NotificationID, notificationEvent.Username, !isAdditional);

                        SetObjectState(operationState);
                    }

                    return currentInsertNotificationEventResult;
                };

                InsertNotificationEventResult insertNotificationEventResult = null;
                if (!isAdditionalNotification)
                {
                    insertNotificationEventResult = getCurrentInsertNotificationEventResult(false);
                }
                
                var postDeliveryData_Results = new List<ReadModel.PostDeliveryDataResult>();
                foreach (var deliveryData in notificationEvent.DeliveryData)
                {
                    //This block here because i can use different channel with same template
                    //Find the right sender ad put it in PostDeliveryData.sender before to write it on db
                    string defaultSender;
                    if (string.IsNullOrEmpty(notification.DefaultSender))
                    {
                        //3rd Choice: sender from AppSettings 
                        if (deliveryData.ChannelID == (int)DeliveryChannel.Mail)
                        {
                            defaultSender = OPSendNotificationEvent.MailChannel_SmtpClient_FromAddress;
                        }
                        else if (deliveryData.ChannelID == (int)DeliveryChannel.Sms)
                        {
                            defaultSender = OPSendNotificationEvent.SmsChannel_SmsClient_From;
                        }
                        else
                        {
                            throw new NotImplementedException("Only Email and Sms delivery type are implemented");
                        }
                    }
                    else
                    {
                        //2nd  Choice: default sender from notification 
                        defaultSender = notification.DefaultSender;
                    }
                    //1st  Choice: sender from deliveryData 
                    if (string.IsNullOrEmpty(deliveryData.Sender))
                    {
                        deliveryData.Sender = defaultSender;
                    }
                    
                    var deliveryStatus = notfReadModelInterface.GetDeliveryStatus(deliveryData.ID.ToString());
                    if (deliveryStatus.HasValue && deliveryStatus.Value == DeliveryStatus.Delivered)
                    {
                        continue;
                    }

                    if (isAdditionalNotification)
                    {
                        if (!CanSendAdditionalNotification((AdditionalNotificationInfo)notification, notificationEvent, deliveryData))
                        {
                            continue;
                        }

                        insertNotificationEventResult = getCurrentInsertNotificationEventResult(true);
                        if (!deliveryStatus.HasValue)
                        {
                            managementModel.InsertDeliveryData(insertNotificationEventResult, deliveryData);
                        }
                    }

                    var delivery_Success = true;
                    var delivery_Message = default(string);

                    var template = notfReadModelInterface.GetNotificationTemplate(
                           notification.NotificationID, notificationEvent.LanguageID.Value, deliveryData.ChannelID);

                    if (template == null)
                    {
                        delivery_Message = "Template not exists [ NotificationID (" + notification.NotificationID + "), ChannelID (" +
                            deliveryData.ChannelID + ") and LanguageID (" + notificationEvent.LanguageID + ") ]";

                        delivery_Success = false;
                    }

                    var mailBody = string.Empty;
                    var mailSubject = string.Empty;
                    var mailBodyCrypted = string.Empty;
                    var mailSubjectCrypted = string.Empty;

                    if (delivery_Success)
                    {
                        mailBody = template.TemplateContent;
                        mailSubject = template.TemplateTitle;                        
                        
                        var stringSectionHelper = new StringSectionHelper("{{{0}={1}}}", "{{/{0}}}");

                        //Handle sections
                        foreach (var notificationEventParameter in notificationParameters.Where(p => p.ParameterType == NotificationParameterType.Section))
                        {
                            var valuesPassed = notificationEvent
                                .NotificationEventParameters
                                .Where(p => p.Name == notificationEventParameter.ParameterName)
                                .Select(p => p.Value)
                                .ToList();

                            mailBody = stringSectionHelper.BuildSection(mailBody, notificationEventParameter.ParameterName, valuesPassed);
                        }

                        //create copy that will be crypted if necessary
                        mailBodyCrypted = mailBody;
                        mailSubjectCrypted = template.TemplateTitle;

                        foreach (var notificationEventParameter in notificationParameters.Where(p => p.ParameterType != NotificationParameterType.Section))
                        {
                            var postNotificationEventParameter = notificationEvent.NotificationEventParameters
                                .Where(nep => nep.Name == notificationEventParameter.ParameterName)
                                .SingleOrDefault();

                            var postNotificationEventParameterValue = string.Empty;
                            var postNotificationEventParameterValueCrypted = string.Empty;
                            var notificationEventParameterName = "@" + notificationEventParameter.ParameterName + "@";

                            if (postNotificationEventParameter != null)
                            { 
                                if (postNotificationEventParameter.IsCrypted)
                                {
                                    postNotificationEventParameterValue = postNotificationEventParameter.Value.Decrypt();
                                    postNotificationEventParameterValueCrypted = "********";
                                }
                                else
                                {
                                    postNotificationEventParameterValue = postNotificationEventParameter.Value;
                                    postNotificationEventParameterValueCrypted = postNotificationEventParameter.Value;
                                }
                            }
                            
                            mailBodyCrypted = mailBodyCrypted.Replace(notificationEventParameterName, postNotificationEventParameterValueCrypted);
                            mailSubjectCrypted = mailSubjectCrypted.Replace(notificationEventParameterName, postNotificationEventParameterValueCrypted);

                            mailBody = mailBody.Replace(notificationEventParameterName, postNotificationEventParameterValue);
                            mailSubject = mailSubject.Replace(notificationEventParameterName, postNotificationEventParameterValue);
                        }

                        if (deliveryData.IsCopy)
                        {
                            mailSubject = deliveryData.SubjectCopyPrefix + mailSubject;
                        }

                        //see before for calculated deliveryData.Sender  (var defaultSender)
                        var from = deliveryData.Sender;

                        if (deliveryData.ChannelID == (int)DeliveryChannel.Mail)
                        {
                            var mailMessage = new MailMessage
                            {
                                Subject = mailSubject,
                                Body = mailBody,
                                From = new MailAddress(from)
                            };


                            //attachments NotificationTemplateAttachments
                            var AdditionalAttachFileNames = template.NotificationTemplateAttachments;
                            if (AdditionalAttachFileNames != null && AdditionalAttachFileNames.Count > 0)
                            {
                                var attachPath = ConfigurationManager.AppSettings.Get("PathShare").ToStringEx();
                                foreach (var AdditionalAttachFileName in AdditionalAttachFileNames)
                                {
                                    if (!string.IsNullOrEmpty(AdditionalAttachFileName.AttachmentFileName))
                                    {
                                        var attachFile = Path.Combine(attachPath, AdditionalAttachFileName.AttachmentFileName);
                                        if (File.Exists(attachFile))
                                        {
                                            mailMessage.Attachments.Add(new Attachment(attachFile));
                                        }
                                    }
                                }
                            }

                            //additional attachments in parameters
                            if (Parameter.AdditionalAttachAbsoluteFileNames != null && Parameter.AdditionalAttachAbsoluteFileNames.Count > 0)
                            {
                                foreach (var attachAbsoluteFileName in Parameter.AdditionalAttachAbsoluteFileNames)
                                {
                                    if (!string.IsNullOrEmpty(attachAbsoluteFileName))
                                    {
                                        if (File.Exists(attachAbsoluteFileName))
                                        {
                                            mailMessage.Attachments.Add(new Attachment(attachAbsoluteFileName));
                                        }
                                    }
                                }
                            }

                            switch (template.MailFormat)
                            {
                                case MailFormat.Html:
                                    mailMessage.IsBodyHtml = true;
                                    break;

                                case MailFormat.PlainText:
                                    mailMessage.IsBodyHtml = false;
                                    break;

                                default:
                                    throw new NotImplementedException("Unknown MailFormat type");
                            }

                            if (notificationEvent.UseCidAttachments)
                            {
                                var matches = Regex.Matches(mailBody, "<img.+?src=[\"']cid:(.+?)[\"'].+?>", RegexOptions.IgnoreCase);
                                if (matches.Count > 0)
                                {
                                    AlternateView htmlView = AlternateView.CreateAlternateViewFromString(mailBody, null, "text/html");
                                    mailMessage.AlternateViews.Add(htmlView);

                                    foreach (var matchObj in matches)
                                    {
                                        var match = (Match)matchObj;
                                        if (match.Groups.Count >= 2)
                                        {
                                            var cid = match.Groups[1].ToString();
                                            var dbResource = notfReadModelInterface.GetResourceContent(cid);
                                            if (dbResource != null)
                                            {
                                                var mediaType = MediaTypeNames.Image.Jpeg;
                                                switch (dbResource.FileExtension.ToLower())
                                                {
                                                    case "jpg":
                                                        mediaType = MediaTypeNames.Image.Jpeg;
                                                        break;
                                                    case "gif":
                                                        mediaType = MediaTypeNames.Image.Gif;
                                                        break;
                                                }

                                                Stream s = new MemoryStream(dbResource.Content);
                                                LinkedResource resource = new LinkedResource(s, mediaType);
                                                resource.ContentId = dbResource.Cid;
                                                resource.TransferEncoding = TransferEncoding.Base64;
                                                htmlView.LinkedResources.Add(resource);
                                            }
                                        }
                                    }
                                }
                            }

                            mailMessage.To.Add(deliveryData.Recipient);

                            var networkCredential = default(NetworkCredential);
                            if (!string.IsNullOrWhiteSpace(OPSendNotificationEvent.MailChannel_SmtpClient_Username))
                            {
                                networkCredential = new NetworkCredential
                                (
                                    OPSendNotificationEvent.MailChannel_SmtpClient_Username,
                                    OPSendNotificationEvent.MailChannel_SmtpClient_Password
                                );

                                networkCredential.Domain = OPSendNotificationEvent.MailChannel_SmtpClient_Domain;
                            }

                            try
                            {
                                this.SmtpClientWrapper.Send(mailMessage,
                                    OPSendNotificationEvent.MailChannel_SmtpClient_Host,
                                    OPSendNotificationEvent.MailChannel_SmtpClient_Port,
                                    networkCredential
                                );
                            }
                            catch (SmtpException smtpException)
                            {
                                delivery_Message = smtpException.Message;
                                delivery_Success = false;
                            }
                        }
                        else if (deliveryData.ChannelID == (int)DeliveryChannel.Sms)
                        {
                            //check parameters
                            var smsNumber = deliveryData.Recipient.RemoveWhitespacesSmart();
                            var smsSender = from;
                            var smsText = mailBody; // mailSubject;
                            if (smsText.Length > MaxSmsSize)
                                smsText = smsText.Substring(0, MaxSmsSize);

                            var smsUsername = ConfigurationManager.AppSettings.Get("SmsServiceUserName").ToStringEx();
                            var smsPassword = ConfigurationManager.AppSettings.Get("SmsServiceUserPassword").ToStringEx();

                            try
                            {
                                ServiceManager serviceManager = new ServiceManager();
                                var smsService = serviceManager.GetSmsService();

                                var request = new ServiceReferences.SmsService.SendSmsRequest();
                                request.AuthenticationHeader = new ServiceReferences.SmsService.AuthenticationHeader();
                                request.AuthenticationHeader.Username = smsUsername;
                                request.AuthenticationHeader.Password = smsPassword;
                                request.number = smsNumber;
                                request.smsText = smsText;
                                request.sender = smsSender;
                                var smsResponse = smsService.SendSms(request.AuthenticationHeader, request.number, request.smsText, request.sender);
                                if (!smsResponse.Success)
                                {
                                    throw new WorkflowOperationException(MessageCodesNotification.ERR_SENDING_SMS_FAILED, smsResponse.ResultMessage);
                                }
                            }
                            catch (Exception e)
                            {
                                delivery_Message = e.ToString();
                                delivery_Success = false;
                            }
                        }
                        else
                        {
                            throw new NotImplementedException("Only Email and Sms delivery type are implemented");
                        }
                    }

                    managementModel.UpdateDeliveryStatus(deliveryData.ID,
                        delivery_Success ? DeliveryStatus.Delivered : DeliveryStatus.Failed, notificationEvent.Username, deliveryData.IsCopy, notificationEvent.LanguageID.Value, mailSubjectCrypted, mailBodyCrypted);

                    postDeliveryData_Results.Add(new ReadModel.PostDeliveryDataResult
                    {
                        ID = deliveryData.ID,
                        Success = delivery_Success,
                        Recipient = deliveryData.Recipient,
                        Message = delivery_Message,
                    });
                }

                var result = new ReadModel.PostNotificationEventResult
                {
                    DeliveryData = postDeliveryData_Results.ToArray(),
                };

                if (postDeliveryData_Results != null && postDeliveryData_Results.Any(x => !x.Success))
                {
                    var infoMsg = "";
                    foreach (var postDeliveryData_Result in postDeliveryData_Results)
                    {
                        if (!string.IsNullOrEmpty(infoMsg))
                            infoMsg += "; ";
                        infoMsg += string.Format("Recipient: {0}, Success: {1}, Message: {2}, ID: {3}", postDeliveryData_Result.Recipient, postDeliveryData_Result.Success, postDeliveryData_Result.Message, postDeliveryData_Result.ID);
                    }

                    throw new WorkflowOperationException(MessageCodesNotification.ERR_POST_NOTIFICATION_EVENT, "There are some failed delivery, NotificationEventID: {0}, Errors: {1}", insertNotificationEventResult != null ? insertNotificationEventResult.NotificationEventID : -1, infoMsg);
                }

                return result;
            }
            catch (WorkflowOperationException e)
            {
                throw e;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesNotification.ERR_POST_NOTIFICATION_EVENT, e);
            }
        }

        private int GetLanguageIdForNotification(int? forcedLanguageID, int? customerID)
        {
            var technoCustreadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var notfReadModelInterface = new NOTF_ReadModelInterface(UserContext);
            var languageCode = "default"; //Default

            if (forcedLanguageID.HasValue && forcedLanguageID > 0)
            {
                return forcedLanguageID.Value;
            }
            else if (customerID.HasValue && customerID > 0)
            {
                languageCode = custReadModelInterface.GetCustomerLanguage(customerID.ToString());
            }                        

            var languageId = !string.IsNullOrWhiteSpace(languageCode) ?
                notfReadModelInterface.GetNotificationLanguageId(languageCode) :
                10;
            
            //If null return 10 -> default
            return languageId.Value;
        }


        public override void Reverse()
        {
            if (Result != null)
            {

            }
        }
    }
}
