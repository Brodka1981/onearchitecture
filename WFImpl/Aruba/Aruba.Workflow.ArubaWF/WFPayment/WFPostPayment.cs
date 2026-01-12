using System.Linq;
using System.Collections.ObjectModel;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFNotification;
using DTO = Aruba.Business.DTO;
using Aruba.Business.DTO;
using System.Collections.Generic;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class WFPostPayment  : WorkflowBase<DTO.Payment, InsertPaymentResult, PostPaymentValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFPostPayment(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPPostPayment(Parameter));
            //steps.Add(new OPRaiseInsertOrderPaymentBillingEvent(new PaymentBillingEvent { OrderCodes = Parameter.PaymentOrders.Select(po => po.OrderCode).ToArray() }));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override InsertPaymentResult GetResult()
        {
            var opPostPayment = GetStepOperation<OPPostPayment>();
            return opPostPayment.Result;
        }

        public override void ExecuteNextWorkflowAsync()
        {       
            if (this.Result.SignalledPayment == null &&
                this.Result.PaymentInfo.PaymentStatusID != (int)Aruba.Business.DTO.Enums.PaymentStatus.Duplicated)
            {                
                if (Parameter.PaymentOrders.Count == 0)
                {
                    ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFPayment.WFRechargeCbaCreditAccount",
                        new CreditRecharge
                        {
                            Unbound_Amount = Parameter.Amount,
                            //TODO UserName = 
                            //TODO CompanyCode =
                        });
                }
                else
                {
                    var readModelInterface = new Aruba.Interfaces.ReadModel.COMM_ReadModelInterface(UserContext);

                    foreach (var paymentOrder in Parameter.PaymentOrders)
                    {
                        var orderInfo = Result.OrdersInfos.Where(o => o.OrderCode == paymentOrder.OrderCode).Single();

                        ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFPayment.WFRechargeCbaCreditAccount",
                             new CreditRecharge
                             {
                                 CompanyCode = orderInfo.CompanyCode,
                                 UserName = orderInfo.Username,

                                 Bound_OrderCode = paymentOrder.OrderCode,
                                 Bound_OrderAmount = paymentOrder.Amount,
                             });

                        if (Result.OrderCodes_ToBeProcessed.Any(oc => oc == paymentOrder.OrderCode))
                        {
                            ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFOrder.WFProcessOrder",
                                new DTO.ProcessableOrder
                                {
                                    OrderCode = paymentOrder.OrderCode,
                                    //TODO: AmountToCharge = paymentOrder.Amount + paymentOrder.ActiveRebate - paymentOrder.PassiveRebate, ???
                                });
                        }
                    }
                }
            }
        }

    }
}


