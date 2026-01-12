using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity.SubConservation.Operations
{
    public class OPGetProductRenewSalesOffersRepriced : OperationBase<RenewSalesOffersRepricedRequest,
                                                                       RenewSalesOffersRepricedResult,
                                                                       NullWorkflowOperationValidator<RenewSalesOffersRepricedRequest>
                                                                      >
    {
        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return false; } }

        public readonly ISubConservationBL _bl;

        public OPGetProductRenewSalesOffersRepriced(ISubConservationBL bl, RenewSalesOffersRepricedRequest setup) : base(setup)
        {
            string className = $"{nameof(OPGetProductRenewSalesOffersRepriced)}";

            if (bl == null)
                throw new WorkflowOperationException(
                   MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(new List<string>
                   {
                          className,
                          $"{nameof(ISubConservationBL)}"
                   }.ToArray())
                   );

            _bl = bl;

            if (setup == null)
                throw new WorkflowOperationException(
                  MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(new List<string>
                  {
                          className,
                          $"{nameof(RenewSalesOffersRepricedRequest)}"
                  }.ToArray())
                  );
        }

        public override void Reverse() { }

        public override void Run()
        {
            Result = new RenewSalesOffersRepricedResult()
            {
                Message = null,
                ProductsInReprice = null,
                Severity = SeverityType.NONE,
                StepName = $"{nameof(OPGetProductRenewSalesOffersRepriced)}",
                StepOrder = this.StepNumber,
            };

            if (   Parameter.RepriceDate <= DateTime.MinValue 
                || Parameter.RepriceDate >= DateTime.MaxValue
                )
            {
                Result.Severity = SeverityType.WARNING;
                Result.Message = $"Parameter.DayReminder = {Parameter.RepriceDate} is not valid";
                return;
            }

            var today = DateTime.UtcNow.Date;

            var catalog = _bl.GetCatalog();
            if (catalog == null || catalog.Products == null || !catalog.Products.Any())
            {
                Result.Severity = SeverityType.ERROR;
                Result.Message = MessageCodesProductCategory.ERR_PRODUCTCATEGORY_GETALL_FAILED.Message;
                return;
            }

            var productsList = catalog.Products.Where(a => a.ProductPricings.Any(b => b.PricingTypeID.Equals((int)PricingType.Renew) //only renew
                                                                                     && b.Price > decimal.Zero // mandatory to pay
                                                                                     && b.ValidityBeginUtc.HasValue
                                                                                     && b.ValidityBeginUtc.Value.Date.Equals(Parameter.RepriceDate.Date)
                                                                                 )
                                                      )
                                               .ToList();

            if (productsList == null || !productsList.Any())
            {
                Result.Severity = SeverityType.INFO;
                Result.Message = "No products repriced";
                return;
            }

            Business.ReadModel.ProductPricing reprice;
            List<Business.ReadModel.ProductPricing> salesoffers;
            Result.ProductsInReprice = new List<ProductInReprice>();

            foreach (var product in productsList)
            {
                salesoffers = product.ProductPricings.Where(c => c.PricingTypeID.Equals((int)PricingType.Renew) //only renew
                                                            && c.Price > decimal.Zero // mandatory to pay
                                                            && (!c.ValidityEndUtc.HasValue // never deprecate
                                                                || (c.ValidityEndUtc.Value >= today && c.ValidityEndUtc.Value <= Parameter.RepriceDate) // or is near to expire                                                                                
                                                                )
                                                            )
                                                     .OrderBy(d => d.PriceListElementID)
                                                     .ToList();
                reprice = salesoffers.Last();

                Result.ProductsInReprice.Add(new ProductInReprice()
                {
                    ProductCode = product.ProductCode,
                    ActualPrice = salesoffers.First().Price,
                    FuturePrice = reprice.Price,
                    DateReprice = reprice.ValidityBeginUtc.Value, // mandatory have value
                });
            }
        }
    }
}
