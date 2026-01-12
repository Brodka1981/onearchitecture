using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.UserDevices
{
    public class OPRenewDeviceID : OperationBase<DTO.RenewDeviceID, 
        RM.WFRenewDeviceIDResult, NullWorkflowOperationValidator<DTO.RenewDeviceID>>
    {
        public OPRenewDeviceID(DTO.RenewDeviceID parameter) : base(parameter)
        {
        }

        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public override void Run()
        {
            var modelInterface = new NOTIFICATIONV2_ModelInterface(UserContext);
            modelInterface.RenewDeviceID(Parameter.ServiceTypeCode, Parameter.OldDeviceID, Parameter.NewDeviceID);

            Result = new RM.WFRenewDeviceIDResult()
            {
                Success = true,
            };
        }
    }
}
