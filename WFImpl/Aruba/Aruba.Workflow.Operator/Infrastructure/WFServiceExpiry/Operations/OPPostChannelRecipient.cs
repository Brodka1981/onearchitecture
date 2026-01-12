using Aruba.Interfaces.Infrastructure.Model;
using System;
using DTO = Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using RM = Aruba.Business.Infrastructure.Model.ReadModel.ServiceExpiry;

namespace Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.Operations
{
    public class OPPostChannelRecipient : OperationBase<DTO.PostChannelRecipient, RM.WFPostChannelRecipientResult, NullWorkflowOperationValidator<DTO.PostChannelRecipient>>
    {
        #region Constructor
        public OPPostChannelRecipient(DTO.PostChannelRecipient parameter) : base(parameter)
        {
        }

        #endregion

        public override void Run()
        {
            var modelInterface = new SERVICEEXPIRY_ModelInterface(UserContext);
            modelInterface.PostChannelRecipient(
                 Parameter.ChannelType,
                 Parameter.ProductCode,
                 Parameter.RecipientCode,
                 Parameter.Index);

            Result = new RM.WFPostChannelRecipientResult()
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
