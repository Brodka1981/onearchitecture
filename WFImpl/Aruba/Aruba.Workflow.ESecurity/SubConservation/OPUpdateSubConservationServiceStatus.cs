using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.ESecurity.ExternalProviders.DocFly;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace Aruba.Workflow.ESecurity.SubConservation
{
    public class OPUpdateSubConservationServiceStatus : OperationBase<UpdateSubConservationServiceStatusRequest, ManageSubConservationServices, NullWorkflowOperationValidator<UpdateSubConservationServiceStatusRequest>>
    {
        #region Private

        private const int DocFlyTimeoutInMs = 2000;
        private readonly DELIVERY_ReadModelInterface _delivery;
        private readonly DELIVERY_ModelInterface _deliveryFullDal;
        private readonly Dictionary<int, DocFlyProvisioningService> _subConsProvisioningService;

        #endregion

        public OPUpdateSubConservationServiceStatus(UpdateSubConservationServiceStatusRequest parameter) : base(parameter)
        {
            _delivery = new DELIVERY_ReadModelInterface(UserContext);
            _deliveryFullDal = new DELIVERY_ModelInterface(UserContext);
            _subConsProvisioningService = new Dictionary<int, DocFlyProvisioningService>();

            #region DocFlySession

            string docFlyApiBaseUri = ConfigurationManager.AppSettings["SubConservation.DocFlyApiBaseUri"];
            if (!docFlyApiBaseUri.EndsWith("/"))
                docFlyApiBaseUri += "/";
            
            int docFlyTimeoutInMs;
            if (!int.TryParse(ConfigurationManager.AppSettings["SubConservation.DocFlyTimeoutInMilliseconds"] ?? "", out docFlyTimeoutInMs))
                docFlyTimeoutInMs = 2000;

            _subConsProvisioningService.Add(
                2,
                new DocFlyProvisioningService(
                    2,
                    docFlyApiBaseUri,
                    ConfigurationManager.AppSettings["SubConservation.DocFlyApiUserName"],
                    ConfigurationManager.AppSettings["SubConservation.DocFlyApiPassword"],
                    docFlyTimeoutInMs
                )
            );

            #endregion DocFlySession

            #region DocFly3Session

            // V3
            docFlyApiBaseUri = ConfigurationManager.AppSettings["SubConservation.DocFly3ApiBaseUri"] ?? "";
            if (!docFlyApiBaseUri.EndsWith("/"))
                docFlyApiBaseUri += "/";

            if (!int.TryParse(ConfigurationManager.AppSettings["SubConservation.DocFly3ApiValidity"] ?? "", out docFlyTimeoutInMs))
                docFlyTimeoutInMs = 2000;

            _subConsProvisioningService.Add(
                3,
                new DocFlyProvisioningService(
                    3,
                    docFlyApiBaseUri,
                    ConfigurationManager.AppSettings["SubConservation.DocFly3ApiUserName"],
                    ConfigurationManager.AppSettings["SubConservation.DocFly3ApiClientSecret"],
                    docFlyTimeoutInMs,
                    ConfigurationManager.AppSettings["SubConservation.DocFly3ApiClientId"],
                    ConfigurationManager.AppSettings["SubConservation.DocFly3Provider"]
                )
            );

            #endregion DocFly3Session
        }

        public override bool CanRetry => true;

        public override bool CanReverse => true;

        public override void Reverse() { }

        public override void Run()
        {
            // Get the service to manage, including canceled.
            var subConsData = _delivery.GetSubConservationService(Parameter.ServiceID, true);

            // Set result
            Result = new ManageSubConservationServices()
            {
                DeletedUnpayedRenewOrder = null,
                TimeStamp = DateTime.Now,
                OperationType = Parameter.Status.Equals(Business.DTO.Enums.ServiceStatus.Suspended)
                    ? SubConservationServiceOperationTypes.Suspend
                    : SubConservationServiceOperationTypes.Delete,
                ServiceID = Parameter.ServiceID,
                OrderID = subConsData?.OrderID,
                CustomerID = subConsData?.CustomerID ?? 0,
                DeliveryResult = new SubConservationDeliveryResult() { Success = false, Error = null },
                DocFlyResult = new SubConservationDocFlyResult() { Success = false, ErrorMessage = null },
            };

            //Service not found on ArubaDelivery
            if (subConsData == null || string.IsNullOrWhiteSpace(subConsData.UserName))
                Result.DeliveryResult.Error = $"SubConservation service details not found for ServiceID: {Parameter.ServiceID}, Username: {subConsData?.UserName}";
            else
            {
                ServiceStatus currentStatus = (ServiceStatus)subConsData.ServiceStatusID;
                bool changeStatusAdmitted = ChangeStatusAdmitted(currentStatus, Parameter.Status);

                // Check if status change is allowed.
                if (!changeStatusAdmitted)
                    Result.DeliveryResult.Error = $"SubConservation status update not allowed: ServiceID = {Parameter.ServiceID}, Current status = {currentStatus}, new status = {Parameter.Status}";
                else
                {
                    Result.DocFlyResult.Success = true;

                    // Changing status from DELETED to NOTACTIVE or from NOTACTIVE back to DELETED hasn't impact on Docfly provisioning.
                    if (!(Parameter.Status.Equals(ServiceStatus.NotActive)
                        || (Parameter.Status.Equals(ServiceStatus.Deleted) && subConsData.ServiceStatusID.Equals((int)ServiceStatus.NotActive))
                         )
                       )
                    {
                        int docFlyVersion = 2;

                        try
                        {
                            docFlyVersion = GetDocFlyVersion(subConsData.UserName);

                            // Docfly V2 only manage ACTIVE, DELETED and SUSPEND status: delivery status DEACTIVATED is turned into docfly status DELETED.
                            if (docFlyVersion.Equals(2) && Parameter.Status.Equals(ServiceStatus.Deactivated))
                                Parameter.Status = ServiceStatus.Deleted;

                            DocFlyResponseResult<GenericResponse> response = null;

                            using (var docFlySession = _subConsProvisioningService[docFlyVersion].SignIn())
                            {
                                response = docFlySession.SetStatus(new StatusRequest()
                                {
                                    Username = subConsData.UserName,
                                    Status = Parameter.Status
                                });
                            }

                            Result.DocFlyResult.Success = response.Success;

                            if (!response.Success)
                                Result.DocFlyResult.ErrorMessage = string.Format("{0:d} - {1}", response.Data?.ErrorType, response.Data?.Error);

                        }
                        catch (Exception ex)
                        {
                            Result.DocFlyResult.Success = false;
                            Result.DocFlyResult.ErrorMessage = $"DocFlyVersion: {docFlyVersion} - Message: {ex.Message ?? "No error information available"} - StackTrace: {ex.StackTrace ?? "No stack trace available"}";
                        }

                    }

                    #region Set the new status on ArubaDelivery

                    if (Result.DocFlyResult.Success)
                    {
                        // Set the new status on ArubaDelivery
                        try
                        {
                            Result.DeliveryResult.Success = _deliveryFullDal.ChangeServiceStatus(subConsData.ServiceID, Parameter.Status);
                        }
                        catch (Exception ex)
                        {
                            Result.DeliveryResult.Success = false;
                            Result.DeliveryResult.Error = "Error changing Delivery ServiceStatus. {0}\n{1}".FormatEx(ex.Message ?? "No error information available", ex.StackTrace ?? "No stack trace available");
                        }
                    }
                    #endregion Set the new status on ArubaDelivery
                }
            }


        }

        private int GetDocFlyVersion(string username)
        {
            DocFlyResponseResult<MigrationStatusResponse> migrationResponse;

            using (DocFlySession session = (DocFlySession)_subConsProvisioningService[2].SignIn())
            {
                migrationResponse = session.GetMigrationStatus(new UsernameRequest()
                {
                    Username = username,
                });

                if (migrationResponse == null)
                    throw new ApplicationException("GetMigrationStatus return null");

                if (!migrationResponse.Success)
                    throw new ApplicationException(migrationResponse.ErrorMessage);

                if (migrationResponse.Data == null)
                    throw new ApplicationException("GetMigrationStatus.Data is null");
            }

            return migrationResponse.Data.GetDocFlyVersionFromMigrationStatus();
        }

        /// <summary>
        /// Check if requested status change is allowed.
        /// </summary>
        /// <param name="currentStatus">Current status of the service</param>
        /// <param name="newStatus">New status of the service</param>
        /// <returns>Returns true if status change is allowed, false if not</returns>
        /// <remarks>Status update allowed:
        /// - if current status is <see cref="ServiceStatus.Active"/> or <see cref="ServiceStatus.Suspended"/> and new status is <see cref="ServiceStatus.Deactivated"/>.
        /// - if current status is <see cref="ServiceStatus.Deleted"/> and new status id <see cref="ServiceStatus.NotActive"/>.
        /// - if current status is <see cref="ServiceStatus.NotActive"/> and new status id <see cref="ServiceStatus.Deleted"/>.
        /// </remarks>
        private bool ChangeStatusAdmitted(ServiceStatus currentStatus, ServiceStatus newStatus)
        {
            switch (newStatus)
            {
                case ServiceStatus.Active:
                case ServiceStatus.Suspended:
                    return false;

                case ServiceStatus.Deactivated:
                    if (currentStatus != ServiceStatus.Active && currentStatus != ServiceStatus.Suspended)
                        return false;
                    break;

                case ServiceStatus.NotActive:
                    if (!currentStatus.Equals(ServiceStatus.Deleted))
                        return false;
                    break;

                case ServiceStatus.Deleted:
                    if (!currentStatus.Equals(ServiceStatus.NotActive))
                        return false;
                    break;

                default:
                    return false;
            }

            return true;
        }

    }
}
