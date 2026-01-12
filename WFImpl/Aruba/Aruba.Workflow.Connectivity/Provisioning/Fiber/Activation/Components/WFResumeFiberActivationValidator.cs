using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFResumeFiberActivationValidator : WorkflowOperationValidatorBase<DTO.ResumeFiberActivationRequest>
    {
        public override void Validate(DTO.ResumeFiberActivationRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            if (!request.IsCustomerRequest && string.IsNullOrWhiteSpace(request.Operator))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATORNOTSPECIFIED);
            }

            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(request.ServiceId);
            if (service == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }

            if (service.Provider != ReadModel.Enums.FiberServiceProvider.OpenFiber)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVIDERNOTSUPPORTED.AddPar(ReadModel.Enums.FiberServiceProvider.OpenFiber));
            }

            bool isMigration = service.ActivationType.IsMigration();

            if (isMigration)
            {
                if (!request.NewActivationAppointmentDate.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_APPOINTMENTDATENOTSPECIFIED);
                }

                if (!ActivationAppointmentDateUtility.IsFormallyValid(request.NewActivationAppointmentDate.Value))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_APPOINTMENTDAYNOTVALID);
                }

                if (request.IsCustomerRequest && !ActivationAppointmentDateUtility.IsMigrationDayValid(request.NewActivationAppointmentDate.Value))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_APPOINTMENTDAYNOTVALID);
                }

                if (!ActivationAppointmentDateUtility.IsMigrationHourValid(request.NewActivationAppointmentDate.Value))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_APPOINTMENTHOURNOTVALID);
                }
            }

            if (request.NewContactData != null)
            {
                if (string.IsNullOrWhiteSpace(request.NewContactData.FirstName))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_CONTACTDATANOTSPECIFIED.AddPar("first name"));
                }

                if (string.IsNullOrWhiteSpace(request.NewContactData.LastName))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_CONTACTDATANOTSPECIFIED.AddPar("last name"));
                }

                if (string.IsNullOrWhiteSpace(request.NewContactData.PhoneNumber))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_CONTACTDATANOTSPECIFIED.AddPar("phone number"));
                }

                if (string.IsNullOrWhiteSpace(request.NewContactData.PhoneCountryCode))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_CONTACTDATANOTSPECIFIED.AddPar("phone country code"));
                }
            }
        }
    }
}