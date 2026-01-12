using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.ArubaWF.WFNotification;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class WFSendMailForMyDatacenterAutoRenew : WorkflowBase<DTO.SendMailForMyDatacenterAutoRenewParameter, ReadModel.PostNotificationEventResult, NullWorkflowOperationValidator<DTO.SendMailForMyDatacenterAutoRenewParameter>>
    {
        public override bool CanReverse
        {
            get { return true; }
        }

        public override bool CanRetry
        {
            get { return true; }
        }

        public WFSendMailForMyDatacenterAutoRenew(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPSendMailForMyDatacenterAutoRenew(operationPar));
            steps.Add(new OPSendNotificationEvent(new DTO.PostNotificationEvent()));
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
                        var currentStep = operation as OPSendNotificationEvent;
                        var sendMailForOrder_StepResult = GetStepOperation<OPSendMailForMyDatacenterAutoRenew>().Result;
                        currentStep.Parameter.BrandCode = sendMailForOrder_StepResult.BrandCode;
                        currentStep.Parameter.CompanyCode = sendMailForOrder_StepResult.CompanyCode;
                        currentStep.Parameter.DeliveryData = sendMailForOrder_StepResult.DeliveryData;
                        currentStep.Parameter.IsExpired = sendMailForOrder_StepResult.IsExpired;
                        currentStep.Parameter.LanguageID = sendMailForOrder_StepResult.LanguageID;
                        currentStep.Parameter.NotificationEventParameters = sendMailForOrder_StepResult.NotificationEventParameters;
                        currentStep.Parameter.NotificationTypeID = sendMailForOrder_StepResult.NotificationTypeID;
                        currentStep.Parameter.OrderID = sendMailForOrder_StepResult.OrderID;
                        currentStep.Parameter.ProductFamilyID = sendMailForOrder_StepResult.ProductFamilyID;
                        currentStep.Parameter.ProductID = sendMailForOrder_StepResult.ProductID;
                        currentStep.Parameter.ServiceID = sendMailForOrder_StepResult.ServiceID;
                        currentStep.Parameter.ServiceTypeID = sendMailForOrder_StepResult.ServiceTypeID;
                        currentStep.Parameter.UserID = sendMailForOrder_StepResult.UserID;
                        currentStep.Parameter.Username = sendMailForOrder_StepResult.Username;
                        currentStep.Parameter.UniqueContextCode = sendMailForOrder_StepResult.UniqueContextCode;

                        break;
                    }

            }
        }
    }
}
