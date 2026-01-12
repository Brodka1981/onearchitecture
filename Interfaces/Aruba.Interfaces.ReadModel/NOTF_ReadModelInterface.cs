using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Managment.DAL.ReadDAL;
using System.Data.Entity.Core.Objects;
using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.DTO.Enums;

namespace Aruba.Interfaces.ReadModel
{
    public class NOTF_ReadModelInterface : ModelInterfaceBase
    {
        //ReadDAL dal= new ReadDAL();
        ArubaNotificationReadDAL dalNotification = new ArubaNotificationReadDAL();

        //public NOTF_ReadModelInterface(int? companyID)
        //    : base(companyID)
        //{
        //}

        public NOTF_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {   
        }

        public NotificationEventResult GetNotificationEvents(int? notificationTypeID, int? productFamilyID, int? productID, int? serviceTypeID, bool isExpired, bool isRead, string sortBy, string sortMode, int? currentPage, int? pageSize, string contractCode, string UniqueContextCode)
        {
            var result = new NotificationEventResult();

            var totRec = new ObjectParameter("TotRec", typeof(int));
            var listBase = dalNotification.Context.GetNotificationsEvent(false, null, notificationTypeID, productFamilyID, productID, serviceTypeID, isExpired, isRead, sortBy, sortMode, currentPage, pageSize, contractCode,UniqueContextCode, totRec).ToList();            

            var list = listBase.Select(
                        p => new NotificationEvent()
                        {
                            CompanyID = p.CompanyID,
                            Description = p.Description,
                            IsExpired = p.IsExpired,
                            IsRead = p.IsRead,
                            NotificationEventID = p.NotificationEventID,
                            NotificationID = p.NotificationID,
                            NotificationTypeID = p.NotificationTypeID,
                            NotifiedOnUtc = p.NotifiedOnUtc,
                            OrderID = p.OrderID,
                            ProductFamilyID = p.ProductFamilyID,
                            ProductID = p.ProductID,
                            ServiceID = p.ServiceID,                                            
                            ServiceTypeID = p.ServiceTypeID,
                            ServiceTypeName = p.ServiceTypeName,
                            CustomerID = p.CustomerID,
                        })
                        .GroupBy(x=>x.NotificationEventID)
                        .Select(x => x.First()).ToList();

            list.ForEach(not => not.Parameters =
                listBase.Where(a => a.Par_NotificationEventID == not.NotificationEventID)
                .Select(n => new NotificationEventParameter()
                {
                    IsMandatory = n.Par_IsMandatory,
                    ParameterName = n.Par_ParameterName,
                    ParameterTypeDescription = n.Par_ParameterTypeDescription,
                    ParameterTypeID = n.Par_ParameterTypeID,
                    ParameterValue = n.Par_ParameterValue
                }).ToList()
            );

            result.CurrentPage = currentPage;
            result.TotRec = (int)totRec.Value;
            result.NotificationEvents = list;

            return result;
            
        }

        public IEnumerable<NotificationEventParameter> GetNotificationsEventParameters(int notificationEventID)
        {
            List<NotificationEventParameter> result = new List<NotificationEventParameter>();

            var listParams = dalNotification.Context.GetNotificationsEventParameters(notificationEventID);

            if (listParams != null)
            {
                result = listParams.Select(
                        p => new NotificationEventParameter()
                        {
                           IsMandatory = p.IsMandatory,
                           ParameterName = p.ParameterName,
                           ParameterTypeDescription = p.ParameterTypeDescription,
                           ParameterTypeID = p.ParameterTypeID,
                           ParameterValue = p.ParameterValue
                        }).ToList();
            }

            return result;
        }

        public NotificationTemplate GetNotificationTemplate(int notificationID, int language, int channelID)
        {
            var result = default(NotificationTemplate);

            var notificationTemplates = dalNotification.Context
                .GetNotificationTemplate(notificationID, null, channelID)                                
                .ToList();

            //try to get traslated template
            var translatedTemplate = notificationTemplates.FirstOrDefault(nt => nt.LanguageID == language);

            //If not found try to get Default Template id:10
            if (translatedTemplate == null)
            {
                translatedTemplate = notificationTemplates.FirstOrDefault(nt => nt.LanguageID == 10);
            }

            //If not found try to get the first template
            if (translatedTemplate == null)
            {
                translatedTemplate = notificationTemplates.OrderBy(nt=>nt.LanguageID).FirstOrDefault();
            }

            if (translatedTemplate != null)
            {
                MailFormat? mailFormat = null;
                if (Enum.GetNames(typeof(MailFormat)).Contains(translatedTemplate.MailFormat, StringComparer.InvariantCultureIgnoreCase))
                {
                    mailFormat =
                        (MailFormat)Enum.Parse(typeof(MailFormat), translatedTemplate.MailFormat, true);
                }

                if (mailFormat == null)
                {
                    throw new WorkflowOperationException(
                        MessageCodesNotification.ERR_NOTIFICATIONTEMPLATE_WRONG_MAILFORMAT.AddPar(
                            translatedTemplate.MailFormat));
                }

                var NotificationTemplateAttachments = GetNotificationTemplateAttachments(notificationID, translatedTemplate.LanguageID, channelID);

                result = new NotificationTemplate
                {
                    NotificationID = translatedTemplate.NotificationID,
                    LanguageID = translatedTemplate.LanguageID,
                    ChannelID = translatedTemplate.ChannelID,
                    TemplateTitle = translatedTemplate.TemplateTitle,
                    TemplateContent = translatedTemplate.TemplateContent,
                    MailFormat = mailFormat.Value,
                    NotificationTemplateAttachments= NotificationTemplateAttachments,
                };
            }
            return result;
        }
        public NotificationTemplate GetNotificationTemplate(int notificationID, List<int> languages, int channelID)
        {
            var result = default(NotificationTemplate);

            var getNotificationTemplate_Result = dalNotification.Context
                .GetNotificationTemplate(notificationID, null, channelID)
                .Where(t => languages.Contains(t.LanguageID))     
                .OrderBy(x =>
                {
                    var index = languages.IndexOf(x.LanguageID);
                    return index < 0 ? int.MaxValue : index;
                })          
                .FirstOrDefault();




            if (getNotificationTemplate_Result != null)
            {
                MailFormat? mailFormat = null;
                if (Enum.GetNames(typeof (MailFormat)).Contains(getNotificationTemplate_Result.MailFormat, StringComparer.InvariantCultureIgnoreCase))
                {
                    mailFormat =
                        (MailFormat) Enum.Parse(typeof (MailFormat), getNotificationTemplate_Result.MailFormat, true);
                }

                if (mailFormat == null)
                {
                    throw new WorkflowOperationException(
                        MessageCodesNotification.ERR_NOTIFICATIONTEMPLATE_WRONG_MAILFORMAT.AddPar(
                            getNotificationTemplate_Result.MailFormat));
                }

                var NotificationTemplateAttachments = GetNotificationTemplateAttachments(notificationID, getNotificationTemplate_Result.LanguageID, channelID);

                result = new NotificationTemplate
                {
                    NotificationID = getNotificationTemplate_Result.NotificationID,
                    LanguageID = getNotificationTemplate_Result.LanguageID,
                    ChannelID = getNotificationTemplate_Result.ChannelID,
                    TemplateTitle = getNotificationTemplate_Result.TemplateTitle,
                    TemplateContent = getNotificationTemplate_Result.TemplateContent,
                    MailFormat = mailFormat.Value,
                    NotificationTemplateAttachments= NotificationTemplateAttachments,
                };
            }
            return result;
        }

        public IEnumerable<NotificationParameter> GetNotificationParameters(int notificationID)
        {
            List<NotificationParameter> result = new List<NotificationParameter>();

            var listParams = dalNotification.Context.GetNotificationParameters(notificationID);

            if (listParams != null)
            {
                result = listParams.Select(
                        p => new NotificationParameter()
                        {
                            CreatedBy = p.CreatedBy,
                            CreatedOnUtc = p.CreatedOnUtc,
                            IsMandatory = p.IsMandatory,
                            ModifiedBy = p.ModifiedBy,
                            ModifiedOnUtc = p.ModifiedOnUtc,
                            NotificationID = p.NotificationID,
                            ParameterName = p.ParameterName,
                            ParameterTypeID = p.ParameterTypeID,
                            ParameterType = (NotificationParameterType)p.ParameterTypeID
                        }).ToList();
            }

            return result;
        }

        public int? GetNotificationID(int? companyID, int? brandID, int? productID, int? productFamilyTypeID, int notificationTypeID)
        {
            List<NotificationParameter> result = new List<NotificationParameter>();

            var notificationID = dalNotification.Context.GetNotificationID(
                companyID, brandID, productID, productFamilyTypeID, notificationTypeID).Single();

            if (notificationID.HasValue)
            {
                return notificationID.Value;
            }
            return null;
        }

        public DeliveryStatus? GetDeliveryStatus(string ID)
        {
            var deliveryStatus = dalNotification.Context.GetDeliveryStatus(ID).FirstOrDefault();
            return deliveryStatus != null
                ? (DeliveryStatus?)deliveryStatus
                : null;
        }


        public List<NotificationInfo> GetNotifications(int? notificationID, int? companyID, int? brandID, int? productID, int? productFamilyTypeID, int notificationTypeID)
        {
            //List<NotificationParameter> result = new List<NotificationParameter>();

            var notifications = dalNotification.Context.GetNotifications(
                notificationID, companyID, brandID, productID, productFamilyTypeID, notificationTypeID).Select(p => new NotificationInfo() 
                {
                          NotificationID = p.NotificationID  ,
                          Description = p.Description   ,
                          CompanyID = p.CompanyID  ,
                          NotificationTypeID = p.NotificationTypeID  ,
                          ProductFamilyID = p.ProductFamilyID  ,
                          ProductID = p.ProductID  ,
                          CreatedOnUtc = p.CreatedOnUtc  ,
                          CreatedBy = p.CreatedBy  ,
                          ModifiedOnUtc = p.ModifiedOnUtc  ,
                          ModifiedBy = p.ModifiedBy  ,
                          ServiceTypeID = p.ServiceTypeID  ,
                          BrandID = p.BrandID  ,
                          DefaultSender  = p.DefaultSender
                }).ToList();

            return notifications;
        }

        public List<AdditionalNotificationInfo> GetAdditionalNotifications(int masterNotificationID)
        {
            return dalNotification.Context.GetActiveAdditionalNotifications(masterNotificationID).Select(notification => new AdditionalNotificationInfo
            {
                NotificationID = notification.NotificationID,
                Description = notification.Description,
                CompanyID = notification.CompanyID,
                NotificationTypeID = notification.NotificationTypeID,
                ProductFamilyID = notification.ProductFamilyID,
                ProductID = notification.ProductID,
                CreatedOnUtc = notification.CreatedOnUtc,
                CreatedBy = notification.CreatedBy,
                ModifiedOnUtc = notification.ModifiedOnUtc,
                ModifiedBy = notification.ModifiedBy,
                ServiceTypeID = notification.ServiceTypeID,
                BrandID = notification.BrandID,
                DefaultSender = notification.DefaultSender,
                MustHavePrvCons = notification.MustHavePrvCons,
                ValidIf = notification.ValidIf,
                NotValidIf = notification.NotValidIf
            }).ToList();
        }

        public NotificationResource GetResourceContent(string cid)
        {
            return dalNotification.Context.Select_ResourceByCid(cid)
                .Select(x => new NotificationResource 
                {
                    Cid = x.Cid,
                    FileName = x.FileName,
                    CheckSum = x.CheckSum,
                    MimeType = x.MimeType,
                    Size = x.Size,
                    FileExtension = x.FileExtension,
                    Content = x.Content
                })
                .SingleOrDefault();        
        }

        public SearchNotificationEventResult SearchNotificationEvents(int? notificationTypeID, int? productFamilyID, int? productID, int? serviceTypeID, bool isExpired, bool isRead, bool? isCopy, string contractCode, string orderCode, int? serviceID, string uniqueContextCode, Guid? deliveryID, string sortBy, string sortMode, int? currentPage, int? pageSize)
        {
            var result = new SearchNotificationEventResult();

            var totRec = new ObjectParameter("TotRec", typeof(int));
            var listBase = dalNotification.Context.SearchNotificationsEvent(false, null, notificationTypeID, productFamilyID, productID, serviceTypeID, isExpired, isRead, sortBy, sortMode, currentPage, pageSize, orderCode, serviceID, isCopy, deliveryID, totRec).ToList();

            var list = listBase.Select(
                        p => new SearchNotificationEvent()
                        {
                            CompanyID = p.CompanyID,
                            Description = p.Description,
                            IsExpired = p.IsExpired,
                            IsRead = p.IsRead,
                            NotificationEventID = p.NotificationEventID,
                            NotificationID = p.NotificationID,
                            NotificationTypeID = p.NotificationTypeID,
                            NotifiedOnUtc = p.NotifiedOnUtc,
                            OrderID = p.OrderID,
                            ProductFamilyID = p.ProductFamilyID,
                            ProductID = p.ProductID,
                            ServiceID = p.ServiceID,
                            ServiceTypeID = p.ServiceTypeID,
                            ServiceTypeName = p.ServiceTypeName,
                            CustomerID = p.CustomerID,
                            IsCopy = p.IsCopy,
                            Recipient = p.Recipient,
                            Sender = p.Sender,
                            Title = p.Title,
                            StatusID = p.StatusID,
                            DeliveryID = p.DeliveryID,
                            OrderCode = p.OrderCode
                        }).ToList();
                        

            result.CurrentPage = currentPage;
            result.TotRec = (int)totRec.Value;
            result.NotificationEvents = list;

            return result;

        }

        public GetNotificationEventByDeliveryIDResult GetNotificationEventByDeliveryID(Guid deliveryID)
        {
            var result = dalNotification.Context.GetNotificationEventByDeliveryID(deliveryID).Select(
                        p => new GetNotificationEventByDeliveryIDResult()
                        {
                            CompanyID = p.CompanyID,
                            Description = p.Description,
                            IsExpired = p.IsExpired,
                            IsRead = p.IsRead,
                            NotificationEventID = p.NotificationEventID,
                            NotificationID = p.NotificationID,
                            NotificationTypeID = p.NotificationTypeID,
                            NotifiedOnUtc = p.NotifiedOnUtc,
                            OrderID = p.OrderID,
                            ProductFamilyID = p.ProductFamilyID,
                            ProductID = p.ProductID,
                            ServiceID = p.ServiceID,
                            ServiceTypeID = p.ServiceTypeID,
                            ServiceTypeName = p.ServiceTypeName,
                            CustomerID = p.CustomerID,
                            IsCopy = p.IsCopy,
                            Recipient = p.Recipient,
                            Sender = p.Sender,
                            Title = p.Title,
                            StatusID = p.StatusID,
                            DeliveryID = p.DeliveryID,
                            OrderCode = p.OrderCode,
                            Content = p.Content
                        }).SingleOrDefault();


            return result;

        }





        public List<NotificationTemplateAttachment> GetNotificationTemplateAttachments(int notificationID, int languageID, int channelID)
        {

            var TemplateAttachments = dalNotification.Context.GetNotificationTemplateAttachments(
                        notificationID, languageID, channelID).Select(p => new NotificationTemplateAttachment()
                        {
                            NotificationTemplateAttachmentsID = p.NotificationTemplateAttachmentsID,
                            NotificationID = p.NotificationID,
                            LanguageID = p.LanguageID,
                            ChannelID = p.ChannelID,
                            AttachmentFileName = p.AttachmentFileName,
                         }).ToList(); ;

            return TemplateAttachments;
        }

        public IEnumerable<InternalPaymentNotificationParameters> GetInternalPaymentNotifications()
        {
            var res = dalNotification.Context.USP_GetInternalPaymentNotifications().Select(p => new InternalPaymentNotificationParameters()
            {
                InternalPaymentNotificationID=p.InternalPaymentNotificationID,
                IsProcessing=p.IsProcessing,
                PaymentID=p.PaymentID,
                MailSent = p.MailSent,
                MailDate = p.MailDate,
            }).ToList(); ;
            return res;
        }

        public InternalPaymentNotificationParameters Pick_Next_InternalPaymentNotifications()
        {
            var res = dalNotification.Context.USP_Pick_Next_InternalPaymentNotifications().Select(p => new InternalPaymentNotificationParameters()
            {
                InternalPaymentNotificationID = p.InternalPaymentNotificationID,
                IsProcessing = p.IsProcessing,
                PaymentID = p.PaymentID,
                MailSent = p.MailSent,
                MailDate = p.MailDate,
            }).FirstOrDefault(); ;
            return res;
        }

        public int? GetNotificationLanguageId(string isoCode)
        {
            return dalNotification.Context.GetLanguageId(isoCode).FirstOrDefault();
        }

        public bool ExistsNotificationEventByContextCode(NotificationType notificationType, string contextCode)
        {
            return dalNotification.Context.ExistsNotificationEventByContextCode((int)notificationType, contextCode).FirstOrDefault().Value;
        }

    }
}
