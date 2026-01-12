using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;
using Aruba.Technorail.DAL;
using Aruba.Workflow.ArubaWF.WFNotification;
using System.Configuration;
using System.Text.RegularExpressions;

namespace Aruba.Workflow.Sms
{
    public class OPSmsSendInternalPaymentNotification : OperationBase<DTO.WFSmsSendInternalPaymentNotification_Request, RM.WFSmsSendInternalPaymentNotification_Response, NullWorkflowOperationValidator<DTO.WFSmsSendInternalPaymentNotification_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPSmsSendInternalPaymentNotification(DTO.WFSmsSendInternalPaymentNotification_Request parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                //var maxAttemps = Parameter.MaxAttemps ?? 0;

                var EmailsInternalPaymentNotification = ConfigurationManager.AppSettings["EmailsInternalPaymentNotification"];
                if (String.IsNullOrWhiteSpace(EmailsInternalPaymentNotification))
                {
                    throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_INTERNAL_PAYMENT_NOTIFICATION_FAILURE, "parameter EmailInternalPaymentNotification not in config");
                }


                var technoServ = new TECHNO_SERV_ReadModelInterface(UserContext);
                var notf_RM = new NOTF_ReadModelInterface(UserContext);
                var notf_M = new NOTF_ModelInterface(UserContext);
                var result = new RM.WFSmsSendInternalPaymentNotification_Response();

                //var internalNotifications = notf_RM.GetInternalPaymentNotifications();
                var finalSuccess = true;
                string finalErrorMsg = null;

                var internalNotification = notf_RM.Pick_Next_InternalPaymentNotifications();
                while (internalNotification!=null)
                {
                    var notificationSmsSuccess = false;
                    var notificationSmsErrorMessage = "";
                    var IdOrdine = 0;
                    decimal price = 0;

                    try
                    {
                        if (internalNotification.PaymentID == 0)
                        {
                            throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_INTERNAL_PAYMENT_NOTIFICATION_FAILURE, "PaymentID is 0");
                        }

                        var order = technoServ.GetOrderInfoFromIdPagamento(internalNotification.PaymentID);
                        IdOrdine = order.IDOrdine;
                        price = order.Costo ?? 0;

                        if (order.Annullato == null)
                        {
                            throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_INTERNAL_PAYMENT_NOTIFICATION_FAILURE, "Annullato is null");

                        }
                        if (order.Annullato ?? false)
                        {
                            notificationSmsErrorMessage = "Email not sent because order is annulled.";
                            notificationSmsSuccess = false;
                        }
                        else
                        {
                            var postNotificationEvent = new DTO.PostNotificationEvent();
                            postNotificationEvent.CompanyCode = "ARUBA";
                            postNotificationEvent.BrandCode = "Aruba";
                            postNotificationEvent.Username = UserContext.UserName;
                            postNotificationEvent.LanguageID = 1;
                            postNotificationEvent.OrderID = IdOrdine;
                            //Built Notification DTO
                            postNotificationEvent.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
                                    {
                                        new DTO.PostNotificationEventParameter() {Name = "PRICE", Value = decimal.Round(price,2).ToString()},
                                        new DTO.PostNotificationEventParameter() {Name = "ORDERID", Value = IdOrdine.ToString()},
                                    };
                            sendMails(EmailsInternalPaymentNotification.Split(';').ToList(), postNotificationEvent);

                            notificationSmsErrorMessage = "";
                            notificationSmsSuccess = true;
                        }
                        //delete last
                        notf_M.SetSent_InternalPaymentNotification(internalNotification.InternalPaymentNotificationID);
                    }
                    catch (WorkflowOperationException wex)
                    {
                        notificationSmsErrorMessage = wex.ToString();
                        notificationSmsSuccess = false;
                    }
                    catch (Exception e)
                    {
                        notificationSmsErrorMessage = e.ToString();
                        notificationSmsSuccess = false;
                    }

                    if (!notificationSmsSuccess)
                    {
                        if (!string.IsNullOrEmpty(finalErrorMsg))
                            finalErrorMsg += ", " + Environment.NewLine;
                        finalErrorMsg += string.Format("InternalPaymentNotificationID-PaymentID: {0} - {1}, Error: {2}", internalNotification.InternalPaymentNotificationID, internalNotification.PaymentID, notificationSmsErrorMessage);
                        //if one error unlock current
                        notf_M.UnlockInternalPaymentNotification(internalNotification.InternalPaymentNotificationID);
                    }

                    finalSuccess = finalSuccess && notificationSmsSuccess;

                    result.ProfileProcessed.Add(new RM.WFSmsSendInternalPaymentNotification_Response.WFSmsSendInternalPaymentNotification_Response_ProfilesProcessed()
                    {
                        InternalPaymentNotificationID = internalNotification.InternalPaymentNotificationID,
                        PaymentID=internalNotification.PaymentID,
                        OrderID = IdOrdine,
                        Error = notificationSmsErrorMessage,
                        Success = notificationSmsSuccess
                    });
                    //get new internalNotification
                    internalNotification = notf_RM.Pick_Next_InternalPaymentNotifications();
                }

                Result = result;

                if (!finalSuccess)
                {
                    throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_INTERNAL_PAYMENT_NOTIFICATION_FAILURE, finalErrorMsg);
                }
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_INTERNAL_PAYMENT_NOTIFICATION_FAILURE)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {

        }


        private void sendMails(List<string> emails, DTO.PostNotificationEvent postNotificationEvent)
        {
            var notificationType= DTO.Enums.NotificationType.Internal_Payment_Notification;
            string wF_Assembly = "Aruba.Workflow.ArubaWF";
            string wF_Class = "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent";

            var deliveryData = new List<DTO.PostDeliveryData>();
            foreach (var email in emails)
            {
                deliveryData.Add(new DTO.PostDeliveryData() { ID = Guid.NewGuid(), Recipient = email, ChannelID = 1 });
            }
            postNotificationEvent.NotificationTypeID = (int)notificationType;
            postNotificationEvent.DeliveryData = deliveryData;
            base.ExecuteWorkflowAsync<DTO.PostNotificationEvent>(wF_Assembly, wF_Class, postNotificationEvent);

        }

    }
}
