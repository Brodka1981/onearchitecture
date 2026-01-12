using Aruba.Interfaces.Infrastructure.Model;
using System;
using DTO = Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using RM = Aruba.Business.Infrastructure.Model.ReadModel.ServiceExpiry;

namespace Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.Operations
{
    public class OPPutWindow : OperationBase<DTO.PutWindow, RM.WFPutWindowResult, NullWorkflowOperationValidator<DTO.PutWindow>>
    {
        #region Constructor
        public OPPutWindow(DTO.PutWindow parameter) : base(parameter)
        {
        }

        #endregion

        public override void Run()
        {
            var modelInterface = new SERVICEEXPIRY_ModelInterface(UserContext);
            modelInterface.PutWindow(
                Parameter.ChannelType,
                 Parameter.ProductCode,
                 Parameter.WindowID,
                 Parameter.Threshold,
                 Parameter.Duration);

            Result = new RM.WFPutWindowResult()
            {
                Success = true,
            };


        }

        #region Overrides
        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
