using System;
using System.Collections.Generic;
using System.Web.Http;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Linq;

namespace Aruba.Workflow.WebApi.Controllers.Sales
{
    public partial class SalesController : ApiControllerBase
    {
        public ApiResponse<List<CatalogProductInfo>> GetCatalogProducts(string categoryCode)
        {
            var response = new ApiResponse<List<CatalogProductInfo>>() { Success = false };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);
                var result = readModel.GetCatalogProductInfos(categoryCode);

                response.Success = true;
                response.Body = result;
            }
            catch (Exception e)
            {
                response = new ApiResponse<List<CatalogProductInfo>>(MessageCodesSales.ERR_CATALOG_PRODUCTS_GET_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<CustomPriceListInfo> GetCustomPriceListInfo(string categoryCode)
        {
            var response = new ApiResponse<CustomPriceListInfo>() { Success = false };

            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);
                var priceListInfo = readModel.GetCustomPriceListInfoByUser(UserContext.UserName, categoryCode); 

                response.Body = priceListInfo;
                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<CustomPriceListInfo>(MessageCodesSales.ERR_GETCUSTOMPRICELISTINFO_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<Catalog> GetCatalog(string customerCode = null, string brandCode = null, string categoryCode = null, string productCodesFilter = null, string priceListCode = null)
        {
            var response = new ApiResponse<Catalog>() { Success = false };

            //Decode eventually valued list of Products in filter
            List<string> lstProductCodesFilter = null;
            if (!string.IsNullOrEmpty(productCodesFilter))
            {
                try
                {
                    lstProductCodesFilter = productCodesFilter.Split(',').ToList();
                    lstProductCodesFilter = lstProductCodesFilter.Where(p => !string.IsNullOrEmpty(p)).Distinct().ToList();
                }
                catch
                {
                    response = new ApiResponse<Catalog>(MessageCodesSales.ERR_CATALOG_GET_FAILED)
                    {
                        ExceptionMessage = "productCodesFilter parameter with value '" + productCodesFilter + "' is not well formed"
                    };
                    return response;
                }
            }

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            try
            {
                if (customerCode == null && brandCode=="")
                    throw new ArgumentException("Specify one of parameters: customerCode and brandCode.");

                var readModel = new COMM_ReadModelInterface(UserContext);
                var result = readModel.GetCatalog(customerCode, brandCode, categoryCode, IsCustomer, lstProductCodesFilter, priceListCode);

                response.Success = true;
                response.Body = result;
            }
            catch (Exception e)
            {
                response = new ApiResponse<Catalog>(MessageCodesSales.ERR_CATALOG_GET_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<PriceListInfo> PostPriceList([FromBody]DTO.PriceList priceListDto)
        {
            // ATTENTION
            // SIMPLY RETURN ExecuteWorkflow that return corrects ApiResponse with specific error
            //  or in alternative catch WorkflowOperationException
            if (string.IsNullOrEmpty(priceListDto.PriceListCode))
            {
                priceListDto.PriceListCode = string.Format("PL-{0}-{1:yyyyMMddhhmmss}", priceListDto.BrandCode, DateTime.Now);
            };
            return ExecuteWorkflow<DTO.PriceList, PriceListInfo>(priceListDto, new PostPriceListValidator(this));
        }

        public ApiResponse<PriceListInfo> PutPriceList([FromBody]DTO.PriceList priceList)
        {
            // ATTENTION
            // SIMPLY RETURN ExecuteWorkflow that return corrects ApiResponse with specific error
            //  or in alternative catch WorkflowOperationException

            priceList.CompanyCode = Helper.Controller.UserContext.CompanyCode;

            return ExecuteWorkflow<DTO.PriceList, PriceListInfo>(priceList, new PutPriceListValidator(this));
        }

        public ApiResponse<bool> PostPriceListElement([FromBody]DTO.PriceListElement priceListElement)
        {
            // ATTENTION
            // SIMPLY RETURN ExecuteWorkflow that return correct ApiResponse with specific error
            //  or in alternative catch WorkflowOperationException

            return ExecuteWorkflow<DTO.PriceListElement, bool>(priceListElement, new PostPriceListElementValidator(this));
        }

        public ApiResponse<bool> PutPriceListElement([FromBody]DTO.ModifiedPriceListElement modifiedPriceListElement)
        {
            return ExecuteWorkflow<DTO.ModifiedPriceListElement, bool>(modifiedPriceListElement, new PutPriceListElementValidator(this));
        }

        public ApiResponse<bool> DeletePriceListElement([FromBody]DTO.ModifiedPriceListElement modifiedPriceListElement)
        {
            return ExecuteWorkflow<DTO.ModifiedPriceListElement, bool>(modifiedPriceListElement, new DeletePriceListElementValidator(this));
        }

        public ApiResponse<List<ReadModel.Currency>> GetCurrencies()
        {
            var response = new ApiResponse<List<ReadModel.Currency>>() { Success = false };
            var apiRequest = Helper.GetApiRequest();

            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);
                response.Body = readModel.GetCurrencies();
                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<List<ReadModel.Currency>>(MessageCodesCurrency.ERR_CURRENCY_GETALL_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        public ApiResponse<bool> PostPriceModifierRule([FromBody]DTO.PriceModifierRule priceModifierRuleDto)
        {
            return ExecuteWorkflow<DTO.PriceModifierRule, bool>(priceModifierRuleDto, new PostPriceModifierRuleValidator(this));
        }

        public ApiResponse<bool> PutPriceModifierRule([FromBody]DTO.PriceModifierRule priceModifierRuleDto)
        {
            return ExecuteWorkflow<DTO.PriceModifierRule, bool>(priceModifierRuleDto, new PutPriceModifierRuleValidator(this));
        }

        public ApiResponse<List<string>> GetProvisioningParametersByProduct(string productCode)
        {
            var response = new ApiResponse<List<string>>() { Success = false };
            var apiRequest = Helper.GetApiRequest();

            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);
                var productsWithPar = readModel.GetAllProductsProvisioningParameters(productCode);
                List<string> lstProvPar = new List<string>();

                foreach (var prod in productsWithPar)
	            {
		            foreach (var par in prod.ProvisioningParameters)
	                {
                        if (!lstProvPar.Contains(par.ParameterName))
                        {
                            lstProvPar.Add(par.ParameterName);
                        }
	                }
	            }

                response.Body = lstProvPar;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<List<string>>(MessageCodesSales.ERR_PROVISIONING_PARAMETERS_GET)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        public ApiResponse<List<ArubaPromotion>> GetArubaActivePromotions()
        {
            var response = new ApiResponse<List<ArubaPromotion>>() { Success = false };
            var apiRequest = Helper.GetApiRequest();

            try
            {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                var promotions = readModel.GetArubaActivePromotions();

                response.Body = promotions;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<List<ArubaPromotion>>(MessageCodesSales.ERR_GETARUBAPROMOTIONS)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        public ApiResponse<VatRateMOSS> GetVatRateForCustomer()
        {
            var response = new ApiResponse<VatRateMOSS>() { Success = false };
            var apiRequest = Helper.GetApiRequest();

            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);
                var vatRate = readModel.GetVatRateForCustomer(UserContext.IDAnagraficaTechnorail.Value.ToString());
                var result = new VatRateMOSS()
                {
                    Rate = vatRate.Rate,
                    VatRateCode = vatRate.VatRateCode
                };

                response.Body = result;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<VatRateMOSS>(MessageCodesSales.ERR_GETVATRATE_FOR_CUSTOMER)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        public ApiResponse<VatRateMOSS> GetVatRateForCustomerAdmin(int customerCode)
        {
            var response = new ApiResponse<VatRateMOSS>() { Success = false };
            var apiRequest = Helper.GetApiRequest();

            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);
                var vatRate = readModel.GetVatRateForCustomer(customerCode.ToString());
                var result = new VatRateMOSS()
                {
                    Rate = vatRate.Rate,
                    VatRateCode = vatRate.VatRateCode
                };

                response.Body = result;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<VatRateMOSS>(MessageCodesSales.ERR_GETVATRATE_FOR_CUSTOMER)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        public ApiResponse<decimal> GetProductPriceModified(string brandCode, string categoryCode, string productCode, string parentProductCode, int pricingType, int quantity, decimal price)
        {
            var response = new ApiResponse<decimal>() { Success = false };

            try
            {
                var readModelInterface = new COMM_ReadModelInterface(UserContext);

                var catalog = readModelInterface.GetCatalog
                    (customerCode: null,
                    brandCode: brandCode,
                    categoryCode: categoryCode,
                    isCustomer: false);

                var modifiedPrice = readModelInterface.GetProductPriceModified(
                    catalog: catalog,
                    productCode: productCode,
                    parentProductCode: parentProductCode,
                    pricingTypeId: pricingType,
                    quantity: quantity,
                    price: price);

                response.Body = modifiedPrice;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<decimal>(MessageCodesSales.ERR_GETPRODUCTPRICEMODIFIED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        public ApiResponse<List<Discount>> GetPriceListDiscounts(string brandCode, string priceListCode)
        {
            var response = new ApiResponse<List<Discount>>();

            try
            {
                var commReadModelInterface = new COMM_ReadModelInterface(UserContext);

                response.Body = commReadModelInterface.GetAllPriceListDiscounts(brandCode, priceListCode);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesPriceList.ERR_SALES_GETPRICELISTDISCOUNTS_FAILED);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }
    }
}