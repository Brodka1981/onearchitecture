using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProgramStopAndGo : OperationBase<DTO.FiberServiceStopGoRequest, ReadModel.ProgramFiberServiceStopGoResult, NullWorkflowOperationValidator<DTO.FiberServiceStopGoRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public OPProgramStopAndGo(DTO.FiberServiceStopGoRequest parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.ProgramFiberServiceStopGoResult();

            try
            {
                Result = deliveryReadModelInterface.ProgramStopGo(Parameter.ServiceId, Parameter.StartDate /*, this.Parameter.StopDate*/);
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_PROGRAM_STOPGO, ex.ToString(), null);
            }
        }

        public override void Reverse()
        {

        }
    }


}
