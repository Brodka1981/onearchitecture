using System;
using Aruba.Workflow.ArubaWF.WFSales;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.WFNotification
{
    public class OPPostPriceModifierRuleElement : OperationBase<DTO.PriceModifierRule, bool, PostPriceModifierRuleValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPostPriceModifierRuleElement(DTO.PriceModifierRule parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var commModel = new COMM_ModelInterface(UserContext);
                commModel.AddPriceModifierRule(Parameter, ContextUserName);
                Result = true;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSales.ERR_SALES_POSTPRICEMODIFIERRULE_FAILED)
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