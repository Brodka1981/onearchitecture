using Aruba.Interfaces.Infrastructure.Model;
using System;
using DTO = Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using RM = Aruba.Business.Infrastructure.Model.ReadModel.ServiceExpiry;

namespace Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.Operations
{
    public class OPPutChannelRecipient : OperationBase<DTO.PutChannelRecipient, RM.WFPutChannelRecipientResult, NullWorkflowOperationValidator<DTO.PutChannelRecipient>>
    {
        #region Constructor
        public OPPutChannelRecipient(DTO.PutChannelRecipient parameter) : base(parameter)
        {
        }

        #endregion

        public override void Run()
        {
            var modelInterface = new SERVICEEXPIRY_ModelInterface(UserContext);
            modelInterface.PutChannelRecipient(
                Parameter.ChannelType,
                 Parameter.ProductCode,
                 Parameter.RecipientCode,
                 Parameter.Index);

            Result = new RM.WFPutChannelRecipientResult()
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
