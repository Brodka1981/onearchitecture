using System;
using Aruba.Workflow.ArubaWF.WFSales;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.WFNotification
{
    public class OPDeletePriceListElement : OperationBase<DTO.ModifiedPriceListElement, bool, PutPriceListElementValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPDeletePriceListElement(DTO.ModifiedPriceListElement parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var commModel = new COMM_ModelInterface(UserContext);
                commModel.DeletePriceListElements(Parameter, ContextUserName);

                Result = true;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesPriceList.ERR_SALES_PUTPRICELISTELEMENT_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            
        }
    }
}