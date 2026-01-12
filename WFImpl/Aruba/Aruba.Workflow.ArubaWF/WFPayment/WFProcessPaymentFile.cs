using System.Linq;
using System.Collections.ObjectModel;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ImportPaymentProvider;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFNotification;
using DTO = Aruba.Business.DTO;
using System.Collections.Generic;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    //int = paymentfileid
    public class WFProcessPaymentFile : WorkflowBase<DTO.PaymentFileProcessRequest, DecodedPaymentFile, ProcessPaymentFileValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFProcessPaymentFile(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            var operationPar = Parameter;
            steps.Add(new OPProcessPaymentFile(operationPar));
            return steps;
        }

        public override void ExecuteNextWorkflowAsync()
        {
            //if Result = ok
                //per ogni pagamento call elaborazione (wfpostpayment)

            if (this.Result.Success)
            {
                foreach (var paymentInfo in this.Result.PaymentInfo)
                {
                    ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFPayment.WFPostPayment",
                        new DTO.Payment
                        {
                            Amount = paymentInfo.Amount,
                            AuthorizationCode = paymentInfo.AuthorizationCode,
                            BankTransactionCode = paymentInfo.BankTransactionCode,
                            CompanyCode = paymentInfo.CompanyCode,
                            CreditDate = paymentInfo.CreditDate,
                            CurrencyCode = paymentInfo.CurrencyCode,
                            CustomerCode = paymentInfo.CustomerCode,
                            PaymentDate = paymentInfo.PaymentDate,
                            PaymentOrders = paymentInfo.PaymentOrders.ConvertAll(x => new DTO.PaymentOrder()
                            {
                                ActiveRebate = x.ActiveRebate, 
                                Amount = x.Amount, 
                                OrderCode = x.OrderCode, 
                                PassiveRebate = x.PassiveRebate
                            }),
                            PaymentTypeCode = paymentInfo.PaymentTypeCode,
                            PaymentTypeSubCode = paymentInfo.PaymentTypeSubCode,
                            PostOffice = null,
                            PostalSlipCheck = null,
                            PostalSlipRef = null,
                            TransactionID = paymentInfo.TransactionID,
                            VCC = null
                        }
                        );
                }
            }
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation) { }
    }
}


