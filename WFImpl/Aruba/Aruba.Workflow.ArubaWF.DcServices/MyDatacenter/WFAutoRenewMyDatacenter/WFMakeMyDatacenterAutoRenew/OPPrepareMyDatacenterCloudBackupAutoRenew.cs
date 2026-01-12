using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPPrepareMyDatacenterCloudBackupAutoRenew : OperationBase<DTO.MakeMyDatacenterAutoRenewParameter, DTO.MyDatacenterCloudBackupOrderInternal, NullWorkflowOperationValidator<DTO.MakeMyDatacenterAutoRenewParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPrepareMyDatacenterCloudBackupAutoRenew(MakeMyDatacenterAutoRenewParameter parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            var order = new MyDatacenterCloudBackupOrderInternal();
            var technoReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            var technoCommRead = new TECHNO_COMM_ReadModelInterface(UserContext);

            var moduleInfo = technoReadModelInterface.GetDedicatedServerCloudBackupDetails(Parameter.ServiceId);
            if (moduleInfo != null)
            {
                order.ServiceID = moduleInfo.Id;
                order.LoginID = moduleInfo.LoginID;
                order.CustomerID = moduleInfo.CustomerID;
                order.ModuleType = DTO.Enums.MyDatacenterModuleType.CloudBackup;
                order.CustomName = moduleInfo.CustomName;
                order.Duration = Parameter.DurationRenew;
                order.OrderElements = null; //renew as is
                order.SendMail = Parameter.SendOrderMail;                
            }

            Result = order;
        }

        public override void Reverse()
        {

        }
    }
}
