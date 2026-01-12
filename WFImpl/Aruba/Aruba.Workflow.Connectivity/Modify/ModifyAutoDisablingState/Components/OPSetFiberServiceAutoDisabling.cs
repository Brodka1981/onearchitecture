using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPSetFiberServiceAutoDisabling : OperationBase<DTO.SetFiberAutoDisablingRequest, ReadModel.SetFiberAutoDisablingRequestResult, NullWorkflowOperationValidator<DTO.SetFiberAutoDisablingRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPSetFiberServiceAutoDisabling(DTO.SetFiberAutoDisablingRequest parameter) : base(parameter) { }

        private DELIVERY_ModelInterface deliveryModelInterface;

        private int serviceId;

        public override void Run()
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            serviceId = Parameter.ServiceId;

            try
            {
                SetAutoDisabling();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_SETAUTODISABLING_OPERATIONFAILURE, ex);
            }
        }

        private void SetAutoDisabling()
        {
            try
            {
                deliveryModelInterface.BeginTransaction();

                if (Parameter.IsAutoSuspensionEnabled.HasValue)
                {
                    deliveryModelInterface.SetFiberServiceAutoSuspension(serviceId, Parameter.IsAutoSuspensionEnabled.Value);

                    if (!Parameter.IsAutoSuspensionEnabled.Value)
                    {
                        deliveryModelInterface.SetFiberServiceAutoSuspensionRequest(serviceId, false);
                    }
                }

                if (Parameter.IsAutoDeactivationEnabled.HasValue)
                {
                    deliveryModelInterface.SetFiberServiceAutoDeactivation(serviceId, Parameter.IsAutoDeactivationEnabled.Value);

                    if (!Parameter.IsAutoDeactivationEnabled.Value)
                    {
                        deliveryModelInterface.SetFiberServiceAutoDeactivationRequest(serviceId, false);
                    }
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }
        }

        public override void Reverse()
        {
        }
    }
}