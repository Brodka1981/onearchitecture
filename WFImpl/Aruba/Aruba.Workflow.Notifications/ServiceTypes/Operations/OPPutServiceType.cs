using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.ServiceTypes.Operations
{
    public class OPPutServiceType : OperationBase<DTO.PutServiceTypeInternal, RM.WFPutServiceTypeResult, NullWorkflowOperationValidator<DTO.PutServiceTypeInternal>>
    {
        public OPPutServiceType(DTO.PutServiceTypeInternal parameter) : base(parameter)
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
            if (Parameter.IsScoped)
            {
                modelInterface.PutScopedServiceType(Parameter.ServiceTypeID, Parameter.Description, Parameter.DeliveryProviders, UserContext.UserName);
            }
            else
            {
                modelInterface.PutServiceType(Parameter.ServiceTypeID, Parameter.ServiceTypeCode, Parameter.Description,
                                Parameter.DeliveryProviders, UserContext.UserName);
            }

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.PutServiceType,
                new
                {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    serviceType = Parameter.ServiceTypeCode
                });

            Result = new RM.WFPutServiceTypeResult()
            {
                Success = true,
                IsScoped = Parameter.IsScoped
            };
        }
    }
}
