using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Helpers;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
 
using System.Threading.Tasks.Dataflow;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPDeleteRequestChangeDataNoAuthAttachment : OperationBase<DTO.RequestChangeDataNoAuthAttachmentDeleteRequest, bool, NullWorkflowOperationValidator<DTO.RequestChangeDataNoAuthAttachmentDeleteRequest>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPDeleteRequestChangeDataNoAuthAttachment(DTO.RequestChangeDataNoAuthAttachmentDeleteRequest parameter) : base(parameter) { }
        
        public override void Run()
        {
            try
            {

                var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);
                var sharedObjectStorageInterface = new SharedObjectStorageInterface(Parameter.BaseUrlApi,Parameter.Token,Parameter.TenantName);

                string IDObjectStorage = procedureInterne_ModelInterface.GetIdObject(Parameter.RequestId,Parameter.Name);
                procedureInterne_ModelInterface.RequestChangeDataNoAuth_RemoveRequestAttachment(Parameter);

                var removed = sharedObjectStorageInterface.RequestChangeDataNoAuth_DeleteAttachmentFileInSharedObjectStorage(IDObjectStorage);
                Result = removed;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_DELETE_REQUEST.AddPar(e.Message));
            }
        }        

        public override void Reverse()
        {
        }
    }

}