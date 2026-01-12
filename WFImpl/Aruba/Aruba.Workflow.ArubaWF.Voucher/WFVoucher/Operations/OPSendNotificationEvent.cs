using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel.Voucher;
using System;
using System.Collections.Generic;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher.Operations
{
    public class OPSendNotificationEvent :  OperationBase<VoucherUserNotification, VoucherUserNotificationResult, NullWorkflowOperationValidator<VoucherUserNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSendNotificationEvent(VoucherUserNotification parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var postNotificationEvent = this.GetNotificationEvent(this.Parameter);
                var opsend = new Aruba.Workflow.ArubaWF.WFNotification.OPSendNotificationEvent(postNotificationEvent);

                opsend.Run();
            }
            catch (Exception e)
            {
                var voucher_ModelInterface = new Aruba.Interfaces.Model.VOUCHER_ModelInterface(UserContext);

                voucher_ModelInterface.UpdateVoucherNotification(
                    this.Parameter.ID,
                    e.ToString(),
                    VoucherNotificationStatus.Error,
                    null
                );

                throw;
            }
        }
        
        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        private Business.DTO.PostNotificationEvent GetNotificationEvent(VoucherUserNotification voucherUserNotification)
        {
            // send notification event
            var deliveryData = new List<Aruba.Business.DTO.PostDeliveryData>();
            deliveryData.Add(new Aruba.Business.DTO.PostDeliveryData
            {
                ChannelID = 1,
                Recipient = voucherUserNotification.UserEmail,
                Sender = "unittest1@staff.aruba.it",
                ID = Guid.NewGuid()
            });

            var notificationEventParameter = new List<Aruba.Business.DTO.PostNotificationEventParameter>();
            notificationEventParameter.Add(new Aruba.Business.DTO.PostNotificationEventParameter()
            {
                Name = "VOUCHERCODE",
                Value = voucherUserNotification.VoucherCode
            });

            var notificationEvent = new Aruba.Business.DTO.PostNotificationEvent()
            {
                NotificationTypeID = voucherUserNotification.NotificationTypeID,  // int 
                CompanyCode = voucherUserNotification.CompanyCode,  // string 
                BrandCode = voucherUserNotification.BrandCode,  // string 
                ProductID = null,  // int? 
                ProductFamilyID = null,  // int? 
                Username = voucherUserNotification.Username,  // string 
                UserID = 0,  // int 
                ServiceTypeID = null,  // int? 
                ServiceID = null,  // int? 
                OrderID = null,  // int? 
                IsExpired = false,  // bool 
                LanguageID = voucherUserNotification.LanguageID,  // int 
                NotificationEventParameters = notificationEventParameter,  // IEnumerable<PostNotificationEventParameter> 
                DeliveryData = deliveryData,  // IEnumerable<PostDeliveryData> 
            };
            return notificationEvent;
        }

    }
}
