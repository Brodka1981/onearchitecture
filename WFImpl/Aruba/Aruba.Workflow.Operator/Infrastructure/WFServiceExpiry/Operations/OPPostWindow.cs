using Aruba.Interfaces.Infrastructure.Model;
using System;
using DTO = Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using RM = Aruba.Business.Infrastructure.Model.ReadModel.ServiceExpiry;

namespace Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.Operations
{
    public class OPPostWindow : OperationBase<DTO.PostWindow, RM.WFPostWindowResult, NullWorkflowOperationValidator<DTO.PostWindow>>
    {
        #region Constructor
        public OPPostWindow(DTO.PostWindow parameter) : base(parameter)
        {
        }

        #endregion

        public override void Run()
        {
            var modelInterface = new SERVICEEXPIRY_ModelInterface(UserContext);
            modelInterface.PostWindow(
                 Parameter.ChannelType,
                 Parameter.ProductCode,
                 Parameter.WindowID,
                 Parameter.Threshold,
                 Parameter.Duration);

            Result = new RM.WFPostWindowResult()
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
