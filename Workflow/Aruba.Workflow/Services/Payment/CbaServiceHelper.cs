using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel.TECHNORAIL.Services;
using Aruba.Interfaces.Common;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CBASEC_ServiceReference;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using Aruba.Interfaces.Common.Extensions;

namespace Aruba.Workflow.Services.Payment
{
    public class CbaServiceHelper : IDisposable
    {
        private readonly CBA_ServiceClient cbaService;

        public CbaServiceHelper()
        {
            cbaService = ServiceManager.Get_CBASEC_ServiceClient();
        }

        public void Dispose()
        {
            Dispose(true);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (cbaService != null)
                    cbaService.Close();
            }
        }

        public void SetQueueCbaAutopay(BaseServiceRenewItem itemToRenew, UserContext userContext = null)
        {
            var setQueueCbaRequest = new SetQueueCBAAutopay_Request();
            //if Provider is CLOUD || CLOUD_RSCST then UserType_ID is 4 and we login with ProviderLogin
            setQueueCbaRequest.UserType_ID = userContext != null && userContext.IsCloudUser() ? 4 : 0;
            setQueueCbaRequest.User_Login = userContext != null && userContext.IsCloudUser() ? userContext.ProviderLogin : itemToRenew.Login;
            setQueueCbaRequest.Company_ID = itemToRenew.CompanyId;
            setQueueCbaRequest.User_IPAddress = GetIpAddress();

            ServiceReferences.CBASEC_ServiceReference.Order order = null;
            if (itemToRenew.DeviceType == (int) Aruba.Business.DTO.Enums.DeviceType.WalletArubaCloud)
            {
                var walletPaymentMandatoryFields = CbaServiceHelper.GetWalletPaymentMandatoryFields(itemToRenew.IDOrdine.ToString(), (ServiceType) itemToRenew.ServiceType);

                if (order == null)
                {
                    order = new ServiceReferences.CBASEC_ServiceReference.Order();
                }

                if (order.ArubaCloudInfo == null)
                {
                    order.ArubaCloudInfo = new ArubaCloudInfo();
                }

                order.ArubaCloudInfo.productName = walletPaymentMandatoryFields.ProductName;
                order.ArubaCloudInfo.dataCenter = walletPaymentMandatoryFields.DataCenter;
                order.ArubaCloudInfo.resourceCode = walletPaymentMandatoryFields.ResourceCode;
            }

            setQueueCbaRequest.Request_Data = new SetQueueCBAAutopay_RequestData()
            {
                Amount = itemToRenew.DeviceType == (int)DeviceType.WalletArubaCloud && itemToRenew.TotalNetAmount.HasValue ? itemToRenew.TotalNetAmount.Value : itemToRenew.TotalGrossAmount,
                Currency = Currency.EURO,
                Provider = GetCbaProvider(itemToRenew.DeviceType),
                Device = GetCbaDevice(itemToRenew.DeviceType),
                Device_ID = itemToRenew.DeviceID,
                Description = string.Format("Queue Order {0}", itemToRenew.IDOrdine),
                OrderId = itemToRenew.IDOrdine.ToString(CultureInfo.InvariantCulture),
                ProductTypeId = itemToRenew.ProductType,
                RetryUntilDate = itemToRenew.RetryUntilDate,
                Customer = userContext != null && userContext.IsCloudResellerCustomerUser() ? null : GetCBASECCustomerInfo(itemToRenew.CustomerInfo),
                CustomInfo = itemToRenew.CustomInfo,
                Order = order
            };

            if (itemToRenew.DaysOfSeniority.HasValue)
            {
                setQueueCbaRequest.Request_Data.FraudFields = new FraudFields()
                {
                    UserData = new List<FraudFieldsUserData>()
                    {
                        new FraudFieldsUserData()
                        {
                            Key = "DaysOfSeniority",
                            Value = itemToRenew.DaysOfSeniority.ToString()
                        }
                    }.ToArray()
                };    
            }

            setQueueCbaRequest.Request_Data.Hash = Hash_SetQueueCBAAutopay_Request(setQueueCbaRequest);
            
            var setCbaQueueResults = cbaService.SetQueueCBAAutopay(setQueueCbaRequest);
            if (setCbaQueueResults == null || !setCbaQueueResults.Result_Data.Success || setCbaQueueResults.Result_Data.Result != CBA_Result_Data.Response_Result.Success)
            {
                var error = string.Format("SetQueueCBAAutopay result: {0}", setCbaQueueResults.Result_Data.Message);
                throw new CBAException(error);
            }
        }

