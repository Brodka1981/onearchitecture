using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common.Extensions;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.CBA_ServiceReference;
using Aruba.Workflow.Services.Payment;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class OPPostDevicePayment : OperationBase<DTO.DevicePaymentInternal, DevicePaymentResult, NullWorkflowOperationValidator<DTO.DevicePaymentInternal>>
    {
        public override bool CanReverse => false;
        public override bool CanRetry => true;

        public OPPostDevicePayment(DTO.DevicePaymentInternal parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var cust_ReadModelInterface = new CUST_ReadModelInterface(UserContext);
                var comm_ReadModelInterface = new COMM_ReadModelInterface(UserContext);
                var technoComm_ReadModelinterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                var technorailServ_ReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

                var customInfo = new List<string>();
                if (this.Parameter.CustomInfo != null)
                {
                    customInfo.AddRange(this.Parameter.CustomInfo);
                }

                var cba_CompanyId = cust_ReadModelInterface.Get_CerberoCompanyId_By_CompanyCode(UserContext.CompanyCode);
                if (cba_CompanyId == null)
                {
                    throw new WorkflowOperationException(MessageCodesCompany.ERR_COMPANY_CERBERO_NOT_EXISTS);
                }

                var orderTotalInfo = technoComm_ReadModelinterface.GetOrderTotal(Parameter.OrderId.ToString());

                if (orderTotalInfo.PaymentId.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_ORDER_JUST_PAID.AddPar(Parameter.OrderId.ToString()));
                }

                var orderProductFamily = technorailServ_ReadModelInterface.GetProductFamilyByOrderId(Parameter.OrderId.ToString());

                DTO.Enums.ProductFamily? orderProductFamilyEnum = orderProductFamily != null ?
                    (DTO.Enums.ProductFamily)orderProductFamily.ServiceFamilyId :
                    (DTO.Enums.ProductFamily?)null;

                //There isn't curreciens codes in technorail "EUR" hard coded
                var cba_Currency = ServiceReferences.ServiceManager.Get_CBA_Currency_From_CurrencyCode("EUR");

                var companyPaymentType = default(CompanyPaymentType);
                var companyPaymentType_List = comm_ReadModelInterface.GetCompanyPaymentType(
                    UserContext.CompanyCode, true, Consts.PaymentTypeCodes.CreditCard, null, true).ToList();

                Device device;
                PaymentSchedule paymentSchedule = null;
                ServiceReferences.CBA_ServiceReference.Order order = null;

                if (Parameter.DeviceType == DTO.Enums.DeviceType.CreditCard ||
                    Parameter.DeviceType == DTO.Enums.DeviceType.Ingenico)
                {
                    device = Device.CREDITCARD;
                }
                else if (Parameter.DeviceType == DTO.Enums.DeviceType.Sdd)
                {
                    device = Device.MANDATE;

                    paymentSchedule = setPaymentScheduleForDatacenter();
                }
                else if (Parameter.DeviceType == DTO.Enums.DeviceType.WalletArubaCloud)
                {
                    device = Device.WALLET;

                    //Set mandatory fields ProductName, ResourceCode and DataCenter for payment with wallet
                    SetWalletMandatoryFields(ref order);
                }
                else
                {
                    device = Device.ACCOUNT;
                }

                if (companyPaymentType_List.Count == 1)
                {
                    companyPaymentType = companyPaymentType_List.Single();
                }
                else
                {
                    companyPaymentType = companyPaymentType_List
                        .Where(cpt => cpt.IsTokenizable).FirstOrDefault();
                }

                if (companyPaymentType == null)
                {
                    throw new WorkflowOperationException(
                        MessageCodesPayment.ERR_PAYMENT_POSTCREDITCARDPAYMENT_FAILED, "CompanyPaymentType not found");
                }

                var serializerSettings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Auto, MissingMemberHandling = MissingMemberHandling.Ignore };


                var pay_Request = new Pay_Request()
                {
                    Company_ID = cba_CompanyId.Value,
                    Correlation_ID = new Guid(this.ParentWorkflow.Message.RequestID),
                    User_IPAddress = this.ClientIP,
                    //if Provider is CLOUD || CLOUD_RSCST then UserType_ID is 4 and we login with ProviderLogin
                    UserType_ID = UserContext.IsCloudUser() ? 4 : 0,
                    User_Login = UserContext.IsCloudUser() ? UserContext.ProviderLogin : UserContext.UserName,
                    
                    User_Password = UserContext.IsCloudUser() ? null : this.Parameter.CerberoToken, 

                    Request_Data = new Pay_RequestData()
                    {
                        Amount = Parameter.DeviceType == DTO.Enums.DeviceType.WalletArubaCloud ? orderTotalInfo.TotalWithoutVat : orderTotalInfo.TotalWithVat, 
                        Currency = cba_Currency,
                        CustomInfo = customInfo.ToArray(),
                        Description = "Order Payment",
                        Device = device,
                        Provider = (Provider)Parameter.DeviceType,
                        ProductTypeId = orderProductFamily.ServiceFamilyId,
                        OrderId = this.Parameter.OrderId.ToString(),
                        Device_ID = this.Parameter.DeviceID,
                        Customer = UserContext.IsCloudResellerCustomerUser() ? null : cust_ReadModelInterface.GetCBACustomerInfo(orderTotalInfo.CustomerId), 
                        FraudFields = new FraudFields(),
                        CardPaymentMethodSpecificInput = new CardPaymentMethodSpecificInput()
                        {
                            ThreeDSecure = new ThreeDSecure()
                            {
                                RedirectionData = new RedirectionData()
                                {
                                    ReturnUrl = Parameter.ReturnURL
                                }
                            }
                        },
                        PaymentSchedule = paymentSchedule,
                        Order = order
                    }
                };

                //Get DaysOfSeniority
                int? daysOfSeniority = technoCustReadModelInterface.GetUserDaysOfSeniority(UserContext.UserName, orderProductFamilyEnum);
                if (daysOfSeniority.HasValue)
                {
                    pay_Request.Request_Data.FraudFields.UserData = new List<FraudFieldsUserData>()
                    {
                        new FraudFieldsUserData()
                        {
                            Key = "DaysOfSeniority",
                            Value = daysOfSeniority.ToString()
                        }
                    }.ToArray();

                }

                //RiskAssessmentOperationId
                if (!string.IsNullOrWhiteSpace(Parameter.RiskAssessmentOperationId))
                {
                    pay_Request.Request_Data.FraudFields.RiskAssessmentOperationId = Parameter.RiskAssessmentOperationId;
                }


                if (!string.IsNullOrEmpty(Parameter.PARes) && Parameter.ReferenceTransaction.HasValue)
                {
                    pay_Request.Request_Data.CardPaymentMethodSpecificInput = new CardPaymentMethodSpecificInput()
                    {
                        ThreeDSecure = new ThreeDSecure()
                        {
                            ExternalCardholderAuthenticationData = new ExternalCardholderAuthenticationData()
                            {
                                PARes = Parameter.PARes,
                                ReferenceTransaction = Parameter.ReferenceTransaction
                            }
                        }
                    };
                }

                var cba_ServiceClient = ServiceReferences.ServiceManager.Get_CBA_ServiceClient();
                var payCBACard_Response = cba_ServiceClient.Pay(pay_Request);

                this.Result = new DevicePaymentResult
                {
                    PaymentTransactionID = payCBACard_Response.CBA_Transation_ID.HasValue ? payCBACard_Response.CBA_Transation_ID.Value.ToString() : null,
                    PaymentState = payCBACard_Response.Result_Data.Success ? DevicePaymentResult.DevicePaymentState.Paid : DevicePaymentResult.DevicePaymentState.NotPaid
                };

                if (!payCBACard_Response.Result_Data.Success)
                {
                    if (payCBACard_Response.MerchantAction != null)
                    {
                        switch (payCBACard_Response.MerchantAction.ActionType)
                        {
                            case MerchantActionType.REDIRECT:
                                if (payCBACard_Response.MerchantAction.RedirectData != null)
                                {
                                    Result.RedirectURL = payCBACard_Response.MerchantAction.RedirectData.RedirectURL;
                                }
                                break;
                        }
                    }

                    //if (payCBACard_Response.Result_Data.Code == 90000)
                    //{
                    //    if (!object.Equals(payCBACard_Response.Result_Data.Message, null))
                    //    {
                    //        if (!payCBACard_Response.Result_Data.Message.Contains("Importo non disponibile"))
                    //            result.ResultDataCode = -1;
                    //        else
                    //            result.ResultDataCode = payCBACard_Response.Result_Data.Code;
                    //    }
                    //}
                    //else
                    //{
                    //    result.ResultDataCode = payCBACard_Response.Result_Data.Code;
                    //}
                    //if (!object.Equals(payCBACard_Response.Result_Data.Message, null))
                    //    Logger.LogError(string.Format("Errore su Pay: {0}. Code: {1}. DeviceID: {2}. OrderID: {3}", response.Result_Data.Message,
                    //        response.Result_Data.Code.ToString(), deviceId, orderId));
                }

            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_POSTCREDITCARDPAYMENT_FAILED)
                {
                    SystemException = e
                };
            }
        }

        /// <summary>
        /// Set CBA Pay Request Wallet mandatory fields
        /// </summary>
        /// <returns></returns>
        /// <remarks>The Order.ArubaCloudInfo property fields ProductName, ResourceCode and DataCenter are mandatory for Wallet payments</remarks>
        private void SetWalletMandatoryFields(ref ServiceReferences.CBA_ServiceReference.Order order)
        {
            var walletPaymentMandatoryFields = CbaServiceHelper.GetWalletPaymentMandatoryFields(Parameter.OrderId, Parameter.ServiceType);
            
            if(order == null)
            {
                order = new ServiceReferences.CBA_ServiceReference.Order();
            }

            if(order.ArubaCloudInfo == null)
            {
                order.ArubaCloudInfo = new ArubaCloudInfo();
            }

            order.ArubaCloudInfo.productName = walletPaymentMandatoryFields.ProductName;
            order.ArubaCloudInfo.dataCenter = walletPaymentMandatoryFields.DataCenter;
            order.ArubaCloudInfo.resourceCode = walletPaymentMandatoryFields.ResourceCode;
        }

        private PaymentSchedule setPaymentScheduleForDatacenter()
        {
            PaymentSchedule paymentSchedule = null;
            bool isRenew = false;
            var technoComm_ReadModelinterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            if (Parameter.OrderId.Contains("MO"))
            {
                var orderItemList = technoComm_ReadModelinterface.GetMultiorderdetail(Parameter.OrderId);

                if(orderItemList != null && orderItemList.Orders != null)
                {
                    var firstOrder = orderItemList.Orders.FirstOrDefault();
                    if (firstOrder != null && firstOrder.Items != null)
                    {
                        isRenew = firstOrder.Items.Any(i => i.IsRenew == true);
                    }
                }                
            }
            else
            {
                var orderItemList = technoComm_ReadModelinterface.GetOrderItemsByOrderID(Parameter.OrderId.ToInt());
                isRenew = orderItemList.Any(i => i.Renew == 1);
            }            

            if (Parameter.ServiceType == DTO.Enums.ServiceType.Housing || Parameter.ServiceType == DTO.Enums.ServiceType.DedicatedServer)
            {
                paymentSchedule = new PaymentSchedule()
                {
                    DaysAfterDueDate = isRenew ?
                                        ConfigurationManager.AppSettings["SDD_DaysAfterDueDate_Renew"].ToInt(3) :
                                        ConfigurationManager.AppSettings["SDD_DaysAfterDueDate_FirstPurchase_Upgrade"].ToInt(0),
                };
            }

            return paymentSchedule;
        }

        public override void Reverse()
        {

        }



    }
}
