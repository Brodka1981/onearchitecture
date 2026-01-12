using System;

using Aruba.Business.Billing.DTO;
using Aruba.Interfaces.BillingProvider;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.Billing
{
    public class OPBillingInsertOrder : OperationBase<Order, bool, NullWorkflowOperationValidator<Order>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPBillingInsertOrder(Order parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var billingProvider = BillingProviderFactory.Create_BillingProvider(Parameter.CompanyCode);
                billingProvider.InsertOrder(Parameter);
                Result = true;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesBilling.ERR_BILLING_PROVIDER_INSERT_ORDER)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
