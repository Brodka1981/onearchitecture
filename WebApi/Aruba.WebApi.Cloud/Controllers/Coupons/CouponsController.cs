using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.WebApi.Cloud.Controllers.Order;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web.Http;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Cloud.Controllers.Coupons
{
    public class CouponsController : ApiControllerBase
    {
        public ApiResponse<ReadModel.CloudCoupon> GetCloudCoupon(string couponCode)
        {
            var response = new ApiResponse<ReadModel.CloudCoupon>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                response.Body = readModel.GetCloudCoupon(couponCode);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<ReadModel.CloudCoupon>(
                        MessageCodesCloud.ERR_CLOUD_GET_CLOUD_COUPON_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        /// <summary>
        /// <param>An utility the create and send coupon </param>
        /// </summary>
        /// <param name="cloudCouponRequest">A list of coupon requests</param>
        /// <returns>
        /// <param>the result of the elaboration of the incoming coupon requests list</param>
        /// <param>each item of the result could be matched with its related request using the 'requestIndex' property</param>
        /// <remarks>
        /// At the moment only try and buy voucher type is managed, a voucher type property should be added to the incoming request object  
        /// </remarks>
        /// </returns>
        public ApiResponse<List<ReadModel.PostCloudCouponResponse>> PostCloudCoupons([FromBody] PostCloudCouponRequest cloudCouponRequest)
        {
            var response = new ApiResponse<List<ReadModel.PostCloudCouponResponse>>
            {
                Success = false,
                Body = new List<ReadModel.PostCloudCouponResponse>()
            };
            var wfParams = new List<PostCloudCouponRequestItemWfParam>();
            var wfResult = new List<PostCloudCouponRequestItemWfParam>();

            var validator = new CloudCouponRequestValidator(this);
            validator.Validate(cloudCouponRequest);

            var model = new TECHNO_CLOUD_ReadModelInterface(UserContext);

            var rootCompanyPrefixCodes = new List<string>();

            try
            {
                rootCompanyPrefixCodes = model.GetCloudCompaniesSettings().Where(x => !string.IsNullOrEmpty(x.CompanyPrefixCode)).Select(x => x.CompanyPrefixCode.ToLower()).ToList();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloud.ERR_CLOUD_GET_COMPANY_SETTINGS);
                response.ExceptionMessage = ex.Message;
                return response;
            }

            // requests validation
            var checkCreateTryAndBuyCloudCoupons = new List<CheckCreateTryAndBuyCloudCoupon>();
            cloudCouponRequest.CouponRequestItems.ForEach(request => {
                request.Language = request.Language.Trim().ToLower();
                request.MobileNumber = request.MobileNumber.Replace(" ", "").Trim();
                request.RootCompanyPrefixCode = request.RootCompanyPrefixCode.Trim().ToLower();
                request.VatNumberTaxID = request.VatNumberTaxID.Trim();

                var createTryAndBuyCloudCoupon = new CheckCreateTryAndBuyCloudCoupon()
                {
                    RequestIndex = request.RequestIndex,
                    SendTo = request.MobileNumber,
                    TaxId = request.VatNumberTaxID,
                    ResultCode = "",
                    RequestDate = request.RequestDate

                };

                createTryAndBuyCloudCoupon.ResultCode = PostCloudCouponRequestValidator.Validate(request, rootCompanyPrefixCodes);

                checkCreateTryAndBuyCloudCoupons.Add(createTryAndBuyCloudCoupon);
            });


            // try and buy
            // It's not correct to identify try-and buy vouchers with ValidForRenewing false
            // a voucher code should be added to [CloudCouponTypes]
            // not leaving that value in cloudcoupon to null
            if (!cloudCouponRequest.ValidForRenewing)
            {
                // checking all valid requests
                var checkResult = new List<CheckCreateTryAndBuyCloudCoupon>();

                try
                {
                    if (checkCreateTryAndBuyCloudCoupons.Any(x => string.IsNullOrEmpty(x.ResultCode)))
                    {
                        checkResult.AddRange(
                            model.CheckCreateTryAndBuyCloudCoupon(
                                checkCreateTryAndBuyCloudCoupons.Where(x => string.IsNullOrEmpty(x.ResultCode)).ToList()));
                    }

                }
                catch (Exception ex)
                {
                    response.SetMessageCode(MessageCodesCloud.ERR_POST_CLOUD_COUPONS_FAILED_GENERIC);
                    response.ExceptionMessage = ex.Message;
                    return response;
                }

                checkResult.ForEach(res => {
                    var checkCreateTryAndBuyCloudCoupon =
                        checkCreateTryAndBuyCloudCoupons.Single(x => x.RequestIndex == res.RequestIndex);
                    checkCreateTryAndBuyCloudCoupon.ResultCode = res.ResultCode;
                });
            }
            else
            {
                checkCreateTryAndBuyCloudCoupons.Where(x => string.IsNullOrEmpty(x.ResultCode)).ToList().ForEach(x => x.ResultCode = "1");
            }


            // mapping result to incoming requests
            cloudCouponRequest.CouponRequestItems.ForEach(item => {
                var wfParam = new PostCloudCouponRequestItemWfParam
                {
                    Amount = item.Amount,
                    Applicant = item.Applicant,
                    EmailAddress = item.EmailAddress,
                    ExternalRequestID = item.ExternalRequestID,
                    Language = item.Language,
                    MobileNumber = item.MobileNumber,
                    Operator = item.Operator,
                    RequestDate = item.RequestDate,
                    RequestIndex = item.RequestIndex,
                    RootCompanyPrefixCode = item.RootCompanyPrefixCode,
                    VatNumberTaxID = item.VatNumberTaxID,
                    VoucherCode = item.VoucherCode
                };

                var itemResponse = checkCreateTryAndBuyCloudCoupons.SingleOrDefault(x => x.RequestIndex == item.RequestIndex);
                if (itemResponse != null)
                {
                    wfParam.ResultCode = itemResponse.ResultCode;
                }
                wfParams.Add(wfParam);
            });

            // if coupons have to be generated and sent
            if (cloudCouponRequest.GenerateAndSend)
            {

                try
                {
                    var wfResponse = ExecuteWorkflow<List<PostCloudCouponRequestItemWfParam>, List<PostCloudCouponRequestItemWfParam>>(wfParams);
                    if (wfResponse != null)
                    {
                        if (wfResponse.Success)
                        {
                            wfResult = wfResponse.Body;
                        }
                        else
                        {
                            response.SetMessageCode(MessageCodesCloud.ERR_POST_CLOUD_COUPONS_FAILED_GENERIC);
                            return response;
                        }
                    }
                    else
                    {
                        response.SetMessageCode(MessageCodesCloud.ERR_POST_CLOUD_COUPONS_FAILED_GENERIC);
                        return response;
                    }

                }
                catch (Exception ex)
                {
                    response.SetMessageCode(MessageCodesCloud.ERR_POST_CLOUD_COUPONS_FAILED_GENERIC);
                    response.ExceptionMessage = ex.Message;
                    return response;
                }
            }
            else
            {
                wfResult = wfParams;
            }

            response.Body = wfResult.Select(x => new ReadModel.PostCloudCouponResponse
            {
                RequestIndex = x.RequestIndex,
                ResultCode = x.ResultCode, // map code
                VoucherCode = x.VoucherCode

            }).ToList();
            response.Success = true;

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.FreeTrialCloudCouponResult> GetFreeTrialCloudCoupon(bool validate)
        {
            var technoCloudReadModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            ApiResponse<ReadModel.FreeTrialCloudCouponResult> response = new ApiResponse<ReadModel.FreeTrialCloudCouponResult>()
            {
                Success = true,
                Body = new ReadModel.FreeTrialCloudCouponResult(),
            };

            var cloudComputingList = technoCloudReadModel.GetCloudComputingByIdLogin(UserContext.IDLoginTechnorail.Value);

            if (response.Success && cloudComputingList.Any())
            {
                var freeTrialCouponConstraintsValidator = new FreeTrialCouponConstraintsValidator(this);
                if (!validate)
                    freeTrialCouponConstraintsValidator.Validate(cloudComputingList);
            }

            response.Body = getCouponDataForCurrentUser();

            return response;
        }

        private ReadModel.FreeTrialCloudCouponResult getCouponDataForCurrentUser()
        {
            var userIsACompany = isLoggedUserACompany();

            var cloudStartConfigKey = userIsACompany ? OrderHelper.CLOUDSTART_PRODUCTCODE_COMPANY : OrderHelper.CLOUDSTART_PRODUCTCODE_USER;
            var cloudStartProductCode = ConfigurationManager.AppSettings[cloudStartConfigKey];

            decimal autoRenew = 0;
            decimal.TryParse(ConfigurationManager.AppSettings[cloudStartProductCode + "_AutoRenewDefault"], out autoRenew);

            decimal autoTopUp = 0;
            decimal.TryParse(ConfigurationManager.AppSettings[cloudStartProductCode + "_AutoTopUpDefault"], out autoTopUp);

            var freeTrialCouponData = new ReadModel.FreeTrialCloudCouponResult()
            {
                IsCompaniesCoupon = userIsACompany,
                AutoRenewDefault = autoRenew,
                AutoTopUpDefault = autoTopUp,
                MandatoryAutorenew = true
            };

            return freeTrialCouponData;
        }

        private bool isLoggedUserACompany()
        {
            var customerReadInterface = new CUST_ReadModelInterface(UserContext);
            var anagraficaUser = customerReadInterface.GetAnagraficaByIDAnagrafica(UserContext.IDAnagraficaTechnorail.Value);
            bool loggedUserIsACompany = false;
            if (anagraficaUser.FlagAzPr.HasValue)
            {
                loggedUserIsACompany = anagraficaUser.FlagAzPr.Value;
            }

            return loggedUserIsACompany;
        }

        [HttpGet]
        public ApiResponse<ReadModel.ZeroCreditCloudCouponResult> GetZeroCreditCoupon()
        {
            var technoCloudReadModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            ApiResponse<ReadModel.ZeroCreditCloudCouponResult> response = new ApiResponse<ReadModel.ZeroCreditCloudCouponResult>()
            {
                Success = true,
                Body = new ReadModel.ZeroCreditCloudCouponResult(),
            };

            // var idLogin = commReadModel.GetIDLoginByLogin(login);
            var cloudComputingList = technoCloudReadModel.GetCloudComputingByIdLogin(UserContext.IDLoginTechnorail.Value);

            if (response.Success && cloudComputingList.Any())
            {
                var zeroCreditCouponConstraintsValidator = new ZeroCreditCouponConstraintsValidator(this);
                zeroCreditCouponConstraintsValidator.Validate(cloudComputingList);
            }

            response.Body = getCouponZeroCredit();

            return response;
        }

        private ReadModel.ZeroCreditCloudCouponResult getCouponZeroCredit()
        {
            var couponConfigKey = "ZeroCreditCouponCode";
            var couponCode = ConfigurationManager.AppSettings[couponConfigKey];


            var zeroCreditCouponData = new ReadModel.ZeroCreditCloudCouponResult()
            {
                CouponCode = couponCode,
                CouponValue = GetCloudCoupon(couponCode).Body.Value,
            };

            return zeroCreditCouponData;
        }

    }
}