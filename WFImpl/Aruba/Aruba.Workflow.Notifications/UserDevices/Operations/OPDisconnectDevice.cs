using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.UserDevices
{
    public class OPDisconnectDevice : OperationBase<DTO.DisconnectDeviceInternal, 
        RM.WFDisconnectDeviceResult, NullWorkflowOperationValidator<DTO.DisconnectDeviceInternal>>
    {
        public OPDisconnectDevice(DTO.DisconnectDeviceInternal parameter) : base(parameter)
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


            var connectedDevices = modelInterface.DisconnectDevice(
                checkScope: true,
                serviceTypeCode: Parameter.ServiceTypeCode,
                user: Parameter.User,
                deviceID: Parameter.DeviceID);

            Result = new RM.WFDisconnectDeviceResult()
            {
                Success = true,
                ConnectedUserDevices = connectedDevices
            };
        }
    }
}
