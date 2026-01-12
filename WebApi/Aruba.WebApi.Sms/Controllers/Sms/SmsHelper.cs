using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Common;

namespace Aruba.WebApi.Sms.Controllers.Sms
{
    public static class SmsHelper
    {
        const string ProfileIdParameterName = "SmsProfileId";
        public static SmsOrder MapCustomerOrderToSmsOrder(CustomerOrder order, UserContext userContext)
        {
            SmsOrder result = null;

            if (order != null && order.Order != null && order.Order.OrderElements != null)
            {
                OrderElement packetElement = order.Order.OrderElements.FirstOrDefault();
                if (packetElement != null)
                {
                    int? profileId = null;
                    string profileParameterValue = packetElement.ProvisioningParameters.Where(param => param.ParameterName.ToUpperInvariantSmart() == ProfileIdParameterName.ToUpperInvariantSmart()).Select(param => param.ParameterValue).FirstOrDefault();
                    if (!string.IsNullOrWhiteSpace(profileParameterValue))
                    {
                        int parsedProfileId;
                        if (int.TryParse(profileParameterValue, out parsedProfileId))
                        {
                            profileId = parsedProfileId;
                        }
                    }

                    result = new SmsOrder
                    {
                        CustomerId = Convert.ToInt32(order.Order.CustomerCode),
                        Login = userContext.UserName,
                        CompanyCode = order.Order.CompanyCode,
                        BrandCode = order.Order.BrandCode,
                        ProductCode = packetElement.ProductCode,
                        SmsProfileId = profileId
                    };
                }
            }
            result.CustomerInvoiceIdentity = order.CustomerInvoiceIdentity;
            return result;
        }
    }
}