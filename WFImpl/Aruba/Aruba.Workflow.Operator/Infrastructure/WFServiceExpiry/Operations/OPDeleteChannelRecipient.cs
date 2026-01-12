using Aruba.Interfaces.Infrastructure.Model;
using System;
using DTO = Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using RM = Aruba.Business.Infrastructure.Model.ReadModel.ServiceExpiry;

namespace Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.Operations
{
    public class OPDeleteChannelRecipient : OperationBase<DTO.DeleteChannelRecipientInternal, RM.WFDeleteChannelRecipientResult, NullWorkflowOperationValidator<DTO.DeleteChannelRecipientInternal>>
    {
        #region Constructor
        public OPDeleteChannelRecipient(DTO.DeleteChannelRecipientInternal parameter) : base(parameter)
        {
        }

        #endregion

        public override void Run()
        {
            var modelInterface = new SERVICEEXPIRY_ModelInterface(UserContext);

            modelInterface.DeleteChannelRecipient(Parameter.ChannelType, Parameter.ProductCode, Parameter.RecipientCode);

            Result = new RM.WFDeleteChannelRecipientResult()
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
