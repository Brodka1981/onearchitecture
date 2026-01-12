using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Connectivity
{
    public class OPUpdateFiberServiceAddressSearch : OperationBase<DTO.UpdateFiberServiceAddressSearchRequest, bool, NullWorkflowOperationValidator<DTO.UpdateFiberServiceAddressSearchRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateFiberServiceAddressSearch(DTO.UpdateFiberServiceAddressSearchRequest parameter) : base(parameter) { }

        public override void Run()
        {
            var deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            try
            {
                deliveryModelInterface.UpdateFiberServiceAddressSearch(Parameter);

                Result = true;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ADDRESSSEARCHLOG_UPDATEFAILURE.AddPar(Parameter.AddressSearchId), ex);
            }
        }

        public override void Reverse()
        {
        }
    }
}