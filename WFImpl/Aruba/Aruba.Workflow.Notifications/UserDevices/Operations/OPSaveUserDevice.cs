using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.UserDevices
{
    public class OPSaveUserDevice : OperationBase<DTO.SaveUserDevice, 
        RM.WFSaveUserDeviceResult, NullWorkflowOperationValidator<DTO.SaveUserDevice>>
    {
        public OPSaveUserDevice(DTO.SaveUserDevice parameter) : base(parameter)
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
            modelInterface.SaveUserDevice(
                Parameter.ServiceTypeCode,
                Parameter.User,
                Parameter.DeviceID,
                Parameter.ExternalReference,
                Parameter.OsType,
                Parameter.OsVersion,
                Parameter.LanguageIsoCode,
                Parameter.AppVersion,
                Parameter.UserAgent);

            Result = new RM.WFSaveUserDeviceResult()
            {
                Success = true,
            };
        }
    }
}
