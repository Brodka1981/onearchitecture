using System;
using Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Cloud
{
    public class OPUpdateCloudOrderItemDetail : OperationBase<CloudOrderItemDetail, int, CloudOrderDetailValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateCloudOrderItemDetail(CloudOrderItemDetail parameter) : base(parameter) { }


        public override void Run()
        {
            try
            {
                var cloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
                var res = cloudModelInterface.UpdateCloudComputingOrderItemDetail(Parameter);
                Result = res;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_PUT_ORDER_ITEM_DETAILS_FAILED)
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