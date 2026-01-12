using System;
using System.Configuration;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.AnagraficaService;
using Aruba.Business.DTO.Enums;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.Common;
using Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFOrder
{
    public class OPChargeCbaCreditAccount : OperationBase<DTO.ProcessableOrder, bool, NullWorkflowOperationValidator<DTO.ProcessableOrder>>
    {
        //private COMM_ModelInterface modelInterface;
        //private COMM_ReadModelInterface readModelInterface;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPChargeCbaCreditAccount(DTO.ProcessableOrder parameter) : base(parameter) { }

        public override void Run()
        {

            try
            {               
                //modelInterface = new COMM_ModelInterface(UserContext);
                //readModelInterface = new COMM_ReadModelInterface(UserContext);

                //var orderInfo = readModelInterface.GetOrders(null, null, null, null, Parameter.OrderCode).OrderInfoList.Single();
                //if (orderInfo == null)
                //{
                //    throw new WorkflowOperationException(MessageCodesOrder.ERR_CBA_CHARGE_ORDER_NOT_FOUND);
                //}
           
                ////
                
                //var cust_ReadModelInterface = new Aruba.Interfaces.ReadModel.CUST_ReadModelInterface(UserContext);

                //var cba_CompanyId = cust_ReadModelInterface.Get_CerberoCompanyId_By_CompanyCode(orderInfo.CompanyCode);
                //if (cba_CompanyId == null)
                //{
                //    throw new WorkflowOperationException(MessageCodesCompany.ERR_COMPANY_CERBERO_NOT_EXISTS);
                //}

                //var cba_ServiceClient = ServiceReferences.ServiceManager.Get_CBASEC_ServiceClient();

                //var searchTransaction_Request = new ServiceReferences.CBASEC_ServiceReference.SearchTransaction_Request
                //{
                //    Company_ID = cba_CompanyId.Value,
                //    Correlation_ID = new Guid(this.ParentWorkflow.Message.RequestID),
                //    User_IPAddress = this.ClientIP,

                //    OrderId = Parameter.OrderCode,
                //    TransactionState = ServiceReferences.CBASEC_ServiceReference.TransactionState.COMPLETED,
                //    IncludeAccountTransactions = true,
                //};


                //var searchTransaction_Response = cba_ServiceClient.SearchTransaction(searchTransaction_Request);
                //if (!searchTransaction_Response.Result_Data.Success)
                //{
                //    throw new WorkflowOperationException(MessageCodesOrder.ERR_CBA_CHARGE_SEARCH_TRANSACTIONS,
                //        searchTransaction_Response.Result_Data.Code + ":" + searchTransaction_Response.Result_Data.Message);
                //}

                //// check exists a negative account credit
                //if (!searchTransaction_Response.Transactions.SelectMany(t => t.SearchTransaction_Transaction_Items).Any(ti =>
                //    ti.Provider == ServiceReferences.CBASEC_ServiceReference.Provider.CBA &&
                //    ti.Device == ServiceReferences.CBASEC_ServiceReference.Device.ACCOUNT &&
                //    ti.Amount < 0))
                //{
                //    var productFamilyID = readModelInterface.Get_ProductFamilyID_By_CategoryCode(orderInfo.MainCategoryCode);

                //    var debitAccountCredit_Request = new ServiceReferences.CBASEC_ServiceReference.DebitAccountCredit_Request
                //    {
                //        Company_ID = cba_CompanyId.Value,
                //        Correlation_ID = new Guid(this.ParentWorkflow.Message.RequestID),
                //        UserType_ID = 0,
                //        User_Login = orderInfo.Username,
                //        User_IPAddress = this.ClientIP,

                //        Request_Data = new ServiceReferences.CBASEC_ServiceReference.DebitAccountCredit_RequestData()
                //        {
                //            ProductType_ID = productFamilyID,
                //            Amount = Parameter.AmountToCharge.HasValue ? Parameter.AmountToCharge.Value : orderInfo.TotalPriceWithVat,
                //            Purpose = new ServiceReferences.CBASEC_ServiceReference.DebitPurpose()
                //            {
                //                Key = "ORDER_ID",
                //                Value = orderInfo.OrderCode
                //            }
                //        }
                //    };
                    

                //    var debitAccountCredit_response = cba_ServiceClient.DebitAccountCredit(debitAccountCredit_Request);
                //    if (!debitAccountCredit_response.Result_Data.Success)
                //    {
                //        throw new WorkflowOperationException(MessageCodesOrder.ERR_CBA_CHARGE,
                //            debitAccountCredit_response.Result_Data.Code + ":" + debitAccountCredit_response.Result_Data.Message);
                //    }
                //}                         
              
                //

                Result = true;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOrder.ERR_CBA_CHARGE)
                {
                    SystemException = e
                };
            }

        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
