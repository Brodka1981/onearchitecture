using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.WebApi.Controllers.Brand
{
    #region validator methods

    public class PutBrandPriceListValidator : ApiControllerValidatorBase<DTO.BrandPriceList>
    {
        public PutBrandPriceListValidator(ApiControllerBase controller)
            : base(controller)
        { }

        /// <summary>
        /// Validates the specified body.
        /// </summary>
        /// <param name="body">The body.</param>
        /// <exception cref="WorkflowOperationException">
        /// </exception>
        public override void Validate(DTO.BrandPriceList body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesBrand.VLD_BRAND_PRICELIST_DATA_REQUIRED);

            #region
            // check at least one input field set up
            if (string.IsNullOrEmpty(body.BrandCode) || string.IsNullOrEmpty(body.PriceListCode))
            {
                throw new WorkflowOperationException(MessageCodesBrand.ERR_BRAND_PRICELIST_DATA_NOT_VALID.AddPar(body.BrandCode).AddPar(body.PriceListCode));
            }
            #endregion
        }
    }

    #endregion validator methods
}