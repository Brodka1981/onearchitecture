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
    public class OPResetProgressTimeRequestChangeDataNoAuth : OperationBase<DTO.ResetProgressTimeRequestChangeDataNoAuthParameter, bool, NullWorkflowOperationValidator<DTO.ResetProgressTimeRequestChangeDataNoAuthParameter>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPResetProgressTimeRequestChangeDataNoAuth(DTO.ResetProgressTimeRequestChangeDataNoAuthParameter parameter) : base(parameter) { }
        
        public override void Run()
        {
            try
            {
                var numMinutesMax =  ConfigurationManager.AppSettings["RequestDataNoAuth.NumMinutesProgressExpire"].ToInt(); 
                var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);
                procedureInterne_ModelInterface.RequestChangeDataNoAuth_ResetExpiredRequestsInProgress(numMinutesMax);
                Result = true;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesRequestChangeDataNoAuth.ERR_RESET_PROGRESSTIME, e))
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