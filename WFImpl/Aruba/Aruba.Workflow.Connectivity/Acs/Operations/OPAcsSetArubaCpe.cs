using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using AcsApi = Aruba.Interfaces.Connectivity.Acs;
using DTO = Aruba.Business.DTO.CONNECTIVITY.Acs;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.Acs;

namespace Aruba.Workflow.Connectivity
{
    public class OPAcsSetArubaCpe : OperationBase<DTO.FiberServiceSetArubaCpeRequest, ReadModel.FiberServiceSetArubaCpeResponse, NullWorkflowOperationValidator<DTO.FiberServiceSetArubaCpeRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        private string provisioningCode;
        private AcsApi.IApiClient acsClient;

        public OPAcsSetArubaCpe(DTO.FiberServiceSetArubaCpeRequest parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceSetArubaCpeResponse();

            try
            {
                acsClient = new AcsApi.ApiClient();
                Validate();

                var setArubaCpeResult = acsClient.SetArubaCpe(provisioningCode, Parameter.IsCpePresent);

                if (!setArubaCpeResult.IsSuccess)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_ACS_SETARUBACPE.AddPar(setArubaCpeResult.FaultMessage));
                }
            }
            catch (WorkflowOperationException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_ACS_SETARUBACPE_GENERIC, ex);
            }
        }

        private void Validate()
        {
            var fiberService = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);
            if (fiberService == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_INVALIDSERVICEID);
            }

            if (string.IsNullOrWhiteSpace(fiberService.OFServiceId))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_INVALIDPROVISIONINGCODE);
            }
            
            provisioningCode = fiberService.OFServiceId;
        }

        public override void Reverse()
        {
        }
    }
}
