using Aruba.Business.DTO;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.WebApi.Client.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class OpSendRenewRemainder : OperationBase<RenewRemainderSetup,
                                                      List<RenewRemainderResult>,
                                                      NullWorkflowOperationValidator<RenewRemainderSetup>>
    {
        private readonly ISubConservationBL _bl;

        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return false; } }

        public OpSendRenewRemainder(ISubConservationBL bl, RenewRemainderSetup parameter) : base(parameter)
        {
            if (bl == null)
                throw new ArgumentNullException("ISubConservationBL");

            _bl = bl;
        }

        public override void Reverse() { }

        public override void Run()
        {
            if (Parameter == null
            || Parameter.RenewRemainders == null
            || !Parameter.RenewRemainders.Any()
            )
                return;

            var listResult = new List<RenewRemainderResult>();
            var serviceType = ServiceTypes.Conservazione;

            RenewRemainderResult temp;
            NotificationTypes notificationType;
            List<Recipient> recipients;
            List<Parameter> parameters;
            AdditionalInfo additionalInfo;
            ISendRemainder remainder;

            foreach (var currentOp in Parameter.RenewRemainders)
            {
                temp = new RenewRemainderResult()
                {
                    AnagraficId = currentOp.AnagraficId,
                    Interval = currentOp.Interval,
                    IsExpired = currentOp.IsExpired,
                    OrderId = currentOp.OrderId,
                    ServiceId = currentOp.ServiceId,
                    Success = false,
                    ErrorMessage = null,
                };

                try
                {
                    remainder = new SubConservationRenewRemainder(currentOp, _bl, Parameter.PerformPec);
                    if (remainder == null)
                        throw new Exception("Error on create SubConservationRenewRemainder");

                    notificationType = remainder.GetNotificationType();
                    if (notificationType == null)
                        throw new Exception("notificationType not found");

                    recipients = remainder.GetRecipient();
                    if (recipients == null || !recipients.Any())
                        throw new Exception("No recipients");

                    parameters = remainder.GetParameters();
                    if (parameters == null || !parameters.Any())
                        throw new Exception("No parameters");

                    additionalInfo = remainder.GetAdditionalInfo();
                    if (additionalInfo == null)
                        throw new Exception("No additionalInfo");

                    //Send notification
                    NotificationsCaller.SendNotification(
                        serviceType: serviceType,
                        notificationType: notificationType,
                        recipients: recipients,
                        parameters: parameters,
                        additionalInfo: additionalInfo
                        );

                    temp.Success = true;

                }
                catch (Exception ex)
                {
                    temp.ErrorMessage = string.Format(
                        "Errors occurs when sending remainder services: {0} - Error: {1} - StackTrace: {2}"
                        , temp.ServiceId
                        , ex.Message
                        , ex.StackTrace);

                }


                listResult.Add(temp);
            }

            Result = new List<RenewRemainderResult>(listResult);

        }
    }
}
