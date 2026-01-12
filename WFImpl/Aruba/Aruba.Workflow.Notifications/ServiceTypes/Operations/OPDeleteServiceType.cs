using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.ServiceTypes.Operations
{
    public class OPDeleteServiceType : OperationBase<DTO.DeleteServiceTypeInternal, RM.WFDeleteServiceTypeResult, NullWorkflowOperationValidator<DTO.DeleteServiceTypeInternal>>
    {
        public OPDeleteServiceType(DTO.DeleteServiceTypeInternal parameter) : base(parameter)
        {
        }

        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public override void Run()
        {
            var modelInterface = new NOTIFICATIONV2_ModelInterface(UserContext);

            var serviceType = modelInterface.GetServiceTypeDetails(Parameter.ServiceTypeID);

            modelInterface.DeleteServiceType(Parameter.ServiceTypeID);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.DeleteServiceType,
                new
                {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    serviceType = serviceType.ServiceTypeCode
                });

            Result = new RM.WFDeleteServiceTypeResult()
            {
                Success = true,
                DeletedID = Parameter.ServiceTypeID
            };
        }
    }
}
