using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel.Voucher;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Voucher.Controllers.Voucher
{
    public class VoucherController : ApiControllerBase
    {
        public ApiResponse<bool> GetTEST()
        {
            return new ApiResponse<bool>() { Body = true, Success = true };
        }

        public ApiResponse<VoucherGenerationResult> PostVoucherGeneration(VoucherGeneration voucherGeneration)
        {
            return ExecuteWorkflow<VoucherGeneration, ReadModel.Voucher.VoucherGenerationResult>(voucherGeneration, new PostVoucherGenerationValidator(this));
        }

        public ApiResponse<VoucherBulkGenerationResult> PostVoucherBulkGeneration(VoucherBulkGeneration voucherBulkGeneration)
        {
            return ExecuteWorkflow<VoucherBulkGeneration, ReadModel.Voucher.VoucherBulkGenerationResult>(voucherBulkGeneration, null);
        }

        public ApiResponse<bool> PutVoucher(DTO.Voucher.Voucher voucher)
        {
            return ExecuteWorkflow<DTO.Voucher.Voucher, bool>(voucher, null);
        }

        public ApiResponse<UpdateVoucherCampaignResult> PutVoucherCampaign(DTO.Voucher.VoucherCampaignUpdate updateCampaign)
        {
            return ExecuteWorkflow<DTO.Voucher.VoucherCampaignUpdate, UpdateVoucherCampaignResult>(updateCampaign, null);
        }

        [HttpGet]
        [HttpDelete]
        public ApiResponse<bool> DeleteVoucher(int id)
        {
            return ExecuteWorkflow<DTO.Voucher.VoucherDeletion, bool>(new VoucherDeletion { VoucherID = id }, null);
        }

        //[Obsolete("Use GetVoucherDiscounts instead")]
        [HttpGet]
        [HttpPost] // remarks: ServerXMLHTTP not support get with body
        public ApiResponse<VoucherDiscountResult> GetVoucherDiscount([FromBody] Order order)
        {
            var response = new ApiResponse<ReadModel.Voucher.VoucherDiscountResult> { Success = true };

            var voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(this.UserContext);

            var getVoucherDiscountValidator = new GetVoucherDiscountValidator(this);
            getVoucherDiscountValidator.Validate(order);

            response.Body = voucher_ReadModelInterface.GetVoucherDiscount(order);

            response.ResultMessage = response.Body.DiscountMessage;
            response.ResultCode = response.Body.DiscountFailedReason.HasValue ? response.Body.DiscountFailedReason.Value.ToString() : null;

            response.Success =
            (
                response.Body.DiscountFailedReason == null &&
                response.Body.DiscountItems.Any(di => di.DiscountItemFailedReason == null)
            );

            return response;
        }

        [HttpGet]
        [HttpPost] // remarks: ServerXMLHTTP not support get with body
        public ApiResponse<VoucherDiscountResult> GetVoucherDiscounts([FromBody] Order order)
        {
            var response = new ApiResponse<ReadModel.Voucher.VoucherDiscountResult> { Success = false };
            try
            {                
                var voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(this.UserContext);
                var getVoucherDiscountValidator = new GetVoucherDiscountValidator(this);
                getVoucherDiscountValidator.Validate(order);

                response.Body = voucher_ReadModelInterface.GetVoucherDiscount(order);
                response.Success = true;
            }
            catch(Exception ex)
            {
                return
                    new ApiResponse<VoucherDiscountResult>(
                        MessageCodesVoucher.VLD_GET_VOUCHER_DISCOUNTS_ERROR.AddPar(order.VoucherCode))
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }            
            return response;
        }

        public ApiResponse<ReadModel.Voucher.VoucherDiscountUsedResult> PostVoucherDiscountUsed(DTO.Voucher.VoucherDiscountUsed voucherDiscountUsed)
        {
            voucherDiscountUsed.UseID = voucherDiscountUsed.UseID.HasValue ? voucherDiscountUsed.UseID.Value : Guid.NewGuid();

            var response = ExecuteWorkflow<DTO.Voucher.VoucherDiscountUsed, VoucherDiscountUsedResult>(
                voucherDiscountUsed, null);

            response.Success = (response.Body != null && response.Body.DiscountUsedFailedReason == null);
            if (response.Body != null)
            {
                response.Body.UseID = voucherDiscountUsed.UseID.Value;
            }
            return response;
        }

        public ApiResponse<ReadModel.Voucher.CreateVoucherCampaignResult> PostVoucherCampaign(DTO.Voucher.VoucherCampaignCreate campaignCreate)
        {
            var response = ExecuteWorkflow<VoucherCampaignCreate, CreateVoucherCampaignResult>(
                campaignCreate, null);
            return response;
        }

        [HttpGet]
        [HttpDelete]
        public ApiResponse<bool> DeleteVoucherDiscountUsed(Guid id)
        {
            return ExecuteWorkflow<VoucherDiscountUsedDeletion, bool>(new VoucherDiscountUsedDeletion { UseID = id }, null);
        }

        public ApiResponse<ReadModel.Voucher.GetVouchersResult> GetVouchers(string code, string description, string externalCode, int? voucherCampaignID, int? discountTypeID, string salesAreaCode, string productFamilyCode, string companyCode, bool? deleted, DateTime? createdFromUtc, DateTime? createdToUtc, string username, int currentPage, int pageSize)
        {
            var response = new ApiResponse<ReadModel.Voucher.GetVouchersResult> { Success = true };

            var voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(this.UserContext);

            response.Body = voucher_ReadModelInterface.GetVouchers(code, description, externalCode, voucherCampaignID, discountTypeID, salesAreaCode,
                productFamilyCode, companyCode, deleted, createdFromUtc, createdToUtc, username, currentPage, pageSize);

            return response;
        }

        public ApiResponse<ReadModel.Voucher.GetVoucherUsesResult> GetVoucherUses(int? voucherID, string voucherCode, string description, string externalCode, int? voucherCampaignID, int? discountTypeID, string companyCode, string productFamilyCode, string articleCode, string purchaseTypeCode, DateTime? usedFromUtc, DateTime? usedToUtc, string username, string salesAreaCode, string orderCode, int currentPage, int pageSize,string metadataCode = null)
        {
            var response = new ApiResponse<ReadModel.Voucher.GetVoucherUsesResult> { Success = true };

            var voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(this.UserContext);

            response.Body = voucher_ReadModelInterface.GetVouchersUses(voucherID, voucherCode, description, externalCode, voucherCampaignID, discountTypeID, companyCode, productFamilyCode, articleCode, purchaseTypeCode, usedFromUtc, usedToUtc, username, salesAreaCode, orderCode, currentPage, pageSize, metadataCode);

            return response;
        }

        public ApiResponse<ReadModel.Voucher.GetVoucherHistoryResult> GetVoucherHistory(int id)
        {
            var response = new ApiResponse<ReadModel.Voucher.GetVoucherHistoryResult> { Success = true };

            var voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(this.UserContext);

            response.Body = voucher_ReadModelInterface.GetVoucherHistory(id);

            return response;
        }

        public ApiResponse<ReadModel.Voucher.GetVoucherUseItemsResult> GetVoucherUseItems(string id)
        {
            var response = new ApiResponse<ReadModel.Voucher.GetVoucherUseItemsResult> { Success = true };

            var voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(this.UserContext);

            response.Body = voucher_ReadModelInterface.GetVoucherUseItems(id);

            return response;
        }

        public ApiResponse<ReadModel.Voucher.GetVoucherUsesByItemCodeResult> GetVoucherUsesByItemCode(string companyCode, string orderCode, string orderItemCode)
        {
            var response = new ApiResponse<ReadModel.Voucher.GetVoucherUsesByItemCodeResult> { Success = true };

            var voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(this.UserContext);

            response.Body = voucher_ReadModelInterface.GetVoucherUsesByItemCode(companyCode, orderCode, orderItemCode);

            return response;
        }

        public ApiResponse<ReadModel.Voucher.GetVoucherResult> GetActiveVoucher(string code)
        {
            var response = new ApiResponse<ReadModel.Voucher.GetVoucherResult> { Success = true };
            var voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(this.UserContext);
            response.Body = voucher_ReadModelInterface.GetActiveVoucher(code);
            return response;
        }

        [HttpGet]
        public ApiResponse<GetVouchersWithPagingResult> GetActiveVouchers(int idAnagrafica, int? pageNumber = 1, int? itemsOnPage = 10, bool? onlyActive = true, int? idVoucherType = null, int? idCurrency = null, bool? calcCount = true)
        {
            var voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(this.UserContext);
            var response = new ApiResponse<GetVouchersWithPagingResult> { Success = true };
            response.Body = voucher_ReadModelInterface.GetArubaVouchers(idAnagrafica, calcCount ?? true, pageNumber ?? 1, itemsOnPage ?? 10, onlyActive ?? true, idVoucherType, idCurrency);
            return response;
        }

        public ApiResponse<ReadModel.Voucher.GetVoucherResult> GetVoucher(int id)
        {
            var response = new ApiResponse<ReadModel.Voucher.GetVoucherResult> { Success = true };

            var voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(this.UserContext);

            response.Body = voucher_ReadModelInterface.GetVoucher(id);

            return response;
        }

        public ApiResponse<GetVoucherUsesCountResult> GetVoucherUsesCount(DateTime? usedFromUtc, DateTime? usedToUtc, VoucherPeriodCount? periodCount, int? voucherCampaignID)
        {
            var response = new ApiResponse<GetVoucherUsesCountResult> { Success = true };

            var voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(this.UserContext);

            response.Body = voucher_ReadModelInterface.GetVoucherUsesCount(usedFromUtc, usedToUtc, periodCount, voucherCampaignID);
            return response;
        }

        public ApiResponse<GetVoucherUseItemsGroupByArticleCountResult> GetVoucherUseItemsCountGroupByArticle(DateTime? usedFromUtc, DateTime? usedToUtc, VoucherPeriodCount? periodCount, int? voucherCampaignID)
        {
            var response = new ApiResponse<GetVoucherUseItemsGroupByArticleCountResult> { Success = true };

            var voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(this.UserContext);

            response.Body = voucher_ReadModelInterface.GetVoucherUseItemsGroupByArticleCount(usedFromUtc, usedToUtc, periodCount, voucherCampaignID);
            return response;
        }

        public ApiResponse<ReadModel.Voucher.GetVoucherCampaignsResult> GetVoucherCampaigns(string companyCode)
        {
            var response = new ApiResponse<ReadModel.Voucher.GetVoucherCampaignsResult> { Success = true };

            var voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(this.UserContext);

            response.Body = voucher_ReadModelInterface.GetVoucherCampaigns(companyCode);

            return response;
        }

        [HttpGet]
        [HttpPost] // remarks: ServerXMLHTTP not support get with body
        public ApiResponse<ReadModel.Voucher.PromotionalVoucherResult> GetPromotionalVoucher([FromBody] DTO.Voucher.PromotionalVoucherRequest[] promotionalVoucherRequestArray)
        {
            var response = new ApiResponse<ReadModel.Voucher.PromotionalVoucherResult> { Success = true };

            if (promotionalVoucherRequestArray == null)
            {
                response.Success = false;
                response.ResultMessage = "Parametro in ingresso mancante. Effettuare una chiamata POST";
            }
            else
            {
                var voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(this.UserContext);
                response.Body = voucher_ReadModelInterface.GetPromotionalVouchers(promotionalVoucherRequestArray.ToList());
            }
            return response;
        }


        #region TEMPLATES
        public ApiResponse<ReadModel.Voucher.GetVoucherResult> PostGenerateTemplateVoucher(DTO.Voucher.VoucherTemplateInfo voucherTemplateInfo)
        {
            var response = ExecuteWorkflow<VoucherTemplateInfo, GetVoucherResult>(voucherTemplateInfo);
            return response;
        }

        public ApiResponse<ReadModel.Voucher.GetTemplatesResult> GetTemplates(string companyCode)
        {
            var response = new ApiResponse<ReadModel.Voucher.GetTemplatesResult> { Success = true };

            var voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(this.UserContext);

            response.Body = voucher_ReadModelInterface.GetTemplates(companyCode);

            return response;
        }

        public ApiResponse<ReadModel.Voucher.Template> GetTemplate(string companyCode, int templateID)
        {
            var response = new ApiResponse<ReadModel.Voucher.Template> { Success = true };

            var voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(this.UserContext);

            response.Body = voucher_ReadModelInterface.GetTemplate(companyCode, templateID);

            return response;
        }

        public ApiResponse PutTemplateAndVoucher(DTO.Voucher.VoucherTemplate templateUpdate)
        {
            var response = ExecuteWorkflow<DTO.Voucher.VoucherTemplate, bool>(templateUpdate);
            return response; 
        }

        public ApiResponse<int> PostTemplateAndVoucher(DTO.Voucher.VoucherTemplate templateCreate)
        {
            var response = ExecuteWorkflow<DTO.Voucher.VoucherTemplate, int>(templateCreate);
            return response;
        }

        [HttpGet]
        [HttpDelete]
        public ApiResponse DeleteTemplate(TemplateDeletion templateDeletion)
        {
            var response = ExecuteWorkflow<TemplateDeletion, bool>(templateDeletion);
            return response;
        }

        #endregion TEMPLATES
    }
}