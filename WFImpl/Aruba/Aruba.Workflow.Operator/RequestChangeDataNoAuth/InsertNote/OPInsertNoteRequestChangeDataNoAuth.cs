using System;
using System.Configuration;
using System.Linq;
using System.Collections.Generic;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Interfaces.Model;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.DTO.Enums;
 
using System.Threading.Tasks.Dataflow;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Threading;
using System.Collections;

namespace Aruba.Workflow.Operator
{
    public class OPInsertNoteRequestChangeDataNoAuth : OperationBase<DTO.RequestChangeDataNoAuthNote, bool, NullWorkflowOperationValidator<DTO.RequestChangeDataNoAuthNote>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPInsertNoteRequestChangeDataNoAuth(DTO.RequestChangeDataNoAuthNote parameter) : base(parameter) { }
        
        public override void Run()
        {
            try
            {
                var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);
                procedureInterne_ModelInterface.RequestChangeDataNoAuth_AddNote(Parameter);
                Result = true;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_INSERT_NOTE.AddPar(e.Message));
            }
        }        

        public override void Reverse()
        {
        }
    }

}