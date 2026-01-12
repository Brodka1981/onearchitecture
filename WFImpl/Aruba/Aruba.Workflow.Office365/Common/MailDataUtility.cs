using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace Aruba.Workflow.Office365
{
    public class Office365MailDataUtility
    {
        public static PostNotificationEvent MapNotificationEvent(GetOffice365ServiceByServiceIDResult serviceData, DeliveryServiceOrder order)
        {
            //Built deliveryData
            var deliveryData = new List<PostDeliveryData>();
            deliveryData.Add(new PostDeliveryData
            {
                ChannelID = 1,
                Recipient = order.CustomerEmail,
                ID = Guid.NewGuid()
            });

            //Add copy address if exists
            string mailCopyAddress = ConfigurationManager.AppSettings["copy.mail.address.from"];
            if (!string.IsNullOrEmpty(mailCopyAddress))
            {
                deliveryData.Add(new PostDeliveryData
                {
                    ChannelID = 1,
                    Recipient = mailCopyAddress,
                    ID = Guid.NewGuid(),
                    IsCopy = true,
                    SubjectCopyPrefix = "(copia) "
                });
            }

            return new PostNotificationEvent()
            {
                DeliveryData = deliveryData,
                CompanyCode = "ARUBA",
                BrandCode = "ARUBA",
                ServiceID = serviceData.ServiceID,
                OrderID = serviceData.OrderID,
                LanguageID = 1,
                UserID = serviceData.LoginID.Value,
            };
        }

        public static string GetOfferDescription(int? classOfServiceId)
        {
            var offerDescription = string.Empty;
            var classOfService = (ClassOfService)classOfServiceId;

            switch (classOfService)
            {
                case ClassOfService.Office365_Online_Essentials:
                    offerDescription = MS365ServiceTitle.Microsoft_365_Business_Basic;
                    break;
                case ClassOfService.Office365_Business:
                    offerDescription = MS365ServiceTitle.Microsoft_365_Apps_For_Business;
                    break;
                case ClassOfService.Office365_Business_Premium:
                    offerDescription = MS365ServiceTitle.Microsoft_365_Business_Standard;
                    break;
                default:
                    throw new ApplicationException("Unsupported Class Of Service:" + classOfService);
            }

            return offerDescription;
        }
    }
}