        public void AutopayWithSdd(BaseServiceRenewItem itemToRenew)
        {
            var payRequest = new Pay_Request();
            payRequest.UserType_ID = 0;
            payRequest.User_Login = itemToRenew.Login;
            payRequest.Company_ID = itemToRenew.CompanyId;
            payRequest.User_IPAddress = GetIpAddress();

            payRequest.Request_Data = new Pay_RequestData()
            {
                Amount = itemToRenew.TotalGrossAmount,
                Currency = Currency.EURO,
                Provider = GetCbaProvider(itemToRenew.DeviceType),
                Device = GetCbaDevice(itemToRenew.DeviceType),
                Device_ID = itemToRenew.DeviceID,
                Description = string.Format("Autopay Order {0}", itemToRenew.IDOrdine),
                OrderId = itemToRenew.IDOrdine.ToString(CultureInfo.InvariantCulture),
                ProductTypeId = itemToRenew.ProductType,
                Customer = GetCBASECCustomerInfo(itemToRenew.CustomerInfo),
                CustomInfo = itemToRenew.CustomInfo,
                CardPaymentMethodSpecificInput = new CardPaymentMethodSpecificInput
                {
                    IsAutomaticPayment = true
                }
            };

            if (itemToRenew.DaysOfSeniority.HasValue)
            {
                payRequest.Request_Data.FraudFields = new FraudFields()
                {
                    UserData = new List<FraudFieldsUserData>()
                    {
                        new FraudFieldsUserData()
                        {
                            Key = "DaysOfSeniority",
                            Value = itemToRenew.DaysOfSeniority.ToString()
                        }
                    }.ToArray()
                };
            }

            var payResult = cbaService.Pay(payRequest);
            if (payResult == null || !payResult.Result_Data.Success || payResult.Result_Data.Result != CBA_Result_Data.Response_Result.Success)
            {
                var error = string.Format("Pay result: {0}", payResult.Result_Data.Message);
                throw new CBAException(error);
            }
        }

        public void EnqueueAutopay(BaseServiceRenewItem itemToRenew, UserContext userContext = null)
        {
            switch (itemToRenew.DeviceType)
            {
                case (int)DeviceType.Sdd:
                    AutopayWithSdd(itemToRenew);
                    break;

                default:
                    SetQueueCbaAutopay(itemToRenew, userContext);
                    break;
            }
        }

        public void Validate(BaseServiceRenewItem itemToRenew, UserContext userContext = null)
        {
            CheckLogin(itemToRenew, userContext);
            ValidateDevice(itemToRenew);
        }

        private static Device GetCbaDevice(int deviceTypeId)
        {
            Device result;
            switch (deviceTypeId)
            {
                case (int)DeviceType.CreditCard:
                    result = Device.CREDITCARD;
                    break;
                case (int)DeviceType.PayPal:
                    result = Device.ACCOUNT;
                    break;
                case (int)DeviceType.Ingenico:
                    result = Device.CREDITCARD;
                    break;
                case (int)DeviceType.Sdd:
                    result = Device.MANDATE;
                    break;
                case (int)DeviceType.WalletArubaCloud:
                    result = Device.WALLET;
                    break;
                default:
                    throw new System.Exception(string.Format("Device Type ID ({0}) not recognized", deviceTypeId));
            }
            return result;
        }

        private static ServiceReferences.CBASEC_ServiceReference.Provider GetCbaProvider(int deviceTypeId)
        {
            ServiceReferences.CBASEC_ServiceReference.Provider result;
            switch (deviceTypeId)
            {
                case (int)DeviceType.CreditCard:
                    result = ServiceReferences.CBASEC_ServiceReference.Provider.SELLA;
                    break;
                case (int)DeviceType.PayPal:
                    result = ServiceReferences.CBASEC_ServiceReference.Provider.PAYPAL;
                    break;
                case (int)DeviceType.Ingenico:
                    result = ServiceReferences.CBASEC_ServiceReference.Provider.INGENICO;
                    break;
                case (int)DeviceType.Sdd:
                    result = ServiceReferences.CBASEC_ServiceReference.Provider.FABRICK;
                    break;
                case (int)DeviceType.WalletArubaCloud:
                    result = ServiceReferences.CBASEC_ServiceReference.Provider.ARB_CLOUD;
                    break;
                default:
                    throw new Exception(string.Format("Device Type ID ({0}) not recognized", deviceTypeId));
            }
            return result;
        }

        private string GetIpAddress()
        {
            return Dns.GetHostEntry(Dns.GetHostName()).AddressList.First(x => x.AddressFamily == AddressFamily.InterNetwork).ToString();
        }

        private void ValidateDevice(BaseServiceRenewItem itemToRenew)
        {
            var response = cbaService.GetDeviceInfo(new GetDeviceInfo_Request
            {
                User_IPAddress = GetIpAddress(),
                Company_ID = itemToRenew.CompanyId,
                Provider = GetCbaProvider(itemToRenew.DeviceType),
                Device = GetCbaDevice(itemToRenew.DeviceType),
                Device_ID = itemToRenew.DeviceID
            });

            if  (response.Result_Data.Result == CBA_Result_Data.Response_Result.Failed)
            {
                    var excMessage = string.Format("Errore GetDeviceInfo, device:{0} in CBA: Code {1} - Message: {2}",
                            itemToRenew.DeviceID, response.Result_Data.Code, response.Result_Data.Message);
                    throw new ApplicationException(excMessage);
            }
            else if (response.Device == null)
            {
                var message = string.Empty;

                switch (itemToRenew.DeviceType)
                {
                    case (int)DeviceType.PayPal:
                        message = string.Format("Errore al DeviceID {0} corrispondono 0 PayPal agreement su CBA", itemToRenew.DeviceID);
                        break;
                    case (int)DeviceType.CreditCard:
                        message = string.Format("Errore al DeviceID {0} corrispondono 0 Credit Card su CBA", itemToRenew.DeviceID);
                        break;
                    case (int)DeviceType.Ingenico:
                        message = string.Format("Errore al DeviceID {0} corrispondono 0 Ingenico Account su CBA", itemToRenew.DeviceID);
                        break;
                    case (int)DeviceType.Sdd:
                        message = string.Format("Errore al DeviceID {0} corrispondono 0 SDD Mandates su CBA", itemToRenew.DeviceID);
                        break;
                    default:
                        message = "DeviceType not supported:" + itemToRenew.DeviceType;
                        break;
                }

                throw new CBAException(message);
            }
        }

        private void CheckLogin(BaseServiceRenewItem item, UserContext userContext = null)
        {
            //if Provider is CLOUD || CLOUD_RSCST then UserType_ID is 4 and we login with ProviderLogin
            var login = userContext != null && userContext.IsCloudUser() ? userContext.ProviderLogin : item.Login;
            var accountValidationResult = CbaAccountStatus.LoginNotExists;

            var request = new CheckAccount_Request();
            request.Company_ID = item.CompanyId;
            request.UserType_ID = userContext != null && userContext.IsCloudUser() ? 4 : 0;
            request.User_Login = login;
            request.User_IPAddress = GetIpAddress();

            var response = cbaService.CheckAccount(request);
            if (response != null && response.Result_Data.Success)
            {
                accountValidationResult = (CbaAccountStatus)Enum.Parse(typeof(CbaAccountStatus), response.Result_Data.Code.ToString());

                if (accountValidationResult != CbaAccountStatus.Valid)
                {
                    if (accountValidationResult == CbaAccountStatus.AccountDisabled)
                    {
                        throw new CBAException(string.Format("Account disabled for login {0}", login));
                    }
                    else if (accountValidationResult == CbaAccountStatus.LoginNotExists)
                    {
                        throw new CBAException(string.Format("Login {0} not exists", login));
                    }
                    else if (accountValidationResult == CbaAccountStatus.InvaliduserType)
                    {
                        throw new CBAException(string.Format("Invalid user type for login {0}", login));
                    }
                    else if (accountValidationResult == CbaAccountStatus.LoginDisabled)
                    {
                        throw new CBAException(string.Format("Login {0} disabled", login));
                    }
                    else
                    {
                        throw new CBAException(string.Format("CBA Account not valid:", accountValidationResult));
                    }
                }
            }
            else
            {
                var excMessage = string.Format("Errore CheckLogin, login:{0} in CBA: Code {1} - Message: {2}",
                            login, response.Result_Data.Code, response.Result_Data.Message);
                throw new CBAException(excMessage);
            }
        }

        private string Hash_SetQueueCBAAutopay_Request(SetQueueCBAAutopay_Request request)
        {
            var stringToHash = new StringBuilder();
            stringToHash.Append(request.Company_ID);
            stringToHash.Append(request.UserType_ID);
            stringToHash.Append(request.User_Login);
            stringToHash.Append(request.User_IPAddress);
            stringToHash.Append(request.Request_Data.Device);
            stringToHash.Append(request.Request_Data.Device_ID);
            stringToHash.Append(request.Request_Data.OrderId);
            stringToHash.Append(request.Request_Data.Amount);
            stringToHash.Append(request.Request_Data.Description);
            stringToHash.Append(request.Request_Data.ProductTypeId);
            stringToHash.Append(request.Request_Data.Currency);
            if (request.Request_Data.RetryUntilDate.HasValue)
            {
                stringToHash.Append(request.Request_Data.RetryUntilDate.Value.ToString("ddMMyyyy"));
            }

            return this.Hash(stringToHash.ToString());
        }

        private string Hash(string text)
        {
            using (var alg = SHA512.Create())
            {
                alg.ComputeHash(Encoding.UTF8.GetBytes(text));
                return BitConverter.ToString(alg.Hash).Replace("-", string.Empty);
            }
        }        

        public Customer GetCBASECCustomerInfo(Business.ReadModel.CustomerInfo customerInfo)
        {
            //Check for services that have never had this property setted.
            if (customerInfo == null)
                return null;

            var customer = new Aruba.ServiceReferences.CBASEC_ServiceReference.Customer()
            {
                MerchantCustomerId = customerInfo.CustomerCode,
            };

            if (customerInfo.ContactData != null)
            {
                customer.ContactDetails = new ServiceReferences.CBASEC_ServiceReference.ContactDetails()
                {
                    EmailAddress = customerInfo.ContactData.Email,
                };

                customer.BillingAddress = new ServiceReferences.CBASEC_ServiceReference.Address()
                {
                    City = customerInfo.ContactData.City,
                    Zip = customerInfo.ContactData.ZipCode,
                    Street = customerInfo.ContactData.StreetAddress,
                    HouseNumber = customerInfo.ContactData.StreetNumber,
                    CountryCode = customerInfo.ContactData.CountryCode,
                };

                customer.PersonalInformation = new ServiceReferences.CBASEC_ServiceReference.PersonalInformation()
                {
                    Name = new ServiceReferences.CBASEC_ServiceReference.PersonalName()
                    {
                        FirstName = customerInfo.ContactData.FirstName,
                        Surname = customerInfo.ContactData.LastName
                    }
                };

                customer.CompanyInformation = new ServiceReferences.CBASEC_ServiceReference.CompanyInformation()
                {
                    Name = customerInfo.ContactData.BusinessName,
                };
            }

            return customer;
        }

        public string GetDeviceDescription(BaseServiceRenewItem item)
        {
            CheckLogin(item);            
            var response = cbaService.GetDeviceInfo(new GetDeviceInfo_Request
            {
                User_IPAddress = GetIpAddress(),
                Company_ID = item.CompanyId,
                Provider = GetCbaProvider(item.DeviceType),
                Device = GetCbaDevice(item.DeviceType),
                Device_ID = item.DeviceID,
            });

            if (!response.Result_Data.Success
                || response.Result_Data.Result.Equals(CBA_Result_Data.Response_Result.Failed))
                throw new ApplicationException(
                    string.Format("Error GetDeviceInfo, Device:{0} in CBA: Code {1} - Message: {2}",
                        item.DeviceID, 
                        response.Result_Data.Code, 
                        response.Result_Data.Message)
                    );            
            if (response.Device == null)            
                throw new CBAException(string.Format("Errore al DeviceID {0} corrispondono 0 device su CBA", item.DeviceID));                            
            
            return response.Device.Description;
        }

        public DeviceType GetDevice(int deviceTypeId)
        {            
            switch (deviceTypeId)
            {
                case (int)DeviceType.CreditCard: return DeviceType.CreditCard;
                case (int)DeviceType.PayPal: return DeviceType.PayPal;
                case (int)DeviceType.Ingenico: return DeviceType.Ingenico;
                case (int)DeviceType.Sdd: return DeviceType.Sdd;
                default:
                    throw new Exception(string.Format("Device Type ID ({0}) not recognized", deviceTypeId));
            }
            
        }

        #region Wallet Payments mandatory fields

        private static class MyDC_ConfigManager
        {
            public static string ProductName { get { return ConfigurationManager.AppSettings["CBA_PAYMENT_SERVICES_MYDC_PRODUCTNAME"]; } }
            public static string Datacenter { get { return ConfigurationManager.AppSettings["CBA_PAYMENT_SERVICES_MYDC_DATACENTER"]; } }
        }


        public class WalletPaymentMandatoryFields
        {
            public string ProductName { get; set; }
            public string DataCenter { get; set; }
            public string ResourceCode { get; set; }

        }

        /// <summary>
        /// Get CBA/CBASEC payment requests Wallet mandatory fields
        /// </summary>
        /// <returns></returns>
        /// <remarks>The fields ProductName, ResourceCode and DataCenter are mandatory for Wallet payments</remarks>
        public static WalletPaymentMandatoryFields GetWalletPaymentMandatoryFields(string orderId, Business.DTO.Enums.ServiceType serviceType)
        {
            //Rescue from setting values from config based on ServiceType and Main Articles Id check
            switch (serviceType)
            {
                #region MyDC case
                case Business.DTO.Enums.ServiceType.DedicatedServer:
                case Business.DTO.Enums.ServiceType.ServerDedicatiBoxStorage:
                case Business.DTO.Enums.ServiceType.ServerDedicatiFirewall:
                case Business.DTO.Enums.ServiceType.ServerDedicatiSwitch:
                case Business.DTO.Enums.ServiceType.ServerDedicatiCloudBackup:
                    return new WalletPaymentMandatoryFields {

                        DataCenter = MyDC_ConfigManager.Datacenter,
                        ProductName = MyDC_ConfigManager.ProductName,
                        ResourceCode = orderId,
                    };
                #endregion MyDC case
                default:
                    throw new NotImplementedException($"Payment with Wallet not allowed: Not implemented use case for ServiceType {serviceType} in order to set Order.ArubaCloudInfo parameters: ProductName, ResourceCode and DataCenter with the right values.");
            }
        }

        #endregion Wallet Payments mandatory fields
    }
}