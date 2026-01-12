using Aruba.Interfaces.Common;
using Aruba.Interfaces.Connectivity.MessageNet;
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
    public class OPUpdateFiberServiceVoiceProvisioning : OperationBase<DTO.UpdateFiberServiceVoiceProvisioningRequest, ReadModel.UpdateFiberServiceVoiceProvisioningResult, NullWorkflowOperationValidator<DTO.UpdateFiberServiceVoiceProvisioningRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private ServiceProvisioningLock provisioningLock;

        private DateTime processingDateUtc;
        private int serviceId;
        private ReadModel.FiberService service;

        public OPUpdateFiberServiceVoiceProvisioning(DTO.UpdateFiberServiceVoiceProvisioningRequest parameter) : base(parameter) { }

        public override void Run()
        {
            Result = new ReadModel.UpdateFiberServiceVoiceProvisioningResult();

            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);

            if (!string.IsNullOrEmpty(Parameter.ClientID))
            {
                try
                {
                    var messageNetServiceProvider = MessageNetServiceProviderFactory.GetProvider();
                    var userInfoMessageNet = messageNetServiceProvider.GetUserInfo(Parameter.ClientID);

                    if (userInfoMessageNet == null)
                        throw new Exception();
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_CLIENTIDNOTVALID, ex.ToString(), null);
                }
            }

            try
            {
                this.Result = deliveryReadModelInterface.UpdateFiberServiceVoiceProvisioning(this.Parameter.ServiceID, this.Parameter.MigrationCode,
                                                                                             this.Parameter.Status, this.Parameter.ClientID,
                                                                                             this.Parameter.PhoneNumber, this.Parameter.Uri,
                                                                                             this.Parameter.IsNumberPortability);
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_UPDATEFIBERSERVICEVOICEPROVISIONING.AddPar("Fibra Voice"), ex.ToString(), null);
            }
        }

        public override void Reverse()
        {

        }
    }
}
