using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel.DELIVERY.ServiceExpiryNotification;

namespace Aruba.Workflow.Operator
{
    public class WFServiceExpiryExecuteWindow : WorkflowBase<Business.DTO.ExpiryWindowWorkflowInfo, RM.SendExpiryServiceNotificationResult, NullWorkflowOperationValidator<Business.DTO.ExpiryWindowWorkflowInfo>>
    {
        #region Constructor

        public WFServiceExpiryExecuteWindow(MessageBrokerRequest message) : base(message) { }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        #endregion

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPGetServicesToNotify(operationPar));
            steps.Add(new OPManageServicesToNotify(new DTO.ManageServicesToNotifyRequest()));
            steps.Add(new OPSendExpiryNotification(new DTO.SendExpiryServiceNotificationRequest()));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 1:
                    break;
                case 2:
                    {
                        var currentStep = operation as OPManageServicesToNotify;
                        var getServicesToNotify_Result = GetStepOperation<OPGetServicesToNotify>().Result;
                        currentStep.Parameter.ServicesToNotify = getServicesToNotify_Result.ServicesToNotify;
                        currentStep.Parameter.UserDataSourceIdentifier = Parameter.UserDataSourceIdentifier;
                        currentStep.Parameter.UserDataSourceType = Parameter.UserDataSourceType;
                        currentStep.Parameter.Recipients = Parameter.Recipients;

                        break;
                    }
                case 3:
                    {
                        
                        var currentStep = operation as OPSendExpiryNotification;
                        var manageServicesToNotify_Result = GetStepOperation<OPManageServicesToNotify>().Result;
                        currentStep.Parameter.NotificationsToSend = manageServicesToNotify_Result;
                        currentStep.Parameter.ChannelType = Parameter.ChannelType;
                        currentStep.Parameter.ProductCode = Parameter.ProductCode;
                        currentStep.Parameter.WindowId = Parameter.WindowID;
                        currentStep.Parameter.ProductTypeTag = Parameter.ProductTypeTag;
                        currentStep.Parameter.LanguageCode = Parameter.LanguageCode;

                        break;
                    }
            }
        }
    }
}
