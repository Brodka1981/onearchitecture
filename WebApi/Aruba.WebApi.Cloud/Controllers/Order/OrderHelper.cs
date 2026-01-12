using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using System;
using System.Configuration;
using System.Globalization;
using System.Linq;

namespace Aruba.WebApi.Cloud.Controllers.Order
{
    public static class OrderHelper
    {
        public const string CLOUDSTART_PRODUCTCODE_USER = "CloudStart_ProductCode_User";
        public const string CLOUDSTART_PRODUCTCODE_COMPANY = "CloudStart_ProductCode_Company";

        public static CloudOrder MapCustomerOrderToCloudOrder(CustomerOrder order)
        {
            if (order != null && order.Order != null && order.Order.OrderElements != null && order.Order.OrderElements.Any())
            {
                var orderElement = order.Order.OrderElements.FirstOrDefault();
                if (orderElement != null)
                {
                    OrderElementProvisioningParameter friendCodeProvPar = null;
                    OrderElementProvisioningParameter rechargeCredit = null;
                    OrderElementProvisioningParameter cloudCompanyId = null;
                    OrderElementProvisioningParameter cloudParentCompanyId = null;

                    if (orderElement.ProvisioningParameters != null && orderElement.ProvisioningParameters.Any())
                    {
                        friendCodeProvPar = orderElement.ProvisioningParameters.FirstOrDefault(pp => pp.ParameterName == "FRIEND_CODE");
                        rechargeCredit = orderElement.ProvisioningParameters.FirstOrDefault(pp => pp.ParameterName == "CLOUD_CREDIT_VALUE");
                        cloudCompanyId = orderElement.ProvisioningParameters.FirstOrDefault(pp => pp.ParameterName == "CLOUD_COMPANYID");
                        cloudParentCompanyId = orderElement.ProvisioningParameters.FirstOrDefault(pp => pp.ParameterName == "CLOUD_PARENT_COMPANYID");
                    }

                    var cloudOrder = new CloudOrder()
                    {
                        CustomerID = Convert.ToInt32(order.Order.CustomerCode),
                        FriendCode = friendCodeProvPar != null ? friendCodeProvPar.ParameterValue : null,
                        VoucherCode = order.Order.VoucherCode,
                        RechargeCredit = rechargeCredit != null ? Convert.ToDecimal(rechargeCredit.ParameterValue.Replace('.', ','), new CultureInfo("it-IT")) : 0,
                        UserType = Business.DTO.Enums.CloudComputingUserType.User,
                        SendMail = true,
                        RechargeCreditProductCode = orderElement.ProductCode,
                        CloudCompanyID = cloudCompanyId != null ? cloudCompanyId.ParameterValue.ToInt() : (int?)null,
                        CloudParentCompanyID = cloudParentCompanyId != null ? cloudParentCompanyId.ParameterValue.ToInt() : (int?)null,
                        CustomerInvoiceIdentity = order.CustomerInvoiceIdentity,
                        IsRedeemCouponOrder = (orderElement.ProductCode == ConfigurationManager.AppSettings.Get(CLOUDSTART_PRODUCTCODE_COMPANY) || orderElement.ProductCode == ConfigurationManager.AppSettings.Get(CLOUDSTART_PRODUCTCODE_USER))
                    };

                    return cloudOrder;
                }
            }

            return null;
        }

        public static CloudOrder MapResellerOrderCloudToCloudOrder(ResellerOrderCloud order)
        {
            var cloudOrder = MapCustomerOrderToCloudOrder(order);

            if (cloudOrder != null)
            {
                cloudOrder.CommitmentAdjustment = order.CommitmentAdjustment;
                cloudOrder.NoDiscount = order.NoDiscount;
                cloudOrder.Login = order.Login;

                if (order.ResellerInfo != null)
                {
                    cloudOrder.UserType = CloudComputingUserType.Reseller;
                    cloudOrder.ResellerInfo = order.ResellerInfo;
                }

                if (order.ResellerOwnerData != null)
                {
                    cloudOrder.ResellerOwnerData = order.ResellerOwnerData;
                }

                //Set configurations for RechargeContext
                if (order.RechargeContext == Business.DTO.Enums.CloudRechargeContext.EndUser)
                {
                    cloudOrder.SendMail = true;
                }
                else if (order.RechargeContext == Business.DTO.Enums.CloudRechargeContext.Business)
                {
                    cloudOrder.SendMail = false;
                }

                return cloudOrder;
            }

            return null;
        }

    }
}