using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPSendMailForConnectivityAutoRenew : OperationBase<DTO.SendMailForConnectivityAutomaticRenewalRequest, bool, NullWorkflowOperationValidator<DTO.SendMailForConnectivityAutomaticRenewalRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSendMailForConnectivityAutoRenew(DTO.SendMailForConnectivityAutomaticRenewalRequest parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var technorailReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

            ReadModel.FiberService fiberService = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);
            if (fiberService == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_AUTORENEW_FIBERNOTEXISTS.AddPar(Parameter.ServiceId));
            }

            var customer = technorailReadModelInterface.GetAnagraficaByLoginId(fiberService.LoginID);
            if (customer == null || string.IsNullOrEmpty(customer.Email))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_AUTORENEW_USERNOTEXISTS.AddPar(fiberService.LoginID));
            }

            var recipients = new List<NTF.Recipient>()
            {
                new NTF.Recipient(customer.Email, NTF.AddressTypes.Mail)
            };

            string deviceType = null;

            switch (Parameter.DeviceType)
            {
                case DTO.Enums.DeviceType.CreditCard:
                    deviceType = "CC";
                    break;
                case DTO.Enums.DeviceType.PayPal:
                    deviceType = "PP";
                    break;
                case DTO.Enums.DeviceType.Sdd:
                    deviceType = "SDD";
                    break;
                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_AUTORENEW_PAYMENTNOTSUPPORTED.AddPar(Parameter.DeviceType.ToString()));

            }

            var parameters = new List<NTF.Parameter>() {
                new NTF.Parameter("SERVIZIO", fiberService.FiberServiceTypeDescription),
                new NTF.Parameter("INDIRIZZO", fiberService.ActivationAddress),
                new NTF.Parameter("METODO_PAGAMENTO", deviceType),
                new NTF.Parameter("NEW_MANDATO", Parameter.DeviceType == DTO.Enums.DeviceType.Sdd && Parameter.IsNewMandate ? "TRUE" : "FALSE"),
                new NTF.Parameter("ID_MANDATO", Parameter.MandateId.HasValue ? Parameter.MandateId.ToString(): "")
            };


            NTF.NotificationsCaller.SendNotification(
                serviceType: NTF.ServiceTypes.Fibra,
                notificationType: (NTF.NotificationTypes)Parameter.NotificationType,
                recipients: recipients,
                parameters: parameters,
                languageIsoCode: "it");
        }

        public override void Reverse()
        {
        }
    }
}