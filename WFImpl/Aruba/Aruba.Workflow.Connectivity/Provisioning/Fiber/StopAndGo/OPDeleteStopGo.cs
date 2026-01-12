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
    public class OPDeleteStopGo : OperationBase<DTO.FiberServiceDeleteStopGoRequest, ReadModel.DeleteFiberStopGoResult, NullWorkflowOperationValidator<DTO.FiberServiceDeleteStopGoRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public OPDeleteStopGo(DTO.FiberServiceDeleteStopGoRequest parameter) : base(parameter)
        {
            this.deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.DeleteFiberStopGoResult();

            try
            {
                this.Result = deliveryReadModelInterface.DeleteStopGo(this.Parameter.StopGoID, UserContext.UserName, UserContext.SubjectType.ToString());
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_DELETE_STOPGO, ex.ToString(), null);
            }
        }

        public override void Reverse()
        {

        }
    }


}