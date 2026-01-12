using Aruba.Business.DTO;
using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Workflow.Cloud
{
    internal class OPUpdateAbuseCloud : OperationBase<DTO.AbuseCloud, bool, NullWorkflowOperationValidator<DTO.AbuseCloud>>
    {
        public OPUpdateAbuseCloud(AbuseCloud parameter) : base(parameter)
        { }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override void Reverse()
        {            
        }

        public override void Run()
        {
            Result = true;
            try
            {
                var readModel = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
                var ValoreAttuale = readModel.GetAbuseCloud(new GetAbuseCloudRequest() { IDSegnalazione = Parameter.IDSegnalazione }).Items[0];

                if (ValoreAttuale.AskmeTicketID.HasValue && !Parameter.AskmeTicketID.HasValue)
                    Parameter.AskmeTicketID = ValoreAttuale.AskmeTicketID;

                if (ValoreAttuale.DataInvioMailAbuso.HasValue && !Parameter.DataInvioMailAbuso.HasValue)
                    Parameter.DataInvioMailAbuso = ValoreAttuale.DataInvioMailAbuso;

                var cloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
                
                cloudModelInterface.UpdateAbuseCloud(Parameter);
                Result = true;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ABUSE_GENERIC)
                {
                    SystemException = e
                };
            }
        }
    }
}