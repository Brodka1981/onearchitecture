using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFBrand
{
    public class UpdateBrandPriceListValidator : WorkflowOperationValidatorBase<DTO.BrandPriceList>
    {
        public override void Validate(DTO.BrandPriceList body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesBrand.VLD_BRAND_PRICELIST_DATA_REQUIRED);

            if (string.IsNullOrEmpty(body.BrandCode) || string.IsNullOrEmpty(body.PriceListCode))
            {
                throw new WorkflowOperationException(MessageCodesBrand.ERR_BRAND_PRICELIST_DATA_NOT_VALID.AddPar(body.BrandCode).AddPar(body.PriceListCode));
            }
            
        }
    }
}
