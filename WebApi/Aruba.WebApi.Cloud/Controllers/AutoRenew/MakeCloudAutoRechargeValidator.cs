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
    public class MakeCloudAutoRechargeValidator : ApiControllerValidatorBase<DTO.MakeCloudAutoRechargeParameter>
    {
        public MakeCloudAutoRechargeValidator(ApiControllerBase controller) : base(controller)
        { }

        public override void Validate(DTO.MakeCloudAutoRechargeParameter body)
        {                  
            var technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(this.Controller.UserContext);
            var cloudComputing = technoCloudReadModelInterface.GetCloudComputingByServiceID(body.CloudComputingId);
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(this.Controller.UserContext);
            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(this.Controller.UserContext);

            if (cloudComputing == null)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CLOUDCOMPUTING_NOT_EXISTS.AddPar(body.CloudComputingId));
            }

            var loginInfo = technoCustReadModelInterface.GetLoginByLoginId(cloudComputing.IDLogin);
            var cloudUserCredit = technoCloudReadModelInterface.GetCloudUserCredit(cloudComputing.UserID.Value);                        

            if (!cloudComputing.EnableAutoRecharge || !cloudComputing.CreditToAutoRecharge.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_AUTORECHARGE_NOT_ENABLED.AddPar(body.CloudComputingId));
            }

            if(cloudUserCredit.AvailableBalance > cloudUserCredit.LowCreditAmountAlert)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_AVAILABLEBALANCE_GREATERTHAN_LOWCREDITAMOUNTALERT.AddPar(cloudUserCredit.AvailableBalance, cloudUserCredit.LowCreditAmountAlert));
            }

            if (body.OrderId.HasValue)
            {
                //Check if the order is of the CloudComputingId
                var orderItemsDetails = technoCommReadModelInterface.GetItemDetails(body.OrderId.Value);
                if(!orderItemsDetails.Any(oi=>oi.LinkID == body.CloudComputingId))
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CLOUDCOMPUTING_NOT_HAVE_ORDER.AddPar(body.CloudComputingId,body.OrderId.Value));
                }
            }

        }
    }

    
}