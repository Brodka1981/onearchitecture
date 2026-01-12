using Aruba.Interfaces.Infrastructure.Model;
using Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.Validators;
using System;
using DTO = Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using RM = Aruba.Business.Infrastructure.Model.ReadModel.ServiceExpiry;

namespace Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.Operations
{
    public class OPPutChannel : OperationBase<DTO.PutChannel, RM.WFPutChannelResult, OPPutChannelValidator>
    {
        #region Constructor
        public OPPutChannel(DTO.PutChannel parameter) : base(parameter)
        {
        }

        #endregion

        public override void Run()
        {
            var modelInterface = new SERVICEEXPIRY_ModelInterface(UserContext);
            modelInterface.PutChannel(
                Parameter.ChannelType,
                 Parameter.ProductCode,
                 Parameter.AN2CompanyId,
                 Parameter.AN2ServiceType,
                 Parameter.AN2NotificationTypeSingle,
                 Parameter.AN2NotificationTypeMultiple,
                 Parameter.SendOnWeekDays,
                 Parameter.SendBetweenHours,
                 Parameter.IsEnabled);

            Result = new RM.WFPutChannelResult()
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
