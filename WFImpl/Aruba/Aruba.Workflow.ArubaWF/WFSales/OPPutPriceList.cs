using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.WFSales
{
    public class OPPutPriceList: OperationBase<Aruba.Business.DTO.PriceList, PriceListInfo, PutPriceListValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPutPriceList(Aruba.Business.DTO.PriceList parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var commModel = new COMM_ModelInterface(UserContext); 
                Result = commModel.EditPriceList(Parameter, ContextUserName);
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesPriceList.ERR_SALES_PUTPRICELIST_FAILED)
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
