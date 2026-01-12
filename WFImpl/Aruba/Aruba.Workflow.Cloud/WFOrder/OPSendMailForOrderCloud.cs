using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class OPSendMailForOrderCloud : OperationBase<DTO.SendMailForCloudOrderInfo, DTO.PostNotificationEvent, NullWorkflowOperationValidator<DTO.SendMailForCloudOrderInfo>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSendMailForOrderCloud(DTO.SendMailForCloudOrderInfo parameter) : base(parameter) { }

        public override void Run()
        {
            var companyCode = "ARUBA";
            var brandCode = "Aruba";                       
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var cloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);

            //set NotificationTypeId
            int notificationTypeId = (int)NotificationType.Cloud_Recharge_Order_Confirmation_Mail;

            //We use only one template 'Cloud_Recharge_Order_Confirmation_Mail' for all scenario... 
            //if (Parameter.IsFirstOrder)
            //{

            //    if (string.IsNullOrWhiteSpace(Parameter.CouponUsed))
            //    {
            //        notificationTypeId = (int)NotificationType.Cloud_Recharge_Order_Confirmation_Mail;
            //    }
            //    else
            //    {
            //        notificationTypeId = (int)NotificationType.Cloud_Recharge_Order_Confirmation_Mail_FirstOrder_COUPON;
            //    }

            //}
            //else
            //{

            //    if (string.IsNullOrWhiteSpace(Parameter.CouponUsed))
            //    {
            //        notificationTypeId = (int)NotificationType.Cloud_Recharge_Order_Confirmation_Mail_Renew;
            //    }
            //    else
            //    {
            //        notificationTypeId = (int)NotificationType.Cloud_Recharge_Order_Confirmation_Mail_Renew_COUPON;
            //    }

            //}

            var anagraphicData = custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(Parameter.CustomerID);
            
            if (anagraphicData == null || anagraphicData.Anagrafica == null)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CUSTOMERID_NOT_FOUND.AddPar(Parameter.CustomerID));
            }

            string customerLanguage = anagraphicData.DatiAggiuntivi != null ? anagraphicData.DatiAggiuntivi.CommLanguage : string.Empty;            

            var cloudComputingService = cloudReadModelInterface.GetCloudComputingByServiceID(Parameter.CloudComputingID);
            var companyID = cloudComputingService.ParentCompanyId ?? cloudComputingService.CompanyID.Value;
            var companySettings = cloudReadModelInterface.GetCloudCompanySettings(companyID);

            //Built deliveryData
            var notificationEvent = new DTO.PostNotificationEvent();
            notificationEvent.CompanyCode = companyCode;
            notificationEvent.BrandCode = brandCode;
            notificationEvent.NotificationTypeID = notificationTypeId;
            notificationEvent.DeliveryData = BuildDeliveryData(anagraphicData);
            notificationEvent.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
            {
                new DTO.PostNotificationEventParameter() { Name = "ORDERID", Value = Parameter.OrderID.ToString() },
                new DTO.PostNotificationEventParameter() { Name = "TOTAL", Value = Parameter.TotalRecharge.ToString("N") },
                new DTO.PostNotificationEventParameter() { Name = "TOTALWITHVAT", Value = VatValuePrice(Parameter.TotalRecharge - Parameter.TotalDiscount).ToString("N") },
                new DTO.PostNotificationEventParameter() { Name = "ORDERDATE", Value = Parameter.OrderDate.ToString("dd/MM/yyyy") },
                new DTO.PostNotificationEventParameter() { Name = "COMPANY_SIGNATURE", Value = companySettings.CompanyEmailSignature },
                new DTO.PostNotificationEventParameter() { Name = "COMPANY_MAIN_WEBSITE", Value = companySettings.CompanyMainWebSite }
            };

            notificationEvent.Username = UserContext.UserName;            
            notificationEvent.OrderID = Parameter.OrderID;
            notificationEvent.UserID = Parameter.CustomerID;
            notificationEvent.ServiceID = Parameter.CloudComputingID;

            Result = notificationEvent;
        }

        public override void Reverse()
        {

        }

        private List<DTO.PostDeliveryData> BuildDeliveryData(ReadModel.AnagraficaExtended anagraphicData)
        {
            var deliveryData = new List<DTO.PostDeliveryData>();
            deliveryData.Add(new DTO.PostDeliveryData
            {
                ChannelID = 1,
                Recipient = anagraphicData.Anagrafica.Email,
                ID = Guid.NewGuid()
            });

            return deliveryData;
        }

        private decimal VatValuePrice(decimal price)
        {
            decimal vatValuePrice = price;

            if (string.IsNullOrWhiteSpace(Parameter.CouponUsed))
            {
                decimal vatValue = Parameter.VatRate;
                vatValuePrice *= (1 + vatValue / 100);
            }

            return Math.Round(vatValuePrice, 2, MidpointRounding.AwayFromZero);
        }
    }
}
