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
    public class OPTakeOverRequestChangeDataNoAuth : OperationBase<DTO.RequestChangeDataNoAuthTakeOver, bool, NullWorkflowOperationValidator<DTO.RequestChangeDataNoAuthTakeOver>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPTakeOverRequestChangeDataNoAuth(DTO.RequestChangeDataNoAuthTakeOver parameter) : base(parameter) { }
        
        public override void Run()
        {
            try
            {
                var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);
                var procedureInterne_ReadModelInterface = new ProcedureInterne_ReadModelInterface(UserContext);

                var detail = procedureInterne_ReadModelInterface.RequestChangeDataNoAuth_GetRequestDetail(Parameter.RequestId);

                if(detail.State != ReadModel.Enums.RequestChangeDataNoAuthState.New && detail.State != ReadModel.Enums.RequestChangeDataNoAuthState.InProgress)
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_NOT_ALLOWED_IN_STATE.AddPar((int)detail.State));
                }
                else if(detail.State == ReadModel.Enums.RequestChangeDataNoAuthState.InProgress && !Parameter.ForceTake)
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.JUST_TAKEN.AddPar(detail.OperatorModCompany, detail.OperatorMod));
                }

                procedureInterne_ModelInterface.RequestChangeDataNoAuth_TakeOverRequest(Parameter);
                Result = true;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesRequestChangeDataNoAuth.ERR_TAKE_OVER_REQUEST, e))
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