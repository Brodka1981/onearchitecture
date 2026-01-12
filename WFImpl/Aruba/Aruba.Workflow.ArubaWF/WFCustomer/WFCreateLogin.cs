using DTO = Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFNotification;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO.Enums;
using System.Configuration;
using Aruba.Interfaces.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class WFCreateLogin : WorkflowBase<DTO.CreateLogin, DTO.CreatedLogin, NullWorkflowOperationValidator<DTO.CreateLogin>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFCreateLogin(MessageBrokerRequest message) : base(message) { }
        
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPCreateLogin(Parameter));

            if(!Parameter.SkipNotification.GetValueOrDefault(false))
                steps.Add(new OPSendMailForCreateLogin(new DTO.SendMailForCreateLogin
                {
                    CompanyCode = Parameter.CompanyCode,
                    CustomerCode = Parameter.CustomerCode,
                    UserName = Parameter.UserName
                }));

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
                        var currentStep = operation as OPSendMailForCreateLogin;
                        var previousStepResult = (previousOperation as OPCreateLogin).Result;
                        currentStep.Parameter.NewLogin = previousStepResult.Login;                        
                        break;
                    }                
                default:
                    break;
            }
        }       

        public override DTO.CreatedLogin GetResult()
        {
            var createLogin = (OPCreateLogin)Steps.First();
            return createLogin.Result;
        }
    }
}
