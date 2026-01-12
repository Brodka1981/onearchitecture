using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Client.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity.SubConservation.Operations
{
    public class OPSendNotifyReprice : OperationBase<SendNotifyRepriceRequest,
                                                     SendNotifyRepriceResult,
                                                     NullWorkflowOperationValidator<SendNotifyRepriceRequest>
                                                    >
    {
        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return false; } }

        public readonly ISubConservationBL _bl;

        public OPSendNotifyReprice(ISubConservationBL bl, SendNotifyRepriceRequest setup) : base(setup)
        {
            string className = $"{nameof(OPSendNotifyReprice)}";

            if (bl == null)
                throw new WorkflowOperationException(
                   MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(new List<string>
                   {
                          className,
                          $"{nameof(ISubConservationBL)}"
                   }.ToArray())
                   );

            _bl = bl;

            if (setup == null)
                throw new WorkflowOperationException(
                  MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(new List<string>
                  {
                          className,
                          $"{nameof(SendNotifyRepriceRequest)}"
                  }.ToArray())
                  );
        }

        public override void Reverse() { }

        public override void Run()
        {
            Result = new SendNotifyRepriceResult()
            {
                Message = null,
                Severity = SeverityType.NONE,
                StepName = $"{nameof(OPSendNotifyReprice)}",
                StepOrder = this.StepNumber,
                NotifySended = null
            };

            if (string.IsNullOrWhiteSpace(Parameter.TemplateMail))
            {
                AddInformation(SeverityType.ERROR, $"{nameof(Parameter.TemplateMail)} do not provided");
                return;
            }

            if (string.IsNullOrWhiteSpace(Parameter.Language))
            {
                AddInformation(SeverityType.ERROR, $"{nameof(Parameter.Language)} do not provided");
                return;
            }

            if (Parameter.NotifyToSend == null || !Parameter.NotifyToSend.Any())
            {
                AddInformation(SeverityType.INFO, $"Nothing notify to send");
                return;
            }

            NotificationTypes notify;

            if (Parameter.TemplateMail.Equals(NotificationTypes.AutoRenewRepricing37.NotificationTypeCode))
                notify = NotificationTypes.AutoRenewRepricing37;
            else
            {
                AddInformation(SeverityType.ERROR, $"Unknow TemplateMail: {Parameter.TemplateMail}");
                return;
            }

            NotifyRepriceResult temp;
            string uniqueContextCode;
            List<Parameter> parameters = null;
            Result.NotifySended = new List<NotifyRepriceResult>();

            foreach (var currentOp in Parameter.NotifyToSend)
            {
                temp = new NotifyRepriceResult()
                {
                    Success = false,
                    ServiceId = currentOp.ServiceID,
                    ErrorMessage = null,
                };

                try
                {

                    uniqueContextCode = string.Format("{0}:{1}:{2:dd/MM/yyyy}", notify.NotificationTypeCode, currentOp.ServiceID, currentOp.ExpireService);

                    if (NotificationsCaller.IsNotificationSent(
                        ServiceTypes.Conservazione,           // ServiceTypes serviceType, 
                        notify,                               // NotificationTypes notificationType,
                        null,                                 // string orderId = null,
                        currentOp.ServiceID,                  // int? serviceId = null, 
                        null,                                 // string contractCode = null,
                        uniqueContextCode: uniqueContextCode  // string uniqueContextCode = null 
                        ))
                    {
                        AddInformation(SeverityType.WARNING, $"Notify {notify.NotificationTypeCode} is already sended for ServiceID {currentOp.ServiceID}");
                        continue;
                    }

                    parameters = new List<Parameter>()
                    {
                        new Parameter("DATASCADENZA" , currentOp.ExpireService.ToString("dd/MM/yyyy")),
                        new Parameter("DATAPROSSIMOTENTATIVO", currentOp.NextAttempRenew.ToString("dd/MM/yyyy")),
                        new Parameter("IMPORTOIVAINCLUSA", currentOp.TotalPriceWithTax),
                        new Parameter("IMPORTOIVAESCLUSA", currentOp.TotalPrice),
                        new Parameter("DURATA", currentOp.Duration),
                    };

                    switch (currentOp.Device)
                    {
                        case DeviceType.CreditCard:
                            parameters.Add(new Parameter("CARTADICREDITO", currentOp.DeviceDescription));
                            break;
                        case DeviceType.PayPal:
                            parameters.Add(new Parameter("PAYPAL", currentOp.DeviceDescription));
                            break;
                        default:
                            throw new Exception($"Invalid DeviceType: {currentOp.Device}");
                    }

                    NotificationsCaller.SendNotification(
                        serviceType: ServiceTypes.Conservazione,                //ServiceTypes serviceType, 
                        notificationType: notify,                               //NotificationTypes notificationType,
                        recipients: new List<Recipient>()                       //List<Recipient> recipients, 
                        {
                            new Recipient(currentOp.SendTo, AddressTypes.Mail)
                        },
                        parameters: parameters,                                 //List<Parameter> parameters,
                        languageIsoCode: Parameter.Language,                     //string languageIsoCode = null, 
                        additionalInfo: new AdditionalInfo()                    //AdditionalInfo additionalInfo = null, 
                        {
                            CustomerID = currentOp.CustomerID,
                            ServiceID = currentOp.ServiceID,
                            CompanyID = 1, // Aruba
                            UniqueContextCode = uniqueContextCode,
                            OrderID = string.Empty,
                            ContractCode = string.Empty,
                        },
                        customInfo: null,                                      //object customInfo = null, 
                        attachments: null                                      //List<Guid> attachments = null
                    );

                    temp.Success = true;

                }
                catch (Exception ex)
                {
                    temp.Success = false;
                    temp.ErrorMessage = $"Errors occurs when send notify {notify.NotificationTypeCode} for ServiceID: {temp.ServiceId} - Error: {ex.Message} - StackTrace: {ex.StackTrace}";
                }

                Result.NotifySended.Add(temp);
            }
        }

        private void AddInformation(SeverityType typeSeverity, params object[] par)
        {
            var appender = new System.Text.StringBuilder(Result.Message);

            foreach (object item in par)
                appender.AppendLine(item.ToString());

            if (typeSeverity > Result.Severity)
                Result.Severity = typeSeverity;

            Result.Message = appender.ToString();
        }
    }
}
