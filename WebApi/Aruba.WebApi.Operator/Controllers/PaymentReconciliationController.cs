using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using ReadModel = Aruba.Business.ReadModel.TECHNORAIL.OperatorServiceInfo;

namespace Aruba.WebApi.Operator.Controllers
{
    public class PaymentReconciliationController : ApiControllerBase
    {
        public ApiResponse<PaymentReconciliation_Result> PostReconciliation(PaymentReconciliation paymentReconciliation)
        {

            //var response = new ApiResponse<bool>
            //{
            //    Body = true,
            //    Success = true,
            //    ResultMessage = "OK"
            //};

            //return response;

            return ExecuteWorkflowEx<PaymentReconciliation, PaymentReconciliation_Result>(paymentReconciliation, "Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFPostReconciliation", false);

        }
    }
}