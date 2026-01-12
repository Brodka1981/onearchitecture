using System;
using Aruba.Workflow.ArubaWF.WFSales;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.WFNotification
{
    public class OPPostPriceListElement : OperationBase<DTO.PriceListElement, bool, PostPriceListElementValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPostPriceListElement(DTO.PriceListElement parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var commModel = new COMM_ModelInterface(UserContext);
                commModel.AddPriceListElements(Parameter, ContextUserName);
                Result = true;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesPriceList.ERR_SALES_POSTPRICELISTELEMENT_FAILED)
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