using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    //-------AskMe is dismissed and the PAT doesn't support this operation-----------
    //-------------------------------------------------------------------------------
    public class OPAbuseCloseSupportRequest : OperationBase<DTO.AbuseCloseSupportRequest, DTO.OPAbuseCloseSupportRequestResult, NullWorkflowOperationValidator<DTO.AbuseCloseSupportRequest>>
    {
        private StringBuilder _report;

        public OPAbuseCloseSupportRequest(DTO.AbuseCloseSupportRequest parameter) : base(parameter)
        {
            this._report = new StringBuilder();
        }

        public override bool CanReverse => false;

        public override bool CanRetry => true;

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public override void Run()
        {
            //Result = new DTO.OPAbuseCloseSupportRequestResult(false, string.Empty);

            //var request = this.Parameter;
            //try
            //{
            //    ASKME_ModelInterface askmeModelInterface = new ASKME_ModelInterface(UserContext);
            //    _report.AppendFormat("Closing AskMe support request. AskMeId: {0}, AbuseId: {1}{2}{2}", request.AskmeTicketID, request.AbuseId, Environment.NewLine);
            //    if (MessageCodesNotification.CloudAbuseErrorTest())
            //    {
            //        throw new WorkflowOperationException(MessageCodesNotification.ERR_CLOUDABUSEERRORTEST, "Chiusura");
            //    }
            //    askmeModelInterface.Chiusura(request.AskmeTicketID, request.EsitoInvioEmail, request.EsitoChiusuraRichiesta);
            //    _report.AppendFormat("Closed AskMe support request. AskMeId: {0}, AbuseId: {1}{2}{2}", request.AskmeTicketID, request.AbuseId, Environment.NewLine);
            //    _report.AppendFormat("Operation Closing AskMe support requestcompleted. AskMeId: {0}, AbuseId: {1}", request.AskmeTicketID, request.AbuseId);
            //    Result.Result = true;
            //    Result.Report = _report.ToString();
            //}
            //catch (Exception ex)
            //{
            //    _report.AppendFormat("ERROR Closing AskMe support request. - AskMeId: {0}, AbuseId: {1}, Error Message: {2}{3}{3}", request.AskmeTicketID, request.AbuseId, ex.ToString(), Environment.NewLine);
            //    if (Result == null)
            //    {
            //        Result = new DTO.OPAbuseCloseSupportRequestResult(false, _report.ToString());
            //    }
            //    else
            //    {
            //        Result.Result = false;
            //        Result.Report = _report.ToString();
            //    }
                    
            //    throw new WorkflowOperationException(MessageCodesNotification.ERR_ASKMECLOSEREQUEST_REQUEST_FAILED.AddPar(request.AskmeTicketID), ex);
            //}
        }
    }
}
