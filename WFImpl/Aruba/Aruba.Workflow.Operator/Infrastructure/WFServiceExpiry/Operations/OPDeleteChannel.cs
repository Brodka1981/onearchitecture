using Aruba.Interfaces.Infrastructure.Model;
using System;
using DTO = Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using RM = Aruba.Business.Infrastructure.Model.ReadModel.ServiceExpiry;

namespace Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.Operations
{
    public class OPDeleteChannel : OperationBase<DTO.DeleteChannelInternal, RM.WFDeleteChannelResult, NullWorkflowOperationValidator<DTO.DeleteChannelInternal>>
    {
        #region Constructor
        public OPDeleteChannel(DTO.DeleteChannelInternal parameter) : base(parameter)
        {
        }

        #endregion

        public override void Run()
        {
            var modelInterface = new SERVICEEXPIRY_ModelInterface(UserContext);

            modelInterface.DeleteChannel(Parameter.ChannelType, Parameter.ProductCode);

            Result = new RM.WFDeleteChannelResult()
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
