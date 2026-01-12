using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud.Common;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public class OPUpdateCloudTresholdLimitAmount : OperationBase<DTO.CloudTresholdLimitAmount, bool, CloudTresholdLimitAmountValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateCloudTresholdLimitAmount(DTO.CloudTresholdLimitAmount parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var cloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
                var result = cloudModelInterface.SetCloudTresholdLimitAmount(Parameter);

                Result = result.Success;

                if (!result.Success)
                {
					throw new InvalidOperationException(String.Format("Call to CloudComputing.asmx service SetCloudTresholdLimitAmount method failed: {0}", result.ResultMessage));
				}
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CUSTOMER_CLOUD_PUT_CLOUD_TRESHOLD_LIMIT_AMOUNT_FAILED)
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
