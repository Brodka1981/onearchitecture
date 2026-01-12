using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class OPPostCreditCardPayment : OperationBase<DTO.CreditCardPaymentInternal, CreditCardPaymentResult, PostCreditCardPaymentValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPPostCreditCardPayment(DTO.CreditCardPaymentInternal parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var cust_ReadModelInterface = new CUST_ReadModelInterface(UserContext);
                var comm_ReadModelInterface = new COMM_ReadModelInterface(UserContext);

                var cba_CompanyId = cust_ReadModelInterface.Get_CerberoCompanyId_By_CompanyCode(UserContext.CompanyCode);
                if (cba_CompanyId == null)
                {
                    throw new WorkflowOperationException(MessageCodesCompany.ERR_COMPANY_CERBERO_NOT_EXISTS);
                }

                var cba_ServiceClient = ServiceReferences.ServiceManager.Get_CBA_ServiceClient();
                
                var order = comm_ReadModelInterface.GetOrders(orderCode: this.Parameter.OrderCode).OrderInfoList.Single();
                var cba_ProductTypeId = comm_ReadModelInterface.Get_ProductFamilyID_By_CategoryCode(order.MainCategoryCode);
                var cba_Currency = ServiceReferences.ServiceManager.Get_CBA_Currency_From_CurrencyCode(order.CurrencyCode);

                var companyPaymentType = default(CompanyPaymentType);
                var companyPaymentType_List = comm_ReadModelInterface.GetCompanyPaymentType(
                    UserContext.CompanyCode, true, Consts.PaymentTypeCodes.CreditCard, null, true).ToList();

                if (companyPaymentType_List.Count == 1)
                {
                    companyPaymentType = companyPaymentType_List.Single();
                }
                else
                {
                    companyPaymentType = companyPaymentType_List
                        .Where(cpt=>cpt.IsTokenizable).FirstOrDefault();
                }         
           
                if (companyPaymentType == null)
                {
                    throw new WorkflowOperationException(
                        MessageCodesPayment.ERR_PAYMENT_POSTCREDITCARDPAYMENT_FAILED, "CompanyPaymentType not found");
                }                    

                var serializerSettings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Auto, MissingMemberHandling = MissingMemberHandling.Ignore };
                var paymentCustomInfoJsoned = JsonConvert.SerializeObject(
                    new PaymentCustomInfo 
                    {
                         PaymentTypeCode = Consts.PaymentTypeCodes.CreditCard,
                         PaymentTypeSubCode = companyPaymentType.PaymentTypeSubCode
                    }, 
                    serializerSettings);
                
                var pay_Request = new ServiceReferences.CBA_ServiceReference.Pay_Request()
                {
                    Company_ID = cba_CompanyId.Value,
                    Correlation_ID = new Guid(this.ParentWorkflow.Message.RequestID),
                    User_IPAddress = this.ClientIP,
                    User_Login = this.UserContext.UserName,
                    UserType_ID = 0,
                    User_Password = this.Parameter.CerberoToken,
                    Request_Data = new ServiceReferences.CBA_ServiceReference.Pay_RequestData()
                    {
                        Amount = order.TotalPriceWithVat,
                        Currency = cba_Currency,
                        CustomInfo = new string[] { paymentCustomInfoJsoned },
                        Description = string.IsNullOrEmpty(order.Description) ? order.OrderCode : order.Description,
                        Device = ServiceReferences.CBA_ServiceReference.Device.CREDITCARD,
                        Provider = ServiceReferences.CBA_ServiceReference.Provider.SELLA,
                        ProductTypeId = cba_ProductTypeId,
                        OrderId = this.Parameter.OrderCode,
                        Device_ID = this.Parameter.CreditCardID
                    }
                };

                var payCBACard_Response = cba_ServiceClient.Pay(pay_Request);

                this.Result = new CreditCardPaymentResult 
                {
                    PaymentTransactionID = payCBACard_Response.CBA_Transation_ID.HasValue ? payCBACard_Response.CBA_Transation_ID.Value.ToString() : null,
                    PaymentState = payCBACard_Response.Result_Data.Success? CreditCardPaymentResult.CreditCardPaymentState.Paid : CreditCardPaymentResult.CreditCardPaymentState.NotPaid
                };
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

        public override void Reverse()
        {

        }


     
    }
}
