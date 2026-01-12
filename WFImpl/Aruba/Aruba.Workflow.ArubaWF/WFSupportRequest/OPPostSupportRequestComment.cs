using Aruba.Business.ReadModel.Enums;
using Askme = Aruba.Interfaces.Askme;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Askme;
using Aruba.Business.ReadModel.AUTH;

namespace Aruba.Workflow.ArubaWF.WFSupportRequest
{
    //-------AskMe is dismissed and the PAT doesn't support this operation-----------
    //-------------------------------------------------------------------------------
    public class OPPostSupportRequestComment : OperationBase<DTO.PostSupportRequestComment, bool, NullWorkflowOperationValidator<DTO.PostSupportRequestComment>>
    {
        //private ASKME_ReadModelInterface _askmeReadModelInterface;
        //private ASKME_ModelInterface _askmeModelInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPostSupportRequestComment(DTO.PostSupportRequestComment parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            //try
            //{
            //    _askmeModelInterface = new ASKME_ModelInterface(UserContext);
            //    _askmeReadModelInterface = new ASKME_ReadModelInterface(UserContext);

            //    var request = _askmeReadModelInterface.GetSupportRequest(Parameter.RequestId);
            //    var user = _askmeReadModelInterface.GetSupportRequestUser(UserContext.UserName);
            //    if (user == null)
            //        throw new WorkflowOperationException(MessageCodesAskme.ERR_SUPPORTREQUEST_GET_USER_FAILED);

            //    if (UserContext.Provider == AuthProviders.AuthProvider_Cloud && (request.ServiceCode != "CLOUD" || request.AssetCode != "CLOUD"))
            //        throw new WorkflowOperationException(MessageCodesAskme.VLD_SUPPORTREQUEST_INVALID_USER_TYPE);

            //    if (request.Status == Business.ReadModel.SupportRequestStatus.Suspended)
            //        Result = _askmeModelInterface.AddSuspendedSupportRequestComment(user.Id, Parameter);
            //    else
            //        Result = _askmeModelInterface.AddSupportRequestComment(user.Id, Parameter);
            //}
            //catch (AskmeOperationException e)
            //{
            //    throw new WorkflowOperationException(ASKME_ModelInterface.FormatGeneric(MessageCodesAskme.ERR_SUPPORTREQUEST_APICALL_FAILED, e.Message),e);
            //}
            //catch (WorkflowOperationException e)
            //{
            //    throw e;
            //}
            //catch (Exception e)
            //{
            //    throw new WorkflowOperationException(MessageCodesAskme.ERR_SUPPORTREQUEST_ADD_COMMENT_FAILED, e);                
            //}
        }

        public override void Reverse()
        {
        }        
    }
}