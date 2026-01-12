using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Esecurity;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.SubConservation.Operations;
using Aruba.Workflow.Services.Payment;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace Aruba.Workflow.ESecurity.SubConservation
{
    public class WFAutoRenewRepricingReminder : WorkflowBase<AutoRenewRepricingReminderSetup,
                                                             AutoRenewRepricingReminderResult,
                                                             Validator.WFAutoRenewRepricingReminder
                                                            >
    {
        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        private CbaServiceHelper cbaHelper;

        public WFAutoRenewRepricingReminder(MessageBrokerRequest message) : base(message)
        {
            if (Parameter == null)
                throw new WorkflowOperationException(
                   MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar(new List<string>
                   {
                          $"{nameof(WFAutoRenewRepricingReminder)}",
                          $"{nameof(AutoRenewRepricingReminderSetup)}"
                   }.ToArray())
                   );

            var bl = new SubConservationBL(userContext: UserContext);
            cbaHelper = new CbaServiceHelper();

            this.Steps.Add(new OPGetProductRenewSalesOffersRepriced(bl, new RenewSalesOffersRepricedRequest()));
            this.Steps.Add(new OPGetServiceToNotifyReprice(bl, cbaHelper, new ServiceToNotifyRepriceRequest()));
            this.Steps.Add(new OPSendNotifyReprice(bl, new SendNotifyRepriceRequest()));

        }

        public override void ExecuteNextWorkflowAsync()
        {
            if (cbaHelper != null)
            {
                cbaHelper.Dispose();
                cbaHelper = null;
            }
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>();
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPGetProductRenewSalesOffersRepriced)
            {
                var op = GetStepOperation<OPGetProductRenewSalesOffersRepriced>();
                if (op != null)
                    op.Parameter.RepriceDate = Parameter.RepriceDate;
            }
            else if (operation is OPGetServiceToNotifyReprice)
            {
                var retrieveService = GetStepOperation<OPGetProductRenewSalesOffersRepriced>();
                if (retrieveService != null)
                {
                    var currentStep = operation as OPGetServiceToNotifyReprice;
                    currentStep.Parameter.DayReminder = Parameter.DayReminder * -1;
                    currentStep.Parameter.ServiceStatues = new List<int>(Parameter.ServiceStatues);

                    if (retrieveService.Result != null
                       && retrieveService.Result.ProductsInReprice != null
                       && retrieveService.Result.ProductsInReprice.Any()
                       )
                        currentStep.Parameter.ProductsInReprice = new List<ProductInReprice>(retrieveService.Result.ProductsInReprice);

                }
            }
            else if (operation is OPSendNotifyReprice)
            {
                var retrieveService = GetStepOperation<OPGetServiceToNotifyReprice>();
                if (retrieveService != null)
                {
                    var currentStep = operation as OPSendNotifyReprice;
                    currentStep.Parameter.Language = Parameter.Language;
                    currentStep.Parameter.TemplateMail = Parameter.TemplateMail;

                    if (retrieveService.Result != null
                    && retrieveService.Result.NotifyToSend != null
                    && retrieveService.Result.NotifyToSend.Any()
                    )
                        currentStep.Parameter.NotifyToSend = new List<ServiceToNotifyReprice>(retrieveService.Result.NotifyToSend);
                }
            }
        }


        public override AutoRenewRepricingReminderResult GetResult()
        {
            var builder = new StringBuilder("----- START ------");
            builder.AppendLine();

            var result = new AutoRenewRepricingReminderResult()
            {
                Message = null,
                Severity = SeverityType.NONE,
                StepName = $"{nameof(WFAutoRenewRepricingReminder)}",
                StepOrder = default(int),
            };

            builder.AppendLine($"----------- {nameof(OPGetProductRenewSalesOffersRepriced)}");
            var getProduct = GetStepOperation<OPGetProductRenewSalesOffersRepriced>();
            if (getProduct == null || getProduct.Result == null)
            {
                result.Severity = SeverityType.ERROR;
                builder.AppendLine("result is null");
            }
            else
            {
                result.Severity = getProduct.Result.Severity;

                builder.AppendLine($"Severity: {getProduct.Result.Severity}");
                builder.AppendLine($"Message: {getProduct.Result.Message}");

                if (getProduct.Result.ProductsInReprice != null)
                    getProduct.Result.ProductsInReprice.ForEach(p =>
                    {
                        builder.AppendLine($"ProductCode: {p.ProductCode} - DateReprice: {p.DateReprice.ToShortDateString()} - ActualPrice: {p.ActualPrice} - FuturePrice: {p.FuturePrice}");

                    });
            }
            builder.AppendLine($"----------- {nameof(OPGetServiceToNotifyReprice)}");
            var getService = GetStepOperation<OPGetServiceToNotifyReprice>();
            if (getService == null || getService.Result == null)
            {
                result.Severity = SeverityType.ERROR;
                builder.AppendLine("result is null");
            }
            else
            {
                if (getService.Result.Severity > result.Severity)
                    result.Severity = getService.Result.Severity;

                builder.AppendLine($"Severity: {getService.Result.Severity}");
                builder.AppendLine($"Message: {getService.Result.Message}");

                if (getService.Result.NotifyToSend != null)
                    getService.Result.NotifyToSend.ForEach(n =>
                    {
                        builder.AppendLine($"ServiceID: {n.ServiceID} - AutomaticRenewServiceID: {n.AutomaticRenewServiceID} - Device: {n.Device} - ExpireService: {n.ExpireService} - NextAttempRenew: {n.NextAttempRenew}");

                    });
            }
            builder.AppendLine($"----------- {nameof(OPSendNotifyReprice)}");
            var sendNotify = GetStepOperation<OPSendNotifyReprice>();
            if (sendNotify == null || sendNotify.Result == null)
            {
                result.Severity = SeverityType.ERROR;
                builder.AppendLine("result is null");
            }
            else
            {
                if (sendNotify.Result.Severity > result.Severity)
                    result.Severity = sendNotify.Result.Severity;
                builder.AppendLine($"Severity: {sendNotify.Result.Severity}");
                builder.AppendLine($"Message: {sendNotify.Result.Message}");

                if (sendNotify.Result.NotifySended != null)
                    sendNotify.Result.NotifySended.ForEach(m =>
                    {
                        builder.AppendLine($"ServiceID: {m.ServiceId} - Success: {m.Success} - ErrorMessage: {m.ErrorMessage}");

                    });
            }

            builder.AppendLine("----- END ------");
            result.Message = builder.ToString();

            return result;
        }

    }
}
