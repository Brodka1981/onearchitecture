using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Cloud.Controllers.Order
{
    public class CloudPostRephraseOrderValidator : ApiControllerValidatorBase<DTO.CloudRephraseOrder>
    {
        public CloudPostRephraseOrderValidator(ApiControllerBase controller) : base(controller)
        { }

        public override void Validate(DTO.CloudRephraseOrder body)
        {
            if(body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_POST_REPHRASE_ORDER_ADMIN_BODY_NULL);
            if(body.OrderID <= 0)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_POST_REPHRASE_ORDER_ADMIN_ORDERID_NOT_VLD);
            if(body.Amount < 0) 
                throw new WorkflowOperationException(MessageCodesCloud.VLD_POST_REPHRASE_ORDER_ADMIN_AMOUNT_NOT_VLD);
            if(string.IsNullOrWhiteSpace(body.VatRateCode))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_POST_REPHRASE_ORDER_ADMINR_VATCODE_EMPTY);

            var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(Controller.UserContext);
            var servReadModel = new TECHNO_SERV_ReadModelInterface(Controller.UserContext);
            var commReadModel = new COMM_ReadModelInterface(Controller.UserContext);

            //Check VAT code
            var vatRate = commReadModel.GetVatRateByCode(body.VatRateCode);
            if (vatRate == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_POST_REPHRASE_ORDER_ADMINR_VATCODE_NOT_VLD);

            var orderInfo = servReadModel.GetOrderDetailsForCancellation(body.OrderID);
            if (orderInfo == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_POST_REPHRASE_ORDER_ADMIN_ORDER_NOT_EXIST);

            //Check if order exists and can be rephrased
            if (orderInfo.ActivationDate.HasValue)
                throw new WorkflowOperationException(MessageCodesOrder.VLD_ORDER_CANCEL_ORDER_HAS_BEEN_PROCESSED);
            if (orderInfo.Cancelled)
                throw new WorkflowOperationException(MessageCodesOrder.VLD_ORDER_CANCEL_ORDER_ALREDY_CANCELLED);

            //Update 2016-12-21 Now it's possible to "Riformulare" order also if it's not a first order
            ////Check if is first order 
            //if (!readModelInterface.IsCloudFirstOrder(body.OrderID))
            //    throw new WorkflowOperationException(MessageCodesCloud.VLD_POST_REPHRASE_ORDER_ADMIN_ORDER_NOT_FIRST);

            //TODO: check payment type, if coupon throw an exception
        }
    }

    public class CloudPostRephraseOrdersRequestValidator : ApiControllerValidatorBase<DTO.CloudRephraseOrdersRequest>
    {
        public CloudPostRephraseOrdersRequestValidator(ApiControllerBase controller) : base(controller)
        { }

        public override void Validate(DTO.CloudRephraseOrdersRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_POST_REPHRASE_ORDERS_REQUEST_ADMIN_BODY_NULL);
            if (string.IsNullOrEmpty(body.Operator))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_POST_REPHRASE_ORDERS_REQUEST_ADMIN_OPERATOR_NOT_VLD);
            if (string.IsNullOrWhiteSpace(body.VatRateCode))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_POST_REPHRASE_ORDERS_REQUEST_VATCODE_EMPTY.AddPar(body.VatRateCode));

            var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(Controller.UserContext);
            var servReadModel = new TECHNO_SERV_ReadModelInterface(Controller.UserContext);
            var commReadModel = new COMM_ReadModelInterface(Controller.UserContext);

            //Check VAT code
            var vatRate = commReadModel.GetVatRateByCode(body.VatRateCode);
            if (vatRate == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_POST_REPHRASE_ORDER_ADMINR_VATCODE_NOT_VLD);
        }
    }
}