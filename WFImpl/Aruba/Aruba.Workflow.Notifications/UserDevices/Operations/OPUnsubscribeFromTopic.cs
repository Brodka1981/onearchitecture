using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Business.Notifications.Model.Enums;
using Aruba.Interfaces.DeliveryProvider.PushProvider;
using Aruba.Interfaces.Notifications.Model;
using System;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.UserDevices
{
    public class OPUnsubscribeFromTopic : OperationBase<DTO.UnsubscribeFromTopic,
        RM.WFSubscribeToTopicResult, NullWorkflowOperationValidator<DTO.UnsubscribeFromTopic>>
    {
        public OPUnsubscribeFromTopic(DTO.UnsubscribeFromTopic parameter) : base(parameter)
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
            var model = new NOTIFICATIONV2_ReadModelInterface(UserContext);

            var serviceTypeDetails = model.GetScopedServiceTypeDetails(serviceTypeCode: Parameter.ServiceTypeCode);
            var providerInfo = model.GetSendingProviderInfo(serviceTypeDetails.ServiceTypeID, (int)DeliveryChannels.Push, CertificationTypes.None);
            var pushProvider = new ArubaPushProvider(providerInfo.ProviderConfig);
            //var fcmProvider = new FCMProvider(providerInfo.ProviderConfig);
            pushProvider.UnsubscribeFromTopic(Parameter.TopicName, Parameter.DeviceID, Parameter.Provider);

            Result = new RM.WFSubscribeToTopicResult()
            {
                Success = true,
            };
        }
    }
}
