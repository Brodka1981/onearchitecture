using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class OPActivateSmsTrendooProfile : OperationBase<DTO.SmsActivationProfileInfo, bool, NullWorkflowOperationValidator<DTO.SmsActivationProfileInfo>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPActivateSmsTrendooProfile(DTO.SmsActivationProfileInfo parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            try
            {
                var technoModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
                var technoReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

                ReadModel.SmsActivationTrendooProfileData activationProfileData = technoReadModelInterface.GetTrendooProfileActivationData(Parameter.ProfileName, Parameter.ActivationCode);
                if (activationProfileData == null)
                {
                    throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_WRONG_PROFILE_NAME);
                }

                if (activationProfileData.IsActivationCodeCorrect)
                {
                    using (var trasaction = new TransactionScope())
                    {
                        technoModelInterface.SetTrendooProfileValid(Parameter.ProfileName,ContextUserName,"Customer");
                        technoModelInterface.InsertTrendooProfileEvasionRequestOrder(activationProfileData.OrderId, activationProfileData.ItemId, ClientIP);

                        trasaction.Complete();
                    }
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_WRONG_ACTIVATION_CODE);
                }
            }
            catch (WorkflowOperationException woEx)
            {
                throw woEx;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_ACTIVATION_PROFILE_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
        }
    }
}
