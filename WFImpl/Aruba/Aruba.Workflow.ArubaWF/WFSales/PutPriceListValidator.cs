using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using Aruba.Business.ReadModel;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.WFSales
{
    public class PutPriceListValidator : WorkflowOperationValidatorBase<DTO.PriceList>
    {
        COMM_ReadModelInterface readModel;

        public override void Validate(DTO.PriceList body)
        {
            readModel = new COMM_ReadModelInterface(UserContext);

            List<PriceList> priceLists = readModel.GetPriceListBy_BrandID_Name(body.BrandCode, body.Name);
            if (priceLists != null && priceLists.Count > 0
                && priceLists.Where(x => !x.PriceListCode.Equals(body.PriceListCode) && x.Name.Equals(body.Name)).Any())
            {
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELIST_WITH_SAME_BRAND_AND_NAME_ALREADY_EXISTS);
            }
        }
    }
}
