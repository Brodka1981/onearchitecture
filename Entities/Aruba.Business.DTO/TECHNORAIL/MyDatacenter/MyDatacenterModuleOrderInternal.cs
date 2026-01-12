using Aruba.Business.DTO.Enums;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Business.DTO
{
    public class MyDatacenterModuleOrderInternal
    {
        public string BrandCode { get; set; }
        public string CompanyCode { get; set; }

        public int? ServiceID { get; set; }

        public int? LoginID { get; set; }
        public int? CustomerID { get; set; }

        public string ModuleName { get; set; }
        public string CustomName { get; set; }

        public int? PaymentID { get; set; }

        public int Duration { get; set; }

        public bool? SendMail { get; set; }

        public string VoucherCode { get; set; }

        public bool IsExistingService
        {
            get
            {
                var result = this.ServiceID.HasValue ? true : false;
                return result;
            }
        }

        public FirstOrderPriceList FirstOrderPriceList { get; set; }

        public MyDatacenterModuleType ModuleType { get; set; }

        public List<OrderElement> OrderElements { get; set; }

        public List<LegalContractSignature> ContractSignatures { get; set; }

        public MyDatacenterModuleOrderInternal() 
        {
            ContractSignatures = new List<LegalContractSignature>();
            OrderElements = new List<OrderElement>();
            CustomName = "";
        }

        public MyDatacenterModuleOrderInternal(MyDatacenterModuleOrder order, List<LegalContractSignature> contractSignatures, int? loginID, int? customerCode, string companyCode, string brandCode, int? paymentID, FirstOrderPriceList firstOrderPriceList = null, string voucherCode = "")
        {
            BrandCode = brandCode;
            ServiceID = order.ServiceID;
            CustomName = order.CustomName;
            PaymentID = paymentID;
            Duration = order.Duration;
            ModuleType = order.ModuleType;
            OrderElements = order.OrderElements;
            CustomerID = customerCode.Value;
            CompanyCode = companyCode;
            ContractSignatures = contractSignatures;
            VoucherCode = voucherCode;
            LoginID = loginID;

            if (firstOrderPriceList != null) {
                FirstOrderPriceList = firstOrderPriceList;
            }
        }

        public CustomerOrderInternal MapToCustomerOrderInternal()
        {
            var result = new CustomerOrderInternal()
            {
                OrderCustomerIdentities = null,
                OwnerData = null,
                OwnerDataLegalRepresentative = null,
                Order = this.MapToInternalOrder()
            };

            return result;
        }

        public OrderInternal MapToInternalOrder()
        {
            var result = new OrderInternal()
            {
                CustomerCode = this.CustomerID.ToString(),
                CompanyCode = this.CompanyCode,
                BrandCode = this.BrandCode,
                ContractSignatures = this.ContractSignatures,
                IsRenewal = this.ServiceID.HasValue,
                OrderElements = new List<OrderElementInternal>()
            };

            if (this.OrderElements != null && this.OrderElements.Any())
            {
                result.OrderElements = this.OrderElements.Select(el => new OrderElementInternal()
                {
                    ElementNumber = el.ElementNumber,
                    ParentElementNumber = el.ParentElementNumber,
                    Periods = Duration,
                    ProductCode = el.ProductCode,
                    ProductVariantCode = el.ProductVariantCode,
                    ProvisioningParameters = el.ProvisioningParameters,
                    Quantity = el.Quantity
                }).ToList();
            }


            return result;
        }
    }

    public class FirstOrderPriceList
    {
        public string Code { get; private set; }
        public string CustomConfigurationCode { get; private set; }
        public bool IsCustom => !string.IsNullOrEmpty(CustomConfigurationCode);

        public FirstOrderPriceList(string code, string customConfigurationCode = null)
        {
            Code = code;
            CustomConfigurationCode = customConfigurationCode;
        }
    }

}
