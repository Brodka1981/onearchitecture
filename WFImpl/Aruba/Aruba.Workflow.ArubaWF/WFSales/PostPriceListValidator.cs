using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.WFSales
{
    public class PostPriceListValidator : WorkflowOperationValidatorBase<DTO.PriceList>
    {
        COMM_ReadModelInterface readModel;

        public override void Validate(DTO.PriceList body)
        {
            readModel = new COMM_ReadModelInterface(UserContext);

            // check existance of PriceListCode
            PriceList priceList = readModel.GetPriceList(body.PriceListCode, body.BrandCode);
            if (priceList != null)
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELIST_WITH_SAME_BRAND_AND_PRICELISTCODE_ALREADY_EXISTS);

            // check existance of Name
            List<PriceList> priceLists = readModel.GetPriceListBy_BrandID_Name(body.BrandCode, body.Name);
            if (priceLists != null && priceLists.Count > 0
                && priceLists.Where(x => x.Name.Equals(body.Name)).Any())
            {
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELIST_WITH_SAME_BRAND_AND_NAME_ALREADY_EXISTS);
            }
        }
    }
}
