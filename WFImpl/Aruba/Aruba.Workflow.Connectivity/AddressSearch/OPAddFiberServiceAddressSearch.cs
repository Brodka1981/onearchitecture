using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPAddFiberServiceAddressSearch : OperationBase<DTO.AddFiberServiceAddressSearchRequest, ReadModel.AddFiberServiceAddressSearchResult, NullWorkflowOperationValidator<DTO.AddFiberServiceAddressSearchRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPAddFiberServiceAddressSearch(DTO.AddFiberServiceAddressSearchRequest parameter) : base(parameter) { }

        public override void Run()
        {
            var deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            try
            {
                int resultId = deliveryModelInterface.AddFiberServiceAddressSearch(Parameter);

                Result = new ReadModel.AddFiberServiceAddressSearchResult { AddressSearchId = resultId };
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ADDRESSSEARCHLOG_INSERTFAILURE, ex);
            }
        }

        public override void Reverse()
        {
        }
    }
}