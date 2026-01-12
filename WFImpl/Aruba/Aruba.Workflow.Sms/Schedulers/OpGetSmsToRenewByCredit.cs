using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.WsAdminService;
using RS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class OpGetSmsToRenewByCredit : OperationBase<SmsRenew, GetSmsServicesToRenew, NullWorkflowOperationValidator<SmsRenew>>
    {
        private const string NotificationUniqueContextTemplate = "UsernameMobyt:{0},Order:{1}";

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private const int _serviziAddebitiAutomaticiConfigId = (int)ServiziAddebitiAutomaticiConfig.Office365;
        private TECHNO_SERV_ReadModelInterface _technorailReadModelInterface;
        private TECHNO_CUST_ReadModelInterface _technorailCustReadModelInterface;
        private CUST_ReadModelInterface _custReadModelInterface;
        private NOTF_ReadModelInterface _notificationReadModel;

        public OpGetSmsToRenewByCredit(SmsRenew parameter) : base(parameter)
        {
            
        }

        public override void Run()
        {
            this.Result = new GetSmsServicesToRenew();

            this._technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            this._technorailCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            this._custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            this._notificationReadModel = new NOTF_ReadModelInterface(UserContext);

            var smsNextAutorenewAlertPercentage =
                ConfigurationManager.AppSettings["SmsNextAutorenewAlertPercentage"].ToDouble(def: 10.0d) / 100.0d;
            var autoRenewEnabledServices = this._technorailReadModelInterface.GetSmsAutoRenewByCredit();
            this.Result.SmsServiceGetSmsAutoRenewByCreditList.AddRange(autoRenewEnabledServices.Select(s => s.UsernameMobyt).ToList());
            autoRenewEnabledServices = GetValidServices(autoRenewEnabledServices);

            ISmsRestConnection adminClient = ServiceManager.GetTrendooRestClient();

            foreach (var smsService in autoRenewEnabledServices)
            {
                try
                {
                    if (!smsService.IDSubaccount.HasValue)
                    {
                        throw new Exception($"Il servizio {smsService.UsernameMobyt} non ha un IDSubaccount su Trendoo.");
                    }
                    var credit = adminClient.GetSubaccountCredits(new Subaccount() { Login = smsService.UsernameMobyt, IdSubaccount = smsService.IDSubaccount.Value })
                        .Where(x => x.CreditType == CreditType.ALTA)
                        .Max(creditInfo => creditInfo.Count);

                    if (credit < smsService.AutoRenewLimit)
                    {
                        this.Result.SmsServicesToRenew.Add(smsService);
                    }

                    if (credit <= (smsService.AutoRenewLimit + (smsService.AutoRenewLimit * smsNextAutorenewAlertPercentage)) &&
                        credit >= smsService.AutoRenewLimit)
                    {
                        TrySendSmsServiceAboutToExpireNotificationAsync(smsService);
                    }
                }
                catch (Exception ex)
                {
                    this.Result.RenewItemErrors.Add(
                        new RM.TECHNORAIL.Services.ServiceRenewItemMessage
                        {
                            ServiceID = smsService.ServiceID,
                            Message = ex.Message
                        });
                }
                
                
            }            
        }

        private List<SmsAutoRenewService> GetValidServices(List<SmsAutoRenewService> services)
        {
            List<SmsAutoRenewService> validServices = GetNotBlacklistedServices(services);
            List<SmsAutoRenewService> ret = new List<SmsAutoRenewService>();
            foreach (SmsAutoRenewService s in validServices)
            {
                try
                {
                    var existingRenewalOrderId = _technorailReadModelInterface.GetServiceRenewNotPaid(s.ServiceID, "SmsMobyt", (int)ServiceType.SMS);
                    if (!(existingRenewalOrderId > 0 && _technorailReadModelInterface.IsAutomaticRenewalOrder(existingRenewalOrderId)))
                        ret.Add(s);
                    else
                    {
                        this.Result.smsExcludedSmsServicesToRenew.Add(new ExcludedSmsServicesToRenew(s.UsernameMobyt, "Blacklist_UnpaidOrder"));
                        continue;
                    }
                }
                catch (Exception ex)
                {
                    this.Result.RenewItemErrors.Add(
                        new RM.TECHNORAIL.Services.ServiceRenewItemMessage
                        {
                            ServiceID = s.ServiceID,
                            Message = ex.Message
                        });
                }

            }
            return ret;
            //return GetNotBlacklistedServices(services)
            //    .Where(s =>
            //    {
            //        var existingRenewalOrderId = _technorailReadModelInterface.GetServiceRenewNotPaid(s.ServiceID, "SmsMobyt", (int)ServiceType.SMS);
            //        return !(existingRenewalOrderId > 0 && _technorailReadModelInterface.IsAutomaticRenewalOrder(existingRenewalOrderId));
            //    })
            //    .ToList();
        }

        private List<SmsAutoRenewService> GetNotBlacklistedServices(List<SmsAutoRenewService> services)
        {

            // 30/03/2023 - Emanuele Schiavi
            //reworked to espose the reason of exclusion
            List<SmsAutoRenewService> ret = new List <SmsAutoRenewService>();

            foreach(SmsAutoRenewService s in services)
            {
                try
                {
                    var customerData = this._custReadModelInterface.GetCustomer(s.Login, s.IDAnagrafica.ToString());

                    //Check for registered customer that has some registration data in blacklist
                    var checkMailResult = this._custReadModelInterface.GetBlacklistCheckItem(customerData.ContactData.Email, (int)DTO.Blacklist.BlacklistItemTypes.EMail);
                    var isMailOk = checkMailResult.Allowed;
                    if (!isMailOk)
                    {
                        this.Result.smsExcludedSmsServicesToRenew.Add(new ExcludedSmsServicesToRenew(s.UsernameMobyt, "Blacklist_Email:" + customerData.ContactData.Email));
                        continue;
                    }

                    var domain = customerData.ContactData.Email.Split('@')[1];
                    var checkDomainResult = this._custReadModelInterface.GetBlacklistCheckItem(domain, (int)DTO.Blacklist.BlacklistItemTypes.Domain);
                    var isDomainOk = checkDomainResult.Allowed;
                    if (!isDomainOk)
                    {
                        this.Result.smsExcludedSmsServicesToRenew.Add(new ExcludedSmsServicesToRenew(s.UsernameMobyt, "Blacklist_domain:" + domain));
                        continue;
                    }

                    var isPhoneNumberOk = CheckBlackListPhoneNumber(customerData.CustomerCode, customerData.ContactData.PhoneNumber);
                    if (!isPhoneNumberOk)
                    {
                        this.Result.smsExcludedSmsServicesToRenew.Add(new ExcludedSmsServicesToRenew(s.UsernameMobyt, "Blacklist_PhoneNumber:" + customerData.ContactData.PhoneNumber.ToString()));
                        continue;
                    }

                    var isMobilePhoneNumberOk = CheckBlackListPhoneNumber(customerData.CustomerCode, customerData.ContactData.MobilePhoneNumber);
                    if (!isMobilePhoneNumberOk)
                    {
                        this.Result.smsExcludedSmsServicesToRenew.Add(new ExcludedSmsServicesToRenew(s.UsernameMobyt, "Blacklist_MobilePhoneNumber:" + customerData.ContactData.MobilePhoneNumber.ToString()));
                        continue;
                    }

                    var isFaxNumberOk = CheckBlackListPhoneNumber(customerData.CustomerCode, customerData.ContactData.FaxNumber);
                    if (!isFaxNumberOk)
                    {
                        this.Result.smsExcludedSmsServicesToRenew.Add(new ExcludedSmsServicesToRenew(s.UsernameMobyt, "Blacklist_FaxNumber:" + customerData.ContactData.FaxNumber.ToString()));
                        continue;
                    }

                    var isAllowedOnTechnorail = this._technorailCustReadModelInterface.IsAllowed(s.Login);
                    if (!isAllowedOnTechnorail)
                    {
                        this.Result.smsExcludedSmsServicesToRenew.Add(new ExcludedSmsServicesToRenew(s.UsernameMobyt, "Blacklist_IsAllowed:" + s.Login));
                        continue;
                    }

                    if (isMailOk && isDomainOk && isPhoneNumberOk && isMobilePhoneNumberOk && isFaxNumberOk && isAllowedOnTechnorail)
                        ret.Add(s);
                }
                catch (Exception ex)
                {
                    this.Result.RenewItemErrors.Add(
                        new RM.TECHNORAIL.Services.ServiceRenewItemMessage
                        {
                            ServiceID = s.ServiceID,
                            Message = ex.Message
                        });
                }

            }
            return ret;

            //return services.Where(service =>
            //{
            //    var customerData = this._custReadModelInterface.GetCustomer(service.Login, service.IDAnagrafica.ToString());

            //    //Check for registered customer that has some registration data in blacklist
            //    var checkMailResult = this._custReadModelInterface.GetBlacklistCheckItem(customerData.ContactData.Email, (int)DTO.Blacklist.BlacklistItemTypes.EMail);
            //    var isMailOk = checkMailResult.Allowed;

            //    var domain = customerData.ContactData.Email.Split('@')[1];
            //    var checkDomainResult = this._custReadModelInterface.GetBlacklistCheckItem(domain, (int)DTO.Blacklist.BlacklistItemTypes.Domain);
            //    var isDomainOk = checkDomainResult.Allowed;

            //    var isPhoneNumberOk = CheckBlackListPhoneNumber(customerData.CustomerCode, customerData.ContactData.PhoneNumber);
            //    var isMobilePhoneNumberOk = CheckBlackListPhoneNumber(customerData.CustomerCode, customerData.ContactData.MobilePhoneNumber);
            //    var isFaxNumberOk = CheckBlackListPhoneNumber(customerData.CustomerCode, customerData.ContactData.FaxNumber);

            //    var isAllowedOnTechnorail = this._technorailCustReadModelInterface.IsAllowed(service.Login);

            //    return isMailOk && isDomainOk && isPhoneNumberOk && isMobilePhoneNumberOk && isFaxNumberOk && isAllowedOnTechnorail;
            //}).ToList();
        }

        private bool CheckBlackListPhoneNumber(string customerCode, RM.PhoneNumber phoneNumber)
        {
            if (phoneNumber != null)
            {
                string formattedPhoneNumber = string.Format("{0} {1}", phoneNumber.Prefix, phoneNumber.Number);
                var checkResult = this._custReadModelInterface.GetBlacklistCheckItem(formattedPhoneNumber, (int)DTO.Blacklist.BlacklistItemTypes.PhoneNumber);

                return checkResult.Allowed;
            }

            return true;
        }

        private void TrySendSmsServiceAboutToExpireNotificationAsync(SmsAutoRenewService serviceAboutToExpire)
        {
            try
            {
                var notificationReadModel = new NOTF_ReadModelInterface(UserContext);

                var uniqueContextCode = ComputeUniqueContextCode(serviceAboutToExpire);
                if (IsNotificationAlreadySentForOrder(uniqueContextCode))
                    return;

                var usernameSms = serviceAboutToExpire.UsernameMobyt;
                var anag = this._custReadModelInterface.GetAnagraficaByIDAnagrafica(serviceAboutToExpire.IDAnagrafica);
                var recipient = anag.Email;

                var postNotificationEvent = new DTO.PostNotificationEvent();
                postNotificationEvent.CompanyCode = "ARUBA";
                postNotificationEvent.BrandCode = "Aruba";
                postNotificationEvent.Username = UserContext.UserName;
                postNotificationEvent.LanguageID = 1;
                //Built Notification DTO
                postNotificationEvent.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
                {
                    new DTO.PostNotificationEventParameter() {Name = "USERNAMEMOBYT", Value = usernameSms},
                };

                var deliveryData = new List<DTO.PostDeliveryData>();
                deliveryData.Add(new DTO.PostDeliveryData() { ID = Guid.NewGuid(), Recipient = recipient, ChannelID = (int)DTO.Enums.DeliveryChannel.Mail });
                postNotificationEvent.NotificationTypeID = (int)DTO.Enums.NotificationType.SMS_Recharge_Reminder;
                postNotificationEvent.DeliveryData = deliveryData;
                postNotificationEvent.UniqueContextCode = uniqueContextCode;

                base.ExecuteWorkflowAsync<DTO.PostNotificationEvent>(
                    workflowClassAssembly: "Aruba.Workflow.ArubaWF",
                    workflowClassName: "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent",
                    par: postNotificationEvent);
            }
            catch { }
        }

        private bool IsNotificationAlreadySentForOrder(string uniqueContextCode)
        {
            var notifications = this._notificationReadModel.GetNotificationEvents(
                (int)DTO.Enums.NotificationType.SMS_Recharge_Reminder, null, null, null, false, false, null, null, null, null, null, uniqueContextCode);

            if (notifications.TotRec != 0)
                return true;

            return false;
        }

        private string ComputeUniqueContextCode(SmsAutoRenewService service)
        {
            return String.Format(NotificationUniqueContextTemplate, service.UsernameMobyt, service.IDOrdine.ToString());
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
