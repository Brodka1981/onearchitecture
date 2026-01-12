using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Sms
{
    public class OPSendMailForOrderSms : OperationBase<DTO.SendMailForSmsOrderInfo, DTO.PostNotificationEvent, NullWorkflowOperationValidator<DTO.SendMailForSmsOrderInfo>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSendMailForOrderSms(DTO.SendMailForSmsOrderInfo parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                decimal vatValue = Convert.ToDecimal(ConfigurationManager.AppSettings["Sms.SaveOrder.VatRate"]);
                decimal priceWithVat = Math.Round(Parameter.Price * (1 + (vatValue / 100)), 2, MidpointRounding.AwayFromZero);

                //decimal priceWithVat = (Parameter.Price * (vatValue / 100)) + Parameter.Price;
                //priceWithVat = Math.Round(priceWithVat * 100, 2, MidpointRounding.AwayFromZero) / 100;


                bool isRecharge = Parameter.SmsProfileId.HasValue;
                bool isRetailer = false;

                var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
                var technorailDal = new ArubaTechnorailDAL();

                var customerData = custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(Parameter.CustomerId);
                if (customerData == null || customerData.Anagrafica == null)
                {
                    throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_SAVEORDER_SENDMAIL_GETCUSTOMERDATA_FAILED.AddPar(Parameter.CustomerId));
                }
                string customerLanguage = customerData.DatiAggiuntivi != null ? customerData.DatiAggiuntivi.CommLanguage : string.Empty;

                var eventParameters = new List<DTO.PostNotificationEventParameter>()
                {
                    new DTO.PostNotificationEventParameter { Name = "IDORDINE", Value = Parameter.OrderId.ToString() },
                    new DTO.PostNotificationEventParameter { Name = "TIPOPACCHETTO", Value = Parameter.SmsQuantity.ToString() },
                    new DTO.PostNotificationEventParameter { Name = "IMPORTOTOTALECONIVA", Value = priceWithVat.ToString("N") },
                    new DTO.PostNotificationEventParameter { Name = "DATAORDINE", Value = DateTime.Now.ToString("dd/MM/yyyy") },
                };

                if (isRecharge)
                {
                    var profileInfo = technorailDal.ArubaTechnorailContext.USP_SmsCart_GetProfileInfo(Parameter.SmsProfileId).Single();
                    isRetailer = profileInfo.FlagRivenditore;

                    eventParameters.Add(new DTO.PostNotificationEventParameter { Name = "USERNAMEMOBYT", Value = profileInfo.UsernameMobyt });
                    // eventParameters.Add(new DTO.PostNotificationEventParameter { Name = "PASSWORDMOBYT", Value = "" });

                    //if (isRetailer)
                    //{
                    //    eventParameters.Add(new DTO.PostNotificationEventParameter { Name = "DOMAINNAME", Value = profileInfo.NomeDominio });
                    //}
                }

                int notificationTypeId = GetNotificationTypeIdConfigKey(isRecharge, isRetailer);
                int notificationLanguageId = custReadModelInterface.GetLanguageIdByNotificationTypeId(customerLanguage, notificationTypeId);
                var notificationEvent = new DTO.PostNotificationEvent
                {
                    BrandCode = Parameter.BrandCode,
                    CompanyCode = Parameter.CompanyCode,
                    NotificationTypeID = notificationTypeId,
                    Username = Parameter.Login,
                    LanguageID = notificationLanguageId,
                    OrderID = Parameter.OrderId,
                    UserID = Parameter.CustomerId,
                    NotificationEventParameters = eventParameters,
                    DeliveryData = new List<DTO.PostDeliveryData>()
                    {
                        new DTO.PostDeliveryData
                        {
                            ChannelID = 1,
                            Recipient = customerData.Anagrafica.Email,
                            ID = Guid.NewGuid()
                        }
                    }
                };

                Result = notificationEvent;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_SAVEORDER_SENDMAIL_FAILED, e);
            }
        }

        public override void Reverse()
        {

        }

        int GetNotificationTypeIdConfigKey(bool isRecharge, bool isRetailer)
        {
            if (!isRecharge)
            {
               return (int)NotificationType.SMS_Order_Saved_New_Profile_Client;
            }
            else
            {
               return isRetailer
                    ? (int)NotificationType.SMS_Order_Saved_Recharge_Retailer
                    : (int)NotificationType.SMS_Order_Saved_Recharge_Client;
            }
        }
    }
}