using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFStartFiberActivationValidator : WorkflowOperationValidatorBase<DTO.StartFiberActivationRequest>
    {
        public override void Validate(DTO.StartFiberActivationRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var connectivityReadModelInterface = new CONNECTIVITY_ReadModelInterface(UserContext);

            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(request.ServiceId);
            if (service == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }

            if (request.MigrationId.HasValue)
            {
                ReadModel.FiberServiceMigration migrationData = deliveryReadModelInterface.GetFiberServiceMigration(request.MigrationId.Value);
                if (migrationData == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_MIGRATIONNOTEXIST);
                }

                if (migrationData.MigrationType != FiberServiceMigrationType.IncomingOlo2oloPhase || migrationData.ServiceId != request.ServiceId)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_MIGRATIONDATANOTVALID);
                }
            }

            if (request.NewActivationData != null)
            {
                if (!ActivationAppointmentDateUtility.IsFormallyValid(request.NewActivationData.ActivationAppointmentDay))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_APPOINTMENTDAYNOTVALID);
                }

                if (string.IsNullOrWhiteSpace(request.NewActivationData.ActivationBuildingId))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_INSTALLADDRESSNOTSPECIFIED);
                }

                //ReadModel.ConnectivityCompleteAddress completeAddress = connectivityReadModelInterface.GetCompleteAddressByBuildingId(ConnectivityType.Fiber, request.NewActivationData.ActivationBuildingId);
                //if (completeAddress == null)
                //{
                //    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_INSTALLADDRESSNOTFOUND);
                //}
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