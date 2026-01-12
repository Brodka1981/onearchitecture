using Aruba.Interfaces.ReadModel;
using Aruba.WebApi.Connectivity.Controllers.Sales.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.Sales
{
    public class FiberServiceOfferController : ApiControllerBase
    {
        public ApiResponse<List<ReadModel.FiberServiceAppliedDiscount>> GetAppliedDiscounts(int serviceId)
        {
            var response = new ApiResponse<List<ReadModel.FiberServiceAppliedDiscount>>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceAppliedDiscounts(serviceId);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_GETAPPLIEDDISCOUNTS_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.ChangeFiberOfferResult> ChangeOffer([FromBody] DTO.ChangeFiberOfferRequest request)
        {
            return ExecuteWorkflow<DTO.ChangeFiberOfferRequest, ReadModel.ChangeFiberOfferResult>(request, new ChangeOfferValidator(this));
        }

        public ApiResponse<List<ReadModel.FiberServiceDiscountVoucherCampaign>> GetVoucherCampaigns(string code = null)
        {
            var response = new ApiResponse<List<ReadModel.FiberServiceDiscountVoucherCampaign>>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceDiscountVoucherCampaigns(code);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_GETVOUCHERCAMPAIGNS_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberServiceVoucherUsageSummaryResult> GetVouchersUsageSummary([FromUri] DTO.FiberServiceVoucherUsageSummaryParameters parameters)
        {
            var response = new ApiResponse<ReadModel.FiberServiceVoucherUsageSummaryResult>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceVouchersUsageSummary(
                    campaignId: parameters.CampaignId,
                    voucherCode: parameters.VoucherCode,
                    includeNotActivated: parameters.IncludeNotActivated,
                    sortBy: parameters.SortBy,
                    sortMode: parameters.SortMode,
                    currentPage: parameters.CurrentPage,
                    pageSize: parameters.PageSize);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_GETVOUCHERSUSAGESUMMARY_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<List<ReadModel.FiberServiceDiscountType>> GetDiscountTypes()
        {
            var response = new ApiResponse<List<ReadModel.FiberServiceDiscountType>>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceDiscountTypes();
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_GETDISCOUNTTYPES_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberServiceVoucherDiscount> GetVoucherDiscount(string voucherCode)
        {
            if (string.IsNullOrWhiteSpace(voucherCode)) return new ApiResponse<ReadModel.FiberServiceVoucherDiscount> { Success = true };

            var response = new ApiResponse<ReadModel.FiberServiceVoucherDiscount>();
            ReadModel.FiberServiceVoucherDiscount result = null;

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                List<ReadModel.FiberServiceDiscountVoucherCampaign> fiberVoucherCampaigns = deliveryReadModelInterface.GetFiberServiceDiscountVoucherCampaigns();

                // check if passed voucher code is a referral code
                ReadModel.FiberServiceDiscountVoucherCampaign referralCampaign = fiberVoucherCampaigns.FirstOrDefault(campaign => campaign.IsReferral && !string.IsNullOrWhiteSpace(campaign.VoucherCodePrefix) && !string.IsNullOrWhiteSpace(campaign.DiscountContext)
                    && voucherCode.Trim().StartsWith(campaign.VoucherCodePrefix, StringComparison.InvariantCultureIgnoreCase));

                if (referralCampaign != null)
                {
                    ReadModel.FiberServiceReferralReferrer referringService = deliveryReadModelInterface.GetFiberServiceReferralReferrer(voucherCode.Trim());
                    if (referringService != null)
                    {
                        result = new ReadModel.FiberServiceVoucherDiscount
                        {
                            IsReferral = true,
                            VoucherCode = referringService.ReferralCode,
                            DiscountContext = referralCampaign.DiscountContext,
                            IsExpired = false
                        };
                    }
                }
                else
                {
                    // if it's not a referral code then check if it's a generic voucher
                    var voucherReadModelInterface = new VOUCHER_ReadModelInterface(UserContext);

                    ReadModel.Voucher.GetVoucherResult genericVoucher = voucherReadModelInterface.GetActiveVoucher(voucherCode); // no trimming here as we want to maintain the original behavior of GetActiveVoucher endpoint
                    if (genericVoucher != null)
                    {
                        ReadModel.FiberServiceDiscountVoucherCampaign fiberVoucherCampaign = null;
                        if (genericVoucher.VoucherCampaignID.HasValue)
                        {
                            ReadModel.Voucher.Campaign genericVoucherCampaign = voucherReadModelInterface.GetVoucherCampaign(genericVoucher.VoucherCampaignID.Value);
                            if (!string.IsNullOrWhiteSpace(genericVoucherCampaign?.Description))
                            {
                                fiberVoucherCampaign = fiberVoucherCampaigns.FirstOrDefault(campaign => campaign.IsGeneric && string.Equals(campaign.CampaignCode, genericVoucherCampaign.Description, StringComparison.InvariantCultureIgnoreCase));
                            }
                        }

                        result = new ReadModel.FiberServiceVoucherDiscount
                        {
                            IsGeneric = true,
                            VoucherCode = genericVoucher.Code,
                            DiscountContext = fiberVoucherCampaign?.DiscountContext,
                            IsExpired = genericVoucher.AllowOnlyValidRangeRules && genericVoucher.ValidityRangeRules?.Any(rule => rule.Allow) == true && !genericVoucher.ValidityRangeRules.Any(rule => rule.Allow && rule.ValidityEndUtc >= DateTime.UtcNow)
                        };
                    }
                }

                response.Success = true;
                response.Body = result;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_GETVOUCHERDISCOUNT_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<List<ReadModel.FiberServiceBillingRate>> GetBillingRates()
        {
            var response = new ApiResponse<List<ReadModel.FiberServiceBillingRate>>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceBillingRates();
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_GETBILLINGRATES_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.ChangeFiberBillingRateResult> ChangeBillingRate([FromBody] DTO.ChangeFiberBillingRateRequest request)
        {
            return ExecuteWorkflow<DTO.ChangeFiberBillingRateRequest, ReadModel.ChangeFiberBillingRateResult>(request, new ChangeBillingRateValidator(this));
        }
    }
}