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

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class OPRechargeCbaCreditAccount : OperationBase<Aruba.Business.DTO.CreditRecharge, bool, NullWorkflowOperationValidator<Aruba.Business.DTO.CreditRecharge>>
    {
        //private COMM_ReadModelInterface readModelInterface;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPRechargeCbaCreditAccount(Aruba.Business.DTO.CreditRecharge parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                //readModelInterface = new COMM_ReadModelInterface(UserContext);

                //var orderInfo = default(OrderInfo);
                //if (string.IsNullOrEmpty(Parameter.Bound_OrderCode))
                //{ 
                //    orderInfo = readModelInterface.GetOrders(null, null, null, null, Parameter.Bound_OrderCode).OrderInfoList.Single();
                //    if (orderInfo == null)
                //    {
                //        throw new WorkflowOperationException(MessageCodesOrder.ERR_CBA_RECHARGE_ORDER_NOT_FOUND);
                //    }
                //}

                ////

                //var cust_ReadModelInterface = new Aruba.Interfaces.ReadModel.CUST_ReadModelInterface(UserContext);

                //var cba_CompanyId = cust_ReadModelInterface.Get_CerberoCompanyId_By_CompanyCode(Parameter.CompanyCode);
                //if (cba_CompanyId == null)
                //{
                //    throw new WorkflowOperationException(MessageCodesCompany.ERR_COMPANY_CERBERO_NOT_EXISTS);
                //}

                ////

                //var productFamilyID = default(int?);
                //if (orderInfo != null)
                //{
                //   productFamilyID = readModelInterface.Get_ProductFamilyID_By_CategoryCode(orderInfo.MainCategoryCode);
                //}

                //var rechargeAccountCredit_Request = new ServiceReferences.CBASEC_ServiceReference.RechargeAccountCredit_Request
                //{
                //    Company_ID = cba_CompanyId.Value,
                //    Correlation_ID = new Guid(this.ParentWorkflow.Message.RequestID),
                //    UserType_ID = 0,
                //    User_Login = Parameter.UserName,
                //    User_IPAddress = this.ClientIP,

                //    Request_Data = new ServiceReferences.CBASEC_ServiceReference.RechargeAccountCredit_RequestData()
                //    {
                //        ProductType_ID = productFamilyID.Value,
                //        Amount = Parameter.Unbound_Amount,                    
                //    }
                //};

                //if (orderInfo != null)
                //{
                //    rechargeAccountCredit_Request.Request_Data.Purpose = new ServiceReferences.CBASEC_ServiceReference.RechargePurpose()
                //    {
                //        Key = "ORDER_ID",
                //        Value = Parameter.Bound_OrderCode,
                //        Amount = Parameter.Bound_OrderAmount,
                //    };
                //}

                //var cba_ServiceClient = ServiceReferences.ServiceManager.Get_CBASEC_ServiceClient();

                //var rechargeAccountCredit_response = cba_ServiceClient.RechargeAccountCredit(rechargeAccountCredit_Request);
                //if (!rechargeAccountCredit_response.Result_Data.Success)
                //{
                //    throw new WorkflowOperationException(MessageCodesOrder.ERR_CBA_RECHARGE,
                //        rechargeAccountCredit_response.Result_Data.Code + ":" + rechargeAccountCredit_response.Result_Data.Message);
                //}

                Result = true;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOrder.ERR_CBA_RECHARGE)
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
