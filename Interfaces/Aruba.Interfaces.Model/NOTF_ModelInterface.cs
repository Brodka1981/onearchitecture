using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.FullDAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using NotificationEvent = Aruba.Business.DTO.NotificationEvent;

namespace Aruba.Interfaces.Model
{
    public class NOTF_ModelInterface : ModelInterfaceBase
    {
        //FullDAL dal = new FullDAL();
        ArubaNotificationFullDAL dalNotification = new ArubaNotificationFullDAL();
        ArubaCommSysFullDAL dalCommSys = new ArubaCommSysFullDAL();

        //public NOTF_ModelInterface(int? companyID)
        //    : base(companyID)
        //{
        //}

        public NOTF_ModelInterface(UserContext userContext)
            : base(userContext)
        {   
        }

        public void UpdateNotificationEvent(DTO.NotificationEvent notificationEvent, string modifiedBy)
        {
            var modifiedOnUtc = DateTime.UtcNow;

            dalNotification.Context.UpdateNotificationEvent(
                notificationEvent.NotificationEventID,
                notificationEvent.NotificationID,
                notificationEvent.CompanyID,
                notificationEvent.UserID,
                notificationEvent.NotifiedOnUtc,
                notificationEvent.IsRead,
                notificationEvent.IsExpired,
                notificationEvent.OrderID,
                notificationEvent.ServiceID,
                modifiedBy,
                modifiedOnUtc,
                notificationEvent.ContractCode,
                notificationEvent.UniqueContextCode
                );

        }

        public void UpdateNotificationEventAsRead(DTO.ReadNotificationDetails readNotificationEvent, string modifiedBy)
        {
            var modifiedOnUtc = DateTime.UtcNow;

            dalNotification.Context.UpdateNotificationEventAsRead(
                readNotificationEvent.NotificationEventID,
                modifiedBy,
                modifiedOnUtc);
        }

        public InsertNotificationEventResult InsertNotificationEvent(DTO.PostNotificationEvent postNotificationEvent_Command, int notificationID, string createBy, bool includeDeliveryData = true)
        {
            var insertNotificationEventResult = new InsertNotificationEventResult();
         
            var utcNow = DateTime.UtcNow;

            using (var tran = dalNotification.Context.Database.BeginTransaction())
            {
                // WORK IN PROGRESS - to be modified in the code refactoring
                int companyId = dalCommSys.Context.GetCompanyIDByCode(postNotificationEvent_Command.CompanyCode).FirstOrDefault().GetValueOrDefault();


                var notificationEventId = dalNotification.Context.InsertNotificationEvent(notificationID,
                                                            companyId,
                                                            postNotificationEvent_Command.UserID,
                                                            utcNow,
                                                            false,
                                                            postNotificationEvent_Command.IsExpired,
                                                            postNotificationEvent_Command.OrderID,
                                                            postNotificationEvent_Command.ServiceID,
                                                            utcNow,
                                                            createBy,
                                                            postNotificationEvent_Command.ContractCode,
                                                            postNotificationEvent_Command.UniqueContextCode);

                insertNotificationEventResult.NotificationEventID = notificationEventId.Single().Value;

                foreach (var param in postNotificationEvent_Command.NotificationEventParameters)
                {
                    string value = "";
                    if (param.IsCrypted)
                    {
                        value = "[redacted]";
                    }
                    else
                    {
                        value = param.Value;
                    }

                    dalNotification.Context.InsertNotificationEventParameter(insertNotificationEventResult.NotificationEventID,
                        notificationID, param.Name, value, DateTime.UtcNow, createBy, null, null);
                }

                if (includeDeliveryData)
                {
                    foreach (var data in postNotificationEvent_Command.DeliveryData)
                    {
                        dalNotification.Context.InsertDeliverData(data.ID, insertNotificationEventResult.NotificationEventID,
                            (int)DeliveryStatus.Delivering, data.ChannelID, data.Recipient, data.Sender);
                    }
                }

                tran.Commit();
            }

            return insertNotificationEventResult;
        }

        public void InsertDeliveryData(InsertNotificationEventResult insertNotificationEventResult, DTO.PostDeliveryData data)
        {
            dalNotification.Context.InsertDeliverData(data.ID, insertNotificationEventResult.NotificationEventID,
                (int)DeliveryStatus.Delivering, data.ChannelID, data.Recipient, data.Sender);
        }
        
        public void UpdateDeliveryStatus(Guid deliveryId, DeliveryStatus deliveryStatus, string modifiedBy, bool isCopy, int languageID, string title, string content)
        {
            dalNotification.Context.UpdateDeliverDataStatus(deliveryId, (int)deliveryStatus, isCopy, languageID, title, content);
        }

        //public void InsertNotificationEvent(DTO.DedicatedServer dedicatedServer)
        //{
        //    const int companyId = 1;
        //    const string createdBy = "system";
        //    bool isExpired = dedicatedServer.ExpirationDate < DateTime.UtcNow;

        //    dalNotification.Context.InsertNotificationEvent(dedicatedServer.TypeId,
        //                                                        companyId,
        //                                                        dedicatedServer.UserId,
        //                                                        DateTime.UtcNow,
        //                                                        false,
        //                                                        isExpired,
        //                                                        dedicatedServer.OrderId,
        //                                                        dedicatedServer.ID,
        //                                                        DateTime.UtcNow,
        //                                                        createdBy,
        //                                                        dedicatedServer.ServerName,
        //                                                        dedicatedServer.ExpirationDate);
        //}

        public void DeleteInternalPaymentNotification(int InternalPaymentNotificationID)
        {
            dalNotification.Context.USP_DeleteInternalPaymentNotification(InternalPaymentNotificationID);
        }

        public void UnlockInternalPaymentNotification(int InternalPaymentNotificationID)
        {
            dalNotification.Context.USP_UnlockInternalPaymentNotification(InternalPaymentNotificationID);
        }

        public void SetSent_InternalPaymentNotification(int InternalPaymentNotificationID)
        {
            dalNotification.Context.USP_SetSent_InternalPaymentNotification(InternalPaymentNotificationID);
        }

    }
}
