using System;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFSales;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFNotification
{
    public class OPPostPriceList : OperationBase<DTO.PriceList, PriceListInfo, PostPriceListValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPostPriceList(DTO.PriceList parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var commModel = new COMM_ModelInterface(UserContext);             
                
                Result = commModel.AddPriceList(Parameter, ContextUserName);
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesPriceList.ERR_SALES_POSTPRICELIST_FAILED)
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
