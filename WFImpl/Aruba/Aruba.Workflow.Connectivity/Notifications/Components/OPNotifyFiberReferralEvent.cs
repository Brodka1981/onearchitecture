using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Common.ServiceOrder;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyFiberReferralEvent : OperationBase<DTO.FiberReferralEventNotification, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.FiberReferralEventNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyFiberReferralEvent(DTO.FiberReferralEventNotification parameter) : base(parameter) { }

        private CUST_ReadModelInterface custReadModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;

        private ReadModel.FiberServiceReferral referral;
        private ReadModel.FiberService referringService;

        public override void Run()
        {
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            var notificationHelper = new NotificationHelper(custReadModelInterface);
            try
            {
                referral = deliveryReadModelInterface.GetFiberServiceReferrals(referredServiceId: Parameter.ReferredServiceId).Single();
                referringService = deliveryReadModelInterface.GetFiberService(referral.ReferrerServiceId);

                if (referringService.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Deactivated)
                {
                    notificationHelper.SendCustomerNotification(referringService, orderId: null, notification: GetNotificationData());
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_NOTIFICATIONFAILURE, ex);
            }
        }

        private FiberCustomerNotification GetNotificationData()
        {
            ReadModel.Anagrafica referringCustomer = custReadModelInterface.GetAnagraficaByIDAnagrafica(referringService.CustomerID);

            return new FiberCustomerNotification
            {
                Type = NTF.NotificationTypes.Porta_un_amico,
                Parameters = new List<NTF.Parameter>
                {
                    new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                    new NTF.Parameter("COGNOME", referringCustomer.CognomeRs),
                    new NTF.Parameter("LOGIN", referringService.Login),
                    new NTF.Parameter("NOME", referringCustomer.Nome),
                    new NTF.Parameter("PORTA_UN_AMICO_CODE", referral.ReferrerReferralCode),
                    new NTF.Parameter("PORTA_UN_AMICO_IMPORTO", GetFormattedRewardAmount())
                },
                SendEmailToCustomer = true,
                SendSmsToCustomer = false,
                SendSmsToContactPerson = false,
                SendOnce = true,
                ContextCode = $"ReferralId_{referral.ReferralId}"
            };
        }

        private string GetFormattedRewardAmount()
        {
            var catalogResolver = new CatalogResolver(new COMM_ReadModelInterface(UserContext));
            List<ReadModel.FiberServiceDiscountType> discountTypes = deliveryReadModelInterface.GetFiberServiceDiscountTypes();

            var referralDiscount = ServiceOrderReferralDiscount.Get(catalogResolver, discountTypes, referringService, referral);
            if (referralDiscount == null) return string.Empty;

            ReadModel.FiberServiceBillingRate billingRate = deliveryReadModelInterface.GetFiberServiceBillingRates(referringService.ServiceID).Single();
            decimal rewardAmount = referralDiscount.DefinedAmount * (1 + billingRate.OrderVatRate);

            return billingRate.OrderVatRate == 0.22m // the default reward amount with 22% of VAT is actually 15,01, but we want it to be displayed as 15
                ? Math.Round(rewardAmount, 0).ToString("C0", CultureInfo.GetCultureInfo("it-IT")) // so let's do this little hack
                : Math.Round(rewardAmount, 2).ToString("C2", CultureInfo.GetCultureInfo("it-IT"));
        }

        public override void Reverse()
        {
        }
    }
}