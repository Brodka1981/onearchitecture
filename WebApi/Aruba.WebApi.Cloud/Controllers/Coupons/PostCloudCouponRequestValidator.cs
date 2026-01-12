using System.Collections.Generic;
using System.Text.RegularExpressions;
using Aruba.Business.DTO;
using Aruba.Utils;

namespace Aruba.WebApi.Cloud.Controllers.Coupons
{
    public static class PostCloudCouponRequestValidator
    {
        public static string Validate(PostCloudCouponRequestItem request, List<string> rootCompanyPrefixCodes)
        {
            var result = "";

            if (!string.IsNullOrEmpty(request.RootCompanyPrefixCode) && request.Amount <= 0)
            {
                result = "5 - Amount";
            }
            if (!new Regex("^[A-Za-z0-9]{1,10}$").IsMatch(request.RootCompanyPrefixCode) || !rootCompanyPrefixCodes.Contains(request.RootCompanyPrefixCode))
            {
                result = "5 - RootCompanyPrefixCode";
            }
            if (string.IsNullOrEmpty(request.MobileNumber) || !new Regex(@"^\+\d{1,5}\d{5,20}$").IsMatch(request.MobileNumber))
            {
                result = "5 - MobileNumber";
            }
            if (string.IsNullOrEmpty(request.Language) || !new Regex("^[A-Za-z]{2}$").IsMatch(request.Language))
            {
                result = "5 - Language";
            }
            if (string.IsNullOrEmpty(request.EmailAddress) || !ValidationHelper.IsValidEmailAddress(request.EmailAddress))
            {
                result = "5 - EmailAddress";
            }
            return result;
        }
    }
}