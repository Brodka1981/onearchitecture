using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.Connectivity
{
    public class OPModifyFiberServiceActivationProblem : OperationBase<Business.DTO.FiberServiceActivationProblemRequest, bool, NullWorkflowOperationValidator<Business.DTO.FiberServiceActivationProblemRequest>>

    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        private DELIVERY_ModelInterface deliveryModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public override void Reverse()
        {
        }
        public OPModifyFiberServiceActivationProblem(Business.DTO.FiberServiceActivationProblemRequest parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            try
            {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);

            if (service == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICEACTIVATIONPROBLEM_SERVICE_NOT_FOUND.AddPar(Parameter.ServiceId));
                throw new Exception(string.Format("Service not found for id {0}", Parameter.ServiceId));
            }

                deliveryModelInterface.BeginTransaction();

                //delete all activation problem
                deliveryModelInterface.DeleteFiberServiceActivationProblems(Parameter.ServiceId);

                //add activation problem
                Parameter.FiberServiceActivationProblemTypeIds?.ForEach(fiberServiceActivationProblemTypeId => { 
                    deliveryModelInterface.SetFiberServiceActivationProblem(Parameter.ServiceId, fiberServiceActivationProblemTypeId);
                });

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST.AddPar(ex.Message), ex);
            }
        }
    }
}
