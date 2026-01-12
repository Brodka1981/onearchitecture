using Aruba.Interfaces.Infrastructure.Model;
using System;
using DTO = Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using RM = Aruba.Business.Infrastructure.Model.ReadModel.ServiceExpiry;

namespace Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.Operations
{
    public class OPDeleteWindow : OperationBase<DTO.DeleteWindowInternal, RM.WFDeleteWindowResult, NullWorkflowOperationValidator<DTO.DeleteWindowInternal>>
    {
        #region Constructor
        public OPDeleteWindow(DTO.DeleteWindowInternal parameter) : base(parameter)
        {
        }

        #endregion

        public override void Run()
        {
            var modelInterface = new SERVICEEXPIRY_ModelInterface(UserContext);

            modelInterface.DeleteWindow(Parameter.ChannelType, Parameter.ProductCode, Parameter.WindowID);

            Result = new RM.WFDeleteWindowResult()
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
