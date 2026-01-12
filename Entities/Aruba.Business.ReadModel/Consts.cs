using Aruba.Business.ReadModel.Enums;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public static class Consts
    {
        public static class PaymentTypeCodes
        {
            public const string CreditCard = "CREDITCARD";
            public const string CreditCard_Short = "CC";
            public const string PayPal = "PAYPAL";
            public const string PayPal_Short = "PP";
            public const string WireTransfer = "WIRETRANSFER";
            public const string NonPrecompiledPaymentSlip = "NonPrecompiledPaymentSlip";
            public const string PrecompiledPaymentSlip = "PrecompiledPaymentSlip";
            public const string Ingenico = "INGENICO";
            public const string Ingenico_Short = "ING";
        }

        public static class OrderCodes
        {
            public const string MainCategoryCode = "DATACENTER";
        }

        public static class ProductFamilyCodes
        {
            public const string DataCenterCode = "datacenter";
            public const string MyDataCenterCode = "myDataCenter";
            public const string Office365Code = "office365";
            public const string CommercialContractCode = "customer";
            public const string CloudCode = "cloud";
			public const string SmsProfileCode = "sms";
			public const string RdnsCode = "rdns";
            public const string ConnectivityCode = "connectivity";

            public static Dictionary<ServiceTypes, string> DataCenterProducts = new Dictionary<ServiceTypes, string>
              {
                  { ServiceTypes.DedicatedServer, "DedicatedServers" },
                  { ServiceTypes.Housing, "Housings" },
                  { ServiceTypes.ServerGroup, "ServerGroups" },
				  { ServiceTypes.Rdns, "Rdns" },
                  { ServiceTypes.CommercialContract, "contracts" },
              };

            public static Dictionary<ServiceTypes, string> MyDataCenterProducts = new Dictionary<ServiceTypes, string>
              {
                  { ServiceTypes.Housing, "Housings" },
                  { ServiceTypes.MyDatacenterModule, "MyDatacenterModule" },
                  { ServiceTypes.MyDatacenterProject, "MyDatacenterProject" },
                  { ServiceTypes.MyDatacenterEnterpriseServer, "MyDatacenterEnterpriseServer" },
                  { ServiceTypes.CommercialContract, "contracts" }
              };

            public static Dictionary<ServiceTypes, string> OfficeProducts = new Dictionary<ServiceTypes, string>
              {
                  { ServiceTypes.MSOffice, "Office365" }
              };                       

            public static Dictionary<ServiceTypes, string> SmsProfiles = new Dictionary<ServiceTypes, string>
              {
                  { ServiceTypes.Sms, "smsProfile" },
                  { ServiceTypes.SmsInActivation, "smsProfileInActivation" }
              };

            public static Dictionary<ServiceTypes, string> Clouds = new Dictionary<ServiceTypes, string>
              {
                  { ServiceTypes.Cloud, "cloud" },
                  { ServiceTypes.FlexibleCommercialContract, "flexContracts" }
              };

            public static Dictionary<ServiceTypes, string> Connectivities = new Dictionary<ServiceTypes, string>
              {
                  { ServiceTypes.ADSL, "adsl" },
                  { ServiceTypes.Fiber, "fiber" }
              };
        }
    }
}