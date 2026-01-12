using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.ReverseDNS;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.Managment.DAL.FullDAL;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core;
using System.Data.Entity.Core.Objects;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.Interfaces.Model
{
    public partial class DELIVERY_ModelInterface : ModelInterfaceBase
    {
        private readonly ArubaDeliveryFullDAL _arubaDeliveryFullDAL;
        private readonly CUST_ReadModelInterface cust_ReadModelInterface;
        private readonly DELIVERY_ReadModelInterface _deliveryReadModelInterface;
        private System.Data.Entity.DbContextTransaction _deliveryTransaction;

        public DELIVERY_ModelInterface(UserContext userContext)
             : base(userContext)
        {
            _arubaDeliveryFullDAL = new ArubaDeliveryFullDAL();
            _deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            cust_ReadModelInterface = new CUST_ReadModelInterface(userContext);
        }
        public ArubaDeliveryFullDAL GetDAL()
        {
            return _arubaDeliveryFullDAL;
        }

        public SetServiceDeliveryStatusResult SetServiceDeliveryStatus(ServiceDeliveryStatusSetting serviceDeliveryStatusSetting)
        {
            _arubaDeliveryFullDAL.Context.SetServiceDeliveryStatus(serviceDeliveryStatusSetting.ServiceID,
                (int?)serviceDeliveryStatusSetting.DeliveryStatus, serviceDeliveryStatusSetting.DeliveryMessage,
                DateTime.UtcNow);

            return new SetServiceDeliveryStatusResult { };
        }

        public void BeginTransaction()
        {
            _deliveryTransaction = _arubaDeliveryFullDAL.Context.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
        }

        public void RollbackTransaction()
        {
            if (_deliveryTransaction != null)
            {
                _deliveryTransaction.Rollback();
                _deliveryTransaction.Dispose();
                _deliveryTransaction = null;
            }
        }

        public bool RollbackTransactionSafe()
        {
            try
            {
                RollbackTransaction();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void CommitTransaction()
        {
            if (_deliveryTransaction != null)
            {
                _deliveryTransaction.Commit();
                _deliveryTransaction.Dispose();
                _deliveryTransaction = null;
            }
        }

        public CreateOffice365Result CreateOffice365Service(CreateOffice365Service createOffice365Service)
        {
            var serviceID_ObjectParameter = new ObjectParameter("ServiceID", typeof(int));
            var companyID = cust_ReadModelInterface.GetCompanyIdByCode(createOffice365Service.CompanyCode);

            _arubaDeliveryFullDAL.Context.CreateOffice365Service(
                serviceID_ObjectParameter,
                null,
                companyID,
                createOffice365Service.CustomerID,
                (int)Business.DTO.Enums.ProvisioningType.Office365,
                createOffice365Service.ArticleID,
                createOffice365Service.Quantity,
                (int)ServiceStatus.Created,
                createOffice365Service.OrderID,
                createOffice365Service.PrimaryDomainName,
                DateTime.UtcNow,
                UserContext.UserName,
                createOffice365Service.Duration,
                createOffice365Service.UserID,
                createOffice365Service.Username,
                createOffice365Service.UserNameMicrosoft,
                createOffice365Service.PartnerCenterCustomerId,
                createOffice365Service.CustomerAdminUserName,
                createOffice365Service.DomainConfigurationTypeID);

            if (createOffice365Service.CorrelationServiceID.HasValue)
            {
                _arubaDeliveryFullDAL.Context.UpdateOffice365ServiceCopyFromCorrelationServiceID((int)serviceID_ObjectParameter.Value, createOffice365Service.CorrelationServiceID.Value);
            }

            return new CreateOffice365Result
            {
                ServiceID = (int)serviceID_ObjectParameter.Value
            };
        }

        public int CreateNewDeliveryService(DTO.DeliveryService service)
        {
            var serviceID_ObjectParameter = new ObjectParameter("ServiceID", typeof(int));

            _arubaDeliveryFullDAL.Context.CreateService(
                service.CompanyID,
                service.CustomerID,
                service.ParentServiceID,
                (int)service.ProvisioningType,
                (int)service.ClassOfService,
                service.Quantity,
                service.OrderID,
                service.LoginID,
                service.Login,
                serviceID_ObjectParameter);

            return (int)serviceID_ObjectParameter.Value;
        }

        public void CreateSubConservationService(SubConservationService service)
        {
            _arubaDeliveryFullDAL.Context.CreateSubConservationService(
                service.ServiceId,
                service.NClasses,
                service.NGBStorage,
                service.NUsers,
                service.NArchives,
                service.PECAddress,
                service.UserName,
                service.Duration);
        }

        public void CreateSpidIdentityService(SpidIdentityService service)
        {
            _arubaDeliveryFullDAL.Context.CreateSpidIdentityService(
                service.ServiceId,
                service.IdentificationTypeCode,
                service.IdentityTypeCode);
        }

        public void CreateSpidOTPService(SpidOTPService service)
        {
            _arubaDeliveryFullDAL.Context.CreateSpidOTPService(
                service.ServiceId,
                service.OTPTypeProductCode,
                service.Duration,
                service.Quantity);
        }

        public void CreateSpidL3Service(SpidL3Service service)
        {

            _arubaDeliveryFullDAL.Context.CreateSpidL3Service(
                service.ServiceId,
                service.L3TypeProductCode,
                service.Duration,
                service.Quantity);
        }

        public void CreateSpidIdentitySubaccount(CustomerSubAccount subAccount)
        {
            _arubaDeliveryFullDAL.Context.CreateSpidIdentitySubAccount(
                subAccount.ServiceId,
                subAccount.Nome,
                subAccount.ParentIdentityId
                );
        }

        public void SetItemsAsProcessed(int serviceID, int itemID)
        {
            var items = _arubaDeliveryFullDAL.Context.SetServiceItemAsProcessed(serviceID, itemID);
        }

        public SetOffice365ExpiredDateResult SetOffice365ServiceAsExpired(int idService, DateTime expiredDate)
        {
            _arubaDeliveryFullDAL.Context.SetServiceExpiredDate(idService, expiredDate);

            return new SetOffice365ExpiredDateResult() { Success = true };
        }

        public void SetOffice365ServiceDeleted(int? gracePeriod)
        {
            _arubaDeliveryFullDAL.Context.SetOffice365ServiceDeleted(gracePeriod);
        }

        public void EnqueueReverseDns(string ip, string[] hostnames)
        {
            string hosts = null;
            if (hostnames != null)
                hosts = string.Join(";", hostnames);
            _arubaDeliveryFullDAL.Context.DNS_EnqueueReverseDns(ip, hosts);
        }

        public void SetInsertedReverseDns(string ip)
        {
            _arubaDeliveryFullDAL.Context.DNS_SetInsertedReverseDns(ip);
        }

        public void DeleteReverseDnsQueueByIp(string ip)
        {
            _arubaDeliveryFullDAL.Context.DNS_DeleteReverseDnsQueueByIp(ip);
        }

        public bool ChangeServiceStatus(int serviceId, Business.DTO.Enums.ServiceStatus status)
        {
            return _arubaDeliveryFullDAL.Context.ChangeServiceStatus(serviceId, (int)status, null, null,
                DateTime.Now, UserContext?.UserName) > 0;
        }

        public void ChangeServiceActivationDate(int serviceId, DateTime activatedOnUtc, DateTime expiresOnUtc)
        {
            _arubaDeliveryFullDAL.Context.ChangeServiceActivationDate(serviceId, activatedOnUtc, expiresOnUtc);
        }

        public void SetServiceExpirationDate(int idService, DateTime expirationDate)
        {
            _arubaDeliveryFullDAL.Context.SetServiceExpiredDate(idService, expirationDate);
        }

        public int SslInsertRenewLog(string processId, Nullable<System.DateTime> startTime, Nullable<System.DateTime> endTime, Nullable<int> serviceId, string domainName, Nullable<int> orderId, Nullable<System.DateTime> expiryDate, Nullable<bool> hasInstallation, Nullable<bool> domainExpiredOrNotValidOrder, string objectSerialized, bool hasError, string error, string activeItemAddedWithoutInstallation)
        {
            return _arubaDeliveryFullDAL.Context.USP_Ssl_InsertLogRenew(processId, startTime, endTime, serviceId, orderId, domainName, expiryDate, hasInstallation, domainExpiredOrNotValidOrder, objectSerialized, hasError, error, activeItemAddedWithoutInstallation);
        }

        public int SslUpdateRenewLogWithCheckInstallation(int logId, string domainName, string message, int maxAttempt, int minDelayMilliseconds, int maxDelayMilliseconds)
        {
            var _oldCommandTimeout = _arubaDeliveryFullDAL.Context.Database.CommandTimeout;
            _arubaDeliveryFullDAL.Context.Database.CommandTimeout = 180; // seconds

            int _currentAttempt = 1;
            int _pow = 1;
            int _maxAttempt = maxAttempt;
            int _minDelayMilliseconds = minDelayMilliseconds;
            int _maxDelayMilliseconds = maxDelayMilliseconds;
            int _result = 0;

            while (_currentAttempt < _maxAttempt)
            {
                try
                {
                    _result = _arubaDeliveryFullDAL.Context.USP_SslUpdateRenewLogWithCheckInstallation(logId, domainName, message);

                    _currentAttempt = _maxAttempt; // structured exit
                }
                catch (Exception e)
                {
                    if (_currentAttempt < _maxAttempt)
                    {
                        _currentAttempt++;

                        // Exponential Backoff
                        _pow <<= 1;
                        int delay = Math.Min(_minDelayMilliseconds * (_pow - 1) / 2, _maxDelayMilliseconds);
                        System.Threading.Thread.Sleep(delay); // Wait milliseconds
                    }
                    else
                    {
                        throw e;
                    }
                }
            }

            _arubaDeliveryFullDAL.Context.Database.CommandTimeout = _oldCommandTimeout;

            return _result;
        }

        public bool TryUpdateActivatedSubConservationServiceData(
            int serviceId,
            string username,
            DateTime activatedOn,
            DateTime expiresOn,
            out int errorCode,
            out string errorMessage)
        {

            ObjectParameter errorDesc = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValue = new ObjectParameter("returnValue", typeof(int));

            _arubaDeliveryFullDAL.Context.UpdateSubConservationServiceData(
                serviceId,
                null,
                null,
                username,
                null,
                activatedOn,
                expiresOn,
                (int)ServiceStatus.Active,
                errorDesc,
                returnValue);

            errorMessage = (errorDesc.Value ?? "unknown error.").ToString();
            errorCode = returnValue.Value is int ? (int)returnValue.Value : 0;

            return errorCode == 1;
        }

        public bool TryUpdateSubConservationServiceData(int serviceId, int? nClasses, int? nGbStorage, string username, int? duration, DateTime? activatedOn, DateTime? expiresOn, ServiceStatus? serviceStatus, out int errorCode, out string errorMessage)
        {
            ObjectParameter errorDesc = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValue = new ObjectParameter("returnValue", typeof(int));

            _arubaDeliveryFullDAL.Context.UpdateSubConservationServiceData(serviceId, nClasses, nGbStorage, username, duration, activatedOn, expiresOn, serviceStatus.HasValue ? (int)serviceStatus : default(int?), errorDesc, returnValue);

            errorMessage = (errorDesc.Value ?? "unknown error.").ToString();
            errorCode = returnValue.Value is int ? (int)returnValue.Value : 0;

            return errorCode == 1;
        }

        public bool TryUpdateRootSpidServiceProvisioningDataExt(
            int serviceId,
            string identityId,
            string encryptedIdentityId,
            int state,
            DateTime? activateOnUtc,
            int durationYears,
            out int errorCode, out string errorMessage)
        {
            ObjectParameter errorDesc = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValue = new ObjectParameter("returnValue", typeof(int));

            _arubaDeliveryFullDAL.Context.UpdateRootSpidServiceProvisioningData(
                serviceId,
                identityId,
                encryptedIdentityId,
                state, //(int)ServiceStatus.Active,
                activateOnUtc,
                durationYears,
                errorDesc,
                returnValue);

            errorMessage = (errorDesc.Value ?? "unknown error.").ToString();
            errorCode = returnValue.Value is int ? (int)returnValue.Value : 0;

            return errorCode == 1;
        }

        public bool TryUpdateRootSpidServiceProvisioningData(
            int serviceId,
            string identityId,
            string encryptedIdentityId,
            int duration,
            out int errorCode, out string errorMessage)
        {
            ObjectParameter errorDesc = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValue = new ObjectParameter("returnValue", typeof(int));

            _arubaDeliveryFullDAL.Context.UpdateRootSpidServiceProvisioningData(
                serviceId,
                identityId,
                encryptedIdentityId,
                (int)ServiceStatus.Active,
                null,
                duration / 12,
                errorDesc,
                returnValue);

            errorMessage = (errorDesc.Value ?? "unknown error.").ToString();
            errorCode = returnValue.Value is int ? (int)returnValue.Value : 0;

            return errorCode == 1;
        }

        public bool TryUpdateRootSpidServiceIdentytyId(
            int serviceId,
            string identityId,
            string encryptedIdentityId,
            out int errorCode, out string errorMessage)
        {
            ObjectParameter errorDesc = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValue = new ObjectParameter("returnValue", typeof(int));

            _arubaDeliveryFullDAL.Context.UpdateRootSpidServiceIdentityId(
                serviceId,
                identityId,
                encryptedIdentityId,
                errorDesc,
                returnValue);

            errorMessage = (errorDesc.Value ?? "unknown error.").ToString();
            errorCode = returnValue.Value is int ? (int)returnValue.Value : 0;

            return errorCode == 1;
        }

        public bool TryUpdateSpidL3ServiceProvisioningData(int serviceID, int? deviceId, int state, out int errorCode, out string errorMessage)
        {
            ObjectParameter errorDesc = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValue = new ObjectParameter("returnValue", typeof(int));

            _arubaDeliveryFullDAL.Context.UpdateSpidL3ServiceProvisioningData(serviceID, deviceId, state, null, errorDesc, returnValue);

            errorMessage = (errorDesc.Value ?? "unknown error.").ToString();
            errorCode = returnValue.Value is int ? (int)returnValue.Value : 0;

            return errorCode == 1;
        }


        public bool TryUpdateSpidOtpServiceProvisioningData(int serviceId, int? deviceId, ServiceStatus activationStatus,
            DateTime? expirationDate, out int errorCode, out string errorMessage)
        {
            ObjectParameter errorDesc = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValue = new ObjectParameter("returnValue", typeof(int));

            _arubaDeliveryFullDAL.Context.UpdateSpidOtpServiceProvisioningData_V2(
                serviceId,
                deviceId,
                (int)activationStatus,
                null,
                expirationDate,
                errorDesc,
                returnValue);

            errorMessage = (errorDesc.Value ?? "unknown error.").ToString();
            errorCode = returnValue.Value is int ? (int)returnValue.Value : 0;

            return errorCode == 1;
        }

        public bool TryUpdateSpidOtpServiceProvisioningDataExt(int serviceId, Nullable<int> deviceId, DateTime activationDate, int state, out int errorCode, out string errorMessage)
        {
            ObjectParameter errorDesc = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValue = new ObjectParameter("returnValue", typeof(int));

            _arubaDeliveryFullDAL.Context.UpdateSpidOtpServiceProvisioningData(
                serviceId,
                deviceId,
                state,
                activationDate,
                errorDesc,
                returnValue);

            errorMessage = (errorDesc.Value ?? "unknown error.").ToString();
            errorCode = returnValue.Value is int ? (int)returnValue.Value : 0;

            return errorCode == 1;
        }

        public bool TryInsertServiceNote(int serviceId, string text, string @operator, int? priority = null)
        {
            bool result;
            try
            {
                _arubaDeliveryFullDAL.Context.USP_InsertServiceNote(serviceId, text, @operator, priority);
                result = true;
            }
            catch
            {
                result = false;
            }

            return result;
        }

        public void InsertServiceNote(int serviceId, string text, string @operator, int? priority = null)
        {
            _arubaDeliveryFullDAL.Context.USP_InsertServiceNote(serviceId, text, @operator, priority);
        }

        public void AddServiceOrdersToProcess(Business.DTO.ServiceOrderToProcess serviceOrderToProcess)
        {
            _arubaDeliveryFullDAL.Context.AddServiceOrdersToProcess(
                serviceOrderToProcess.ServiceId,
                serviceOrderToProcess.OrderId);
        }

        public void ResetServiceOrderToProcess(int serviceId, int orderId, string error = null)
        {
            _arubaDeliveryFullDAL.Context.ResetServiceOrderToProcess(serviceId, orderId, error);
        }

        public void MarkServiceOrderAsProcessed(int serviceId, int orderId)
        {
            _arubaDeliveryFullDAL.Context.MarkServiceOrderAsProcessed(serviceId, orderId);
        }

        public ChangeServiceStatusResult ChangeOffice365Status(int idService, int ServiceStatusID, int? quantity, DateTime? expirationDate, DateTime? activationDate, DateTime? deactivationDate, DateTime? provisionedOnUtc, string provisioinedBy, DateTime? suspendedOnUtc, string userNameMicrosoft)
        {
            _arubaDeliveryFullDAL.Context.ChangeOffice365Status(idService, ServiceStatusID, quantity, expirationDate, activationDate, deactivationDate, provisionedOnUtc, provisioinedBy, suspendedOnUtc, userNameMicrosoft);
            return new ChangeServiceStatusResult() { Success = true };
        }

        public int CreateOffice365RefreshToken(string value, bool invalid, DateTime createdOnUtc, string createdBy)
        {
            var identityParam = new ObjectParameter("ID", typeof(int));
            var secureValue = new SecureString(value);

            _arubaDeliveryFullDAL.Context.USP_Office365RefreshTokens_Create(secureValue.SecureData, invalid, createdOnUtc, createdBy, identityParam);

            return (int)identityParam.Value;
        }

        public int InvalidateOffice365RefreshToken(int id)
        {
            return _arubaDeliveryFullDAL.Context.USP_Office365RefreshTokens_Invalidate(id);
        }

        public int ChangeDomainNames(int serviceId, string primaryDomainName)
        {
            var result = _arubaDeliveryFullDAL.Context.USP_ChangeOffice365DomainNamesByServiceID(serviceId, primaryDomainName);
            return result;
        }

        public void SetOffice365MicrosoftData(int serviceID, string userNameMicrosoft, string partnerCenterCustomerId, string arubaAdminPartnerCenterCustomerUserId, string arubaAdminUserName, string customerAdminPartnerCenterCustomerUserId, string customerAdminUserName, string subscriptionId, string office365DomainNameVerificationLabel, bool office365DomainNameVerified, int domainConfigurationTypeId)
        {
            _arubaDeliveryFullDAL.Context.SetOffice365MicrosoftData(serviceID, userNameMicrosoft, partnerCenterCustomerId, arubaAdminPartnerCenterCustomerUserId, arubaAdminUserName, customerAdminPartnerCenterCustomerUserId, customerAdminUserName, subscriptionId, office365DomainNameVerificationLabel, office365DomainNameVerified, domainConfigurationTypeId);
        }

        public void SetOffice365ServiceDuration(int serviceID, int duration)
        {
            _arubaDeliveryFullDAL.Context.USP_SetOffice365ServiceDuration(serviceID, duration);
        }

        public bool TryUpdateSpidIdentityIdentificationType(int serviceId, string newIdentificationTypeCode,
            out int errorCode, out string errorMessage)
        {
            ObjectParameter errorDesc = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValue = new ObjectParameter("returnValue", typeof(int));

            _arubaDeliveryFullDAL.Context.UpdateSpidIdentityIdentificationType(serviceId,
                newIdentificationTypeCode, errorDesc, returnValue);

            errorMessage = (errorDesc.Value ?? "unknown error.").ToString();
            errorCode = returnValue.Value is int ? (int)returnValue.Value : 0;

            return errorCode == 1;
        }

        public void UpdateSpidService(int? serviceId, string credentialId, int? levelType, DateTime? activationDateUtc, DateTime? expirationDateUtc, int? statusId)
        {
            _arubaDeliveryFullDAL.Context.UpdateSpidService(serviceId, credentialId, levelType, activationDateUtc, expirationDateUtc, statusId);
        }

        public void UpdateSpidOtpService(int? serviceId, int? credentialId, int? otpType, int? quantityToUpdate, int? durationToUpdate)
        {
            _arubaDeliveryFullDAL.Context.UpdateSpidOTPService(serviceId, credentialId, otpType, quantityToUpdate, durationToUpdate);
        }

        public void UpdateSpidL3Service(int? serviceId, int? credentialId, int? l3Type, int? quantitytoUpdate, int? durationtoUpdate)
        {
            _arubaDeliveryFullDAL.Context.UpdateSpidL3Service(serviceId, credentialId, l3Type, quantitytoUpdate, durationtoUpdate);
        }

        public bool PostDeliveredSpidOtpService(int serviceID, int durationInMonth, out int errorCode, out string errorMessage)
        {
            ObjectParameter errorDesc = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValue = new ObjectParameter("returnValue", typeof(int));

            _arubaDeliveryFullDAL.Context.USP_SPID_PostDeliveredSpidOtpService(serviceID, durationInMonth, errorDesc, returnValue);

            errorMessage = (errorDesc.Value ?? "unknown error.").ToString();
            errorCode = returnValue.Value is int ? (int)returnValue.Value : 0;

            return errorCode == 1;
        }

        public void UpdateOffice365Service(int serviceID, int domainConfigurationTypeID, string customerAdminUserName, string primaryDomainName)
        {
            if (serviceID == 0)
                return;

            _arubaDeliveryFullDAL.Context.UpdateOffice365Services(serviceID, domainConfigurationTypeID, customerAdminUserName, primaryDomainName);
        }

        public bool DeleteSpidService(int serviceID, out int errorCode, out string errorMessage)
        {
            ObjectParameter errorDesc = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValue = new ObjectParameter("returnValue", typeof(int));

            _arubaDeliveryFullDAL.Context.DeleteSpidService(serviceID, errorDesc, returnValue);

            errorMessage = (errorDesc.Value ?? "unknown error.").ToString();
            errorCode = returnValue.Value is int ? (int)returnValue.Value : 0;

            return errorCode == 1;
        }

        public void SwiteEnqueueExpiredDomains(string xmlStream)
        {
            _arubaDeliveryFullDAL.Context.SwiteEnqueueExpiredDomains(xmlStream);
        }

        public void SwiteEnqueueExpiredDomains(string guid, DateTime? unprovisionStartOnUtc, DateTime? unprovisionEndOnUtc, int? status, string errorMessage)
        {
            _arubaDeliveryFullDAL.Context.SwiteQueueUpdateStatus(guid, unprovisionStartOnUtc, unprovisionEndOnUtc, status, errorMessage);
        }

        public void FlazioEnqueueExpiredDomains(string xmlStream)
        {
            _arubaDeliveryFullDAL.Context.FlazioEnqueueExpiredDomains(xmlStream);
        }

        public void FlazioEnqueueExpiredDomains(string guid, DateTime? unprovisionStartOnUtc, DateTime? unprovisionEndOnUtc, int? status, string errorMessage)
        {
            _arubaDeliveryFullDAL.Context.FlazioQueueUpdateStatus(guid, unprovisionStartOnUtc, unprovisionEndOnUtc, status, errorMessage);
        }


        public int CreateService(SaveDocFlyImportSubConservationServiceRequest service)
        {
            var serviceID_ObjectParameter = new ObjectParameter("ServiceID", typeof(int));

            _arubaDeliveryFullDAL.Context.CreateServiceForSubConservation(
                service.CompanyID,
                service.CustomerID,
                null,
                (int)service.ProvisioningType,
                (int)service.ClassOfService,
                service.Quantity,
                null,
                (int)ServiceStatuses.Importing,
                service.ExpireOnUtc,
                service.LoginID,
                service.Login,
                serviceID_ObjectParameter);

            return (int)serviceID_ObjectParameter.Value;
        }

        public bool UpdateSubConservationServicesDocFlyImportServiceId(string username, int serviceId, out int errorCode, out string errorMessage)
        {
            ObjectParameter errorDesc = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValue = new ObjectParameter("returnValue", typeof(int));

            _arubaDeliveryFullDAL.Context.UpdateSubConservationServicesDocFlyImportServiceId(
                username,
                serviceId,
                errorDesc,
                returnValue);

            errorMessage = (errorDesc.Value ?? "unknown error.").ToString();
            errorCode = returnValue.Value is int ? (int)returnValue.Value : 0;

            return errorCode == 1;
        }


        public bool CreateSubConservationServicesDocFlyImport(string userName, DateTime expireDate, string email, out string errorMessage)
        {
            ObjectParameter errorDescParam = new ObjectParameter("DescErrore", typeof(string));
            ObjectParameter returnValueParam = new ObjectParameter("Return", typeof(int));

            var queryResult = _arubaDeliveryFullDAL.Context.CreateSubConservationServicesDocFlyImport(userName, expireDate, email, errorDescParam, returnValueParam);

            errorMessage = errorDescParam.Value.ToStringEx();
            return (int)returnValueParam.Value == 1;
        }

        public bool DisableSubConservationServicesDocFlyImport(string userName, out string errorMessage)
        {
            ObjectParameter errorDescParam = new ObjectParameter("DescErrore", typeof(string));
            ObjectParameter returnValueParam = new ObjectParameter("Return", typeof(int));

            var queryResult = _arubaDeliveryFullDAL.Context.DisableSubConservationServicesDocFlyImport(userName, errorDescParam, returnValueParam);

            errorMessage = errorDescParam.Value.ToStringEx();
            return (int)returnValueParam.Value == 1;
        }

        public bool UpdateServiceLogin(int serviceId, int? loginId, string login, out int errorCode, out string errorMessage)
        {
            ObjectParameter errorDesc = new ObjectParameter("DescErrore", typeof(string));
            ObjectParameter returnValue = new ObjectParameter("Return", typeof(int));

            _arubaDeliveryFullDAL.Context.UpdateServiceLogin(
                serviceId,
                loginId,
                login,
                errorDesc,
                returnValue);

            errorMessage = (errorDesc.Value ?? "unknown error.").ToString();
            errorCode = returnValue.Value is int ? (int)returnValue.Value : 0;

            return errorCode == 1;
        }

        public int CreateFiberService(DTO.FiberService service)
        {
            var result = new ObjectParameter("ServiceId", typeof(int));

            _arubaDeliveryFullDAL.Context.CreateFiberService(
                service.CompanyId,
                (int)service.ProvisioningType,
                (int)service.ClassOfService,
                service.OrderID,
                service.CustomerID,
                service.LoginID,
                service.Login,
                service.CreatedOnUtc,
                service.FiberServiceTypeCode,
                (int)service.ConnectivityStatus,
                (int)service.InternalStatus,
                service.Duration,
                service.ContactFirstName,
                service.ContactLastName,
                service.ContactPhoneNumber,
                service.ContactPhoneCountryCode,
                service.ActivationBuildingId,
                service.ActivationEgonAddressNumberId,
                service.ActivationCity,
                service.ActivationAddress,
                service.ActivationAddressNumber,
                service.ActivationZipCode,
                service.ActivationIstatCode,
                service.ActivationProvinceCode,
                service.ActivationAppointmentDate,
                (int)service.ActivationAppointmentStatus,
                service.POP,
                service.RouterTypeCode,
                service.SupportTypeCode,
                service.ActivationBillingTypeCode,
                (int)service.ActivationType,
                service.PriceListCode,
                service.AreaCode,
                (int)service.ConnectionType,
                (int?)service.ConnectionTypeVariant,
                service.EstimatedDownloadMbps?.ToString(CultureInfo.InvariantCulture),
                service.EstimatedUploadMbps?.ToString(CultureInfo.InvariantCulture),
                result
            );

            return (int)result.Value;
        }

        public void SetFiberServiceAutoRenewFrequency(int serviceId, int? frequency)
        {
            if (frequency == 0)
            {
                frequency = null;
            }

            _arubaDeliveryFullDAL.Context.SetFiberServiceAutoRenewFrequency(serviceId, frequency);
        }

        public void SetFiberServiceActivationAppointmentDate(int serviceId, DateTime date, DTO.Enums.FiberServiceActivationAppointmentStatus activationAppointmentStatus)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceActivationAppointmentDate(serviceId, date, (int)activationAppointmentStatus);
        }

        public int AddFiberServiceOperation(int workOrderId, DTO.Enums.FiberServiceEventType eventType, DTO.FiberServiceOperation operation)
        {
            var result = new ObjectParameter("FiberServiceOperationId", typeof(int));
            _arubaDeliveryFullDAL.Context.AddFiberServiceOperation(workOrderId, (int)eventType, operation.RequestDateUtc, operation.RequestNotificationId,
                operation.RequestNotificationDateUtc, operation.RequestSuccess, operation.RequestReasonCode, operation.RequestReasonMessage, operation.RequestPayload, operation.RequestContent,
                operation.ResponseSuccess, operation.ResponseReasonCode, operation.ResponseReasonMessage, operation.ResponsePayload, operation.ResponseContent, operation.ProcessingSessionId,
                operation.ProcessingMessageId, operation.ProcessingDetails, operation.ProcessingSuccess, operation.ProcessingManualExecution, operation.ProcessingAttempt, result);

            return (int)result.Value;
        }

        public void UpdateFiberServiceOperation(int operationId, DTO.FiberServiceOperation operation)
        {
            _arubaDeliveryFullDAL.Context.UpdateFiberServiceOperation(operationId, operation.RequestDateUtc, operation.RequestNotificationId,
                operation.RequestNotificationDateUtc, operation.RequestSuccess, operation.RequestReasonCode, operation.RequestReasonMessage, operation.RequestPayload, operation.RequestContent,
                operation.ResponseSuccess, operation.ResponseReasonCode, operation.ResponseReasonMessage, operation.ResponsePayload, operation.ResponseContent, operation.ProcessingSessionId,
                operation.ProcessingMessageId, operation.ProcessingDetails, operation.ProcessingSuccess, operation.ProcessingManualExecution, operation.ProcessingAttempt);
        }

        public void SetFiberServiceConnectivityStatus(int serviceId, DTO.Enums.ConnectivityServiceStatus status)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceConnectivityStatus(serviceId, (int)status);
        }

        public void SetFiberServiceInternalStatus(int serviceId, DTO.Enums.ServiceStatus status, DateTime modifiedOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceInternalStatus(serviceId, (int)status, modifiedOnUtc);
        }

        public int CreateFiberServiceWorkOrder(DTO.FiberServiceWorkOrder workOrder)
        {
            var result = new ObjectParameter("FiberServiceWorkOrderId", typeof(int));
            _arubaDeliveryFullDAL.Context.CreateFiberServiceWorkOrder((int)workOrder.Type, workOrder.FiberServiceId, workOrder.OrderCodeOLO, workOrder.OrderId,
                workOrder.StartDateUtc, workOrder.UpdateDateUtc, workOrder.EndDateUtc, workOrder.CompletionDateUtc, (int)workOrder.Status, result);

            return (int)result.Value;
        }

        public void UpdateFiberServiceWorkOrder(int workOrderId, DTO.Enums.FiberServiceWorkOrderStatus status, DateTime updateDateUtc, DateTime? endDateUtc = null, DateTime? completionDateUtc = null)
        {
            _arubaDeliveryFullDAL.Context.UpdateFiberServiceWorkOrder(workOrderId, (int)status, updateDateUtc, endDateUtc, completionDateUtc);
        }

        public void SetFiberServiceOFResourceId(int serviceId, string oFResourceId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceOFResourceId(serviceId, oFResourceId);
        }

        public void SetFiberServiceOFServiceId(int serviceId, string oFServiceId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceOFServiceId(serviceId, oFServiceId);
        }

        public void SetFiberServiceWorkOrderOFServiceId(int workOrderId, string oFServiceId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceWorkOrderOFServiceId(workOrderId, oFServiceId);
        }

        public void SetFiberServiceOFRouterId(int serviceId, string oFRouterId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceOFRouterId(serviceId, oFRouterId);
        }

        public void AddFiberServicePop(string pop, DTO.Enums.FiberServiceConnectionType? connectionType = null, string provinceCode = null)
        {
            try
            {
                _arubaDeliveryFullDAL.Context.AddFiberServicePop(pop, (int?)connectionType, provinceCode);
            }
            catch (EntityCommandExecutionException ex) when ((ex.InnerException as SqlException).ContainsMessageCode())
            {
                throw new WorkflowOperationException(((SqlException)ex.InnerException).GetMessageCode(MessageCodesConnectivity.SqlMessageCodes));
            }
        }

        public void AddFiberServiceKit(string pop, string kit, string port = null)
        {
            try
            {
                _arubaDeliveryFullDAL.Context.AddFiberServiceKit(pop, kit, port);
            }
            catch (EntityCommandExecutionException ex) when ((ex.InnerException as SqlException).ContainsMessageCode())
            {
                throw new WorkflowOperationException(((SqlException)ex.InnerException).GetMessageCode(MessageCodesConnectivity.SqlMessageCodes));
            }
        }

        public void AddFiberServiceSvlan(string pop, string kit, int svlan, int priority, int? isActive = null)
        {
            try
            {
                _arubaDeliveryFullDAL.Context.AddFiberServiceSvlan(pop, kit, svlan, priority, isActive);
            }
            catch (EntityCommandExecutionException ex) when ((ex.InnerException as SqlException).ContainsMessageCode())
            {
                throw new WorkflowOperationException(((SqlException)ex.InnerException).GetMessageCode(MessageCodesConnectivity.SqlMessageCodes));
            }
        }

        public void SetFiberServiceCvlanFree(string pop, string kit, int svlan, int cvlan)
        {
            try
            {
                _arubaDeliveryFullDAL.Context.SetFiberServiceCvlanFree(pop, kit, svlan, cvlan);
            }
            catch (EntityCommandExecutionException ex) when ((ex.InnerException as SqlException).ContainsMessageCode())
            {
                throw new WorkflowOperationException(((SqlException)ex.InnerException).GetMessageCode(MessageCodesConnectivity.SqlMessageCodes));
            }
        }

        public void SetFiberServiceActivationAddress(int serviceId, string buildingId, string address, string addressNumber, string city, string zipCode, string provinceCode)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceActivationAddress(serviceId, buildingId, address, addressNumber, city, zipCode, provinceCode);
        }

        public void SetFiberServiceContactData(int serviceId, string firstName, string lastName, string phoneNumber, string phoneCountryCode, string ipaddress = null, string login = null)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceContactData(serviceId, firstName, lastName, phoneNumber, phoneCountryCode, login, ipaddress);
        }

        public void SetFiberServiceProvisioningParameters(int serviceId, int? profileId, string pop, string kit, int? uvlan, int? svlan, int? cvlan)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceProvisioningParameters(serviceId, profileId, pop, kit, uvlan, svlan, cvlan);
        }

        public int? SetFiberServiceProvisioningLock(int serviceId, int lockTimeoutSeconds)
        {
            var newProvisioningLockId = new ObjectParameter("NewProvisioningLockId", typeof(int?));
            _arubaDeliveryFullDAL.Context.SetFiberServiceProvisioningLock(serviceId, lockTimeoutSeconds, newProvisioningLockId);

            return newProvisioningLockId.Value != DBNull.Value ? (int?)newProvisioningLockId.Value : null;
        }

        public void SetFiberServiceProvisioningLockFree(int serviceId, int provisioningLockId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceProvisioningLockFree(serviceId, provisioningLockId);
        }

        public void SetFiberServiceActivated(int serviceId, DateTime activatedOnUtc, DateTime expiresOnUtc, DateTime modifiedOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceActivated(serviceId, activatedOnUtc, expiresOnUtc, modifiedOnUtc);
        }

        public void SetFiberServiceDeactivated(int serviceId, DTO.Enums.ServiceStatus status, DateTime? deactivationRequestedOnUtc, DateTime? deactivatedOnUtc, DateTime modifiedOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceDeactivated(serviceId, (int)status, deactivationRequestedOnUtc, deactivatedOnUtc, modifiedOnUtc);
        }

        public void SetFiberServiceSuspended(int serviceId, DateTime suspendedOnUtc, DTO.Enums.ServiceStatus status, DateTime modifiedOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceSuspended(serviceId, suspendedOnUtc, (int)status, modifiedOnUtc);
        }

        public void SetFiberServiceWorkOrderFinalized(int workOrderId, bool isFinalized)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceWorkOrderFinalized(workOrderId, isFinalized);
        }

        public void SetFiberServiceRadiusUserId(int serviceId, int userId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceRadiusUserId(serviceId, userId);
        }

        public void SetFiberServiceWorkOrderRadiusProcessed(int workOrderId, bool? isProcessed)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceWorkOrderRadiusProcessed(workOrderId, isProcessed);
        }

        public void SetFiberServiceWorkOrderAcsProcessed(int workOrderId, bool? isProcessed)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceWorkOrderAcsProcessed(workOrderId, isProcessed);
        }

        public int ConvertSslCertificateInstallServiceStatus(
            SslCertificateInstallationConversion sslCertificateInstallationConversion)
        {
            int result;
            try
            {
                this.BeginTransaction();

                _arubaDeliveryFullDAL.AddSslCertificateInstallServicesHistory(
                  sslCertificateInstallationConversion.ServiceID_Install, DateTime.UtcNow,
                  sslCertificateInstallationConversion.UserIns);

                result = _arubaDeliveryFullDAL.Update_SslCertificateInstallService_DomainName(
                    sslCertificateInstallationConversion.ServiceID_Install,
                    sslCertificateInstallationConversion.DomainName_Install);

                this.CommitTransaction();
            }
            catch
            {
                this.RollbackTransaction();
                throw;
            }
            return result;
        }

        public void SetFiberServicePostDeliveryCheck(int serviceId, bool? isPerformed, DateTime? checkOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServicePostDeliveryCheck(serviceId, isPerformed, checkOnUtc);
        }

        public void SetFiberServiceCustomInstallationOrderId(int serviceId, int orderId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceCustomInstallationOrderId(serviceId, orderId);
        }

        public void SetFiberServicePendingRenewOrderId(int serviceId, int? orderId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServicePendingRenewOrderId(serviceId, orderId);
        }

        public void SetFiberServiceAdditionalDeliveryResults(int serviceId, int? routerDeliveryResultId, int? supportDeliveryResultId, int? customInstallationDeliveryResultId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceAdditionalDeliveryResults(serviceId, routerDeliveryResultId, supportDeliveryResultId, customInstallationDeliveryResultId);
        }

        public int CreateFiberServiceAdditionalDeliveryResult(FiberServiceAdditionalDeliveryResult additionalDeliveryResult)
        {
            var resultId = new ObjectParameter("ResultId", typeof(int));
            _arubaDeliveryFullDAL.Context.CreateFiberServiceAdditionalDeliveryResult((int)additionalDeliveryResult.Status, additionalDeliveryResult.ReasonCode, additionalDeliveryResult.ReasonMessage, resultId);

            return (int)resultId.Value;
        }

        public void UpdateFiberServiceAdditionalDeliveryResult(int resultId, FiberServiceAdditionalDeliveryResult additionalDeliveryResult)
        {
            _arubaDeliveryFullDAL.Context.UpdateFiberServiceAdditionalDeliveryResult(resultId, (int)additionalDeliveryResult.Status, additionalDeliveryResult.ReasonCode, additionalDeliveryResult.ReasonMessage);
        }

        public void SetFiberServiceAutoDeactivationRequest(int serviceId, bool isRequested)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceAutoDeactivationRequest(serviceId, isRequested);
        }

        public void SetFiberServiceAutoSuspensionRequest(int serviceId, bool isRequested, DTO.Enums.FiberServiceSuspensionReason? suspensionReason = null)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceAutoSuspensionRequest(serviceId, isRequested, (int?)suspensionReason);
        }

        public void SetFiberServiceCosCode(int serviceId, string cosCode)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceCosCode(serviceId, cosCode);
        }

        public bool UploadCustomerDocument(string networkShareLocation, DTO.CreateCustomerDocumentFileRequest customerDocumentFile, DateTime modifiedDateTimeOnUtc)
        {
            if (string.IsNullOrEmpty(networkShareLocation))
                throw new Exception(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_PATH_NULL.Message);

            string filePath;
            string fileName;

            string extension = Path.GetExtension(customerDocumentFile.SourceFileName);
            do
            {
                fileName = $"{Guid.NewGuid()}{extension}";
                filePath = Path.Combine(networkShareLocation, fileName);
            } while (File.Exists(filePath));

            var resultId = new ObjectParameter("CustomerDocumentFileId", typeof(int));
            _arubaDeliveryFullDAL.Context.CreateCustomerDocumentFile(
                customerDocumentFile.CustomerDocumentId,
                customerDocumentFile.SourceFileName,
                fileName,
                (int)customerDocumentFile.CustomerDocumentFileType,
                resultId
                );

            CreateCustomerDocumentLogEvent(
                customerDocumentFile.CustomerDocumentId,
                DTO.Enums.CustomerDocumentLogEventTypes.UploadAttachment,
                customerDocumentFile.Login,
                $"Upload file {customerDocumentFile.SourceFileName}",
                modifiedDateTimeOnUtc
                );

            File.WriteAllBytes(filePath, customerDocumentFile.SecureContent.SecureData);

            return true;
        }



        public int CreateCustomerDocument(DTO.CreateCustomerDocumentRequestInternal customerDocument, string modifiedBy, DateTime modifiedDateTimeOnUtc)
        {
            var resultId = new ObjectParameter("CustomerDocumentId", typeof(int));
            _arubaDeliveryFullDAL.Context.CreateCustomerDocument(
                (int)customerDocument.ValidationStatus,
                (int)customerDocument.DocumentType,
                customerDocument.LoginId,
                customerDocument.Login,
                customerDocument.Name.ToString(),
                customerDocument.Surname.ToString(),
                customerDocument.Number.ToString(),
                customerDocument.IssuingBody.ToString(),
                customerDocument.IssueDate.ToString(),
                customerDocument.ExpiringDate,
                customerDocument.UploadIPAddress.ToString(),
                modifiedDateTimeOnUtc,
                resultId
                );

            CreateCustomerDocumentLogEvent((int)resultId.Value, DTO.Enums.CustomerDocumentLogEventTypes.InsertDocument, modifiedBy, $"Upload document", modifiedDateTimeOnUtc);

            return (int)resultId.Value;
        }

        public void UpdateCustomerDocument(DTO.UpdateCustomerDocumentRequestInternal customerDocument, string modifiedBy, DateTime modifiedDateTimeOnUtc)
        {
            _arubaDeliveryFullDAL.Context.UpdateCustomerDocument(
                customerDocument.CustomerDocumentId,
                (int)customerDocument.ValidationStatus,
                (int)customerDocument.DocumentType,
                customerDocument.Name.ToString(),
                customerDocument.Surname.ToString(),
                customerDocument.Number.ToString(),
                customerDocument.IssuingBody.ToString(),
                customerDocument.IssueDate.ToString(),
                customerDocument.ExpiringDate,
                customerDocument.UploadIPAddress.ToString(),
                modifiedDateTimeOnUtc
                );

            CreateCustomerDocumentLogEvent(customerDocument.CustomerDocumentId, DTO.Enums.CustomerDocumentLogEventTypes.UpdateDocument, modifiedBy, $"Update document", modifiedDateTimeOnUtc);
        }

        public void UpdateCustomerDocumentStatus(int customerDocumentId, DTO.Enums.CustomerDocumentValidationStatus status, string modifiedBy, DateTime modifiedDateTimeOnUtc, string note = null)
        {
            _arubaDeliveryFullDAL.Context.SetCustomerDocumentStatus(
               customerDocumentId,
               (int)status,
               null,
               modifiedDateTimeOnUtc
           );
            CreateCustomerDocumentLogEvent(customerDocumentId, DTO.Enums.CustomerDocumentLogEventTypes.ChangedValidationStatus, modifiedBy,
                     $"Changed validation status: {Enum.GetName(typeof(DTO.Enums.CustomerDocumentValidationStatus), status)}", modifiedDateTimeOnUtc, note);
        }

        public void UpdateCustomerDocumentMISEStatus(int customerDocumentId, DTO.Enums.CustomerDocumentMISEStatus status, string modifiedBy, DateTime modifiedDateTimeOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetCustomerDocumentMISEStatus(
               customerDocumentId,
               (int)status,
               modifiedDateTimeOnUtc
           );

            CreateCustomerDocumentLogEvent(customerDocumentId, DTO.Enums.CustomerDocumentLogEventTypes.ChangedMISEStatus,
                            modifiedBy, $"Change MISE status: {Enum.GetName(typeof(DTO.Enums.CustomerDocumentMISEStatus), status)}", modifiedDateTimeOnUtc);
        }

        public void UpdateCustomerDocumentFileStatus(int customerDocumentFileId, int customerDocumentId, DTO.Enums.CustomerDocumentFileStatus status, string modifiedBy, DateTime modifiedDateTimeOnUtc, DTO.Enums.CustomerDocumentRejectionReason? rejectionReason = null)
        {
            _arubaDeliveryFullDAL.Context.SetCustomerDocumentFileStatus(
               customerDocumentFileId,
               (int)status,
               (int?)rejectionReason,
               modifiedDateTimeOnUtc
           );
            CreateCustomerDocumentLogEvent(customerDocumentId, DTO.Enums.CustomerDocumentLogEventTypes.ChangedFileStatus,
                     modifiedBy, $"Changed file (Id:{customerDocumentFileId})  status: {Enum.GetName(typeof(DTO.Enums.CustomerDocumentFileStatus), status)}", modifiedDateTimeOnUtc);
        }

        public void CreateCustomerDocumentLogEvent(int customerDocumentId, DTO.Enums.CustomerDocumentLogEventTypes eventStatus, string userName, string description, DateTime createdDateTimeOnUtc, string note = null)
        {
            _arubaDeliveryFullDAL.Context.CreateCustomerDocumentLogEvent(
              customerDocumentId,
               (int)eventStatus,
              userName,
              description,
              note,
              createdDateTimeOnUtc
              );
        }

        public void SetFiberServiceMigrationCode(int serviceId, string migrationCode)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceMigrationCode(serviceId, migrationCode);
        }

        public int CreateFiberServiceOrderAdditionalInfo(DTO.FiberServiceOrderAdditionalInfo orderAdditionalInfo)
        {
            var orderAdditionalInfoId = new ObjectParameter("OrderAdditionalInfoId", typeof(int));
            _arubaDeliveryFullDAL.Context.CreateFiberServiceOrderAdditionalInfo(orderAdditionalInfo.OrderId, orderAdditionalInfo.CreatedOnUtc, orderAdditionalInfo.IsPaid, orderAdditionalInfo.PaidOnUtc, orderAdditionalInfoId);

            return (int)orderAdditionalInfoId.Value;
        }

        public void SetFiberServiceOrderPaymentInfo(int orderAdditionalInfoId, bool? isPaid, DateTime? paidOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceOrderPaymentInfo(orderAdditionalInfoId, isPaid, paidOnUtc);
        }

        public void SetFiberServiceFirstOrderAdditionalInfoId(int serviceId, int orderAdditionalInfoId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceFirstOrderAdditionalInfoId(serviceId, orderAdditionalInfoId);
        }

        public void SetFiberServiceReminderProcessed(int serviceId, string reminderCode, DateTime? processedOnUtc, string reminderContext = null, bool matchReminderContext = true, bool? isProcessingAborted = null)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceReminderProcessed(serviceId, reminderCode, processedOnUtc, reminderContext ?? string.Empty, matchReminderContext, isProcessingAborted);
        }

        public void SetFiberServiceCustomerDocumentId(int serviceId, int customerDocumentId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceCustomerDocumentId(serviceId, customerDocumentId);
        }

        public int AddFiberServiceAddressSearch(AddFiberServiceAddressSearchRequest request)
        {
            var result = new ObjectParameter("FiberServiceAddressesSearchId", typeof(int));
            _arubaDeliveryFullDAL.Context.AddFiberServiceAddressSearch(
                request.ProvinceCode,
                request.City,
                request.Address,
                request.AddressNumber,
                request.ZipCode,
                request.SearchResultSuccess,
                request.IPAddress,
                request.EGONAddressNumberId,
                request.Login,
                request.PianetaFibraCovered,
                request.PianetaFibraRedirected,
                result);
            return (int)result.Value;
        }

        public void UpdateFiberServiceAddressSearch(UpdateFiberServiceAddressSearchRequest request)
        {
            _arubaDeliveryFullDAL.Context.UpdateFiberServiceAddressSearch(
                request.AddressSearchId,
                request.ContactFormId,
                request.Login,
                request.OrderId,
                request.PianetaFibraRedirected);
        }

        public void SetCustomerDocumentConservation(int customerDocumentId, DTO.Enums.CustomerDocumentConservationStatus conservationStatus, string pdvId, string PDAId, string modifiedBy, DateTime modifiedDateTimeOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetCustomerDocumentConservation(
              customerDocumentId,
               (int)conservationStatus,
              pdvId,
              PDAId,
              modifiedDateTimeOnUtc
              );
            CreateCustomerDocumentLogEvent(customerDocumentId, DTO.Enums.CustomerDocumentLogEventTypes.ChangedConservationStatus, modifiedBy,
                    $"Changed conservation status: {Enum.GetName(typeof(DTO.Enums.CustomerDocumentConservationStatus), conservationStatus)}; PdaId: {PDAId}; PdvId: {pdvId}", modifiedDateTimeOnUtc);
        }

        public void SetCustomerDocumentForService(int customerDocumentId, int serviceId, DTO.Enums.ServiceType serviceType)
        {
            _arubaDeliveryFullDAL.Context.SetCustomerDocumentRelatedService(
              customerDocumentId,
              serviceId,
               (int)serviceType
              );
        }

        public void SetCustomerDocumentForServiceActive(int serviceId, DTO.Enums.ServiceType serviceType, bool isActive)
        {
            _arubaDeliveryFullDAL.Context.SetCustomerDocumentServiceActive(
              serviceId,
               (int)serviceType,
               isActive
              );
        }

        public void SetFiberServiceActivationRequested(int serviceId, DateTime activationRequestedOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceActivationRequested(serviceId, activationRequestedOnUtc);
        }

        public void SetFiberServiceActivationOrderConfirmed(int serviceId, DateTime activationOrderConfirmedOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceActivationOrderConfirmed(serviceId, activationOrderConfirmedOnUtc);
        }

        public int CreateFiberServiceMigration(DTO.Enums.FiberServiceMigrationType migrationType, DTO.FiberServiceMigration migration, DateTime createdOnUtc)
        {
            var migrationId = new ObjectParameter("MigrationId", typeof(int));
            _arubaDeliveryFullDAL.Context.CreateFiberServiceMigration((int)migrationType, createdOnUtc, migration.ServiceId, migration.OrderId, migration.CowCode, migration.CorCode,
                migration.CosCode, migration.MigrationCodeChecksum, SerializeFiberServiceMigrationDirectoryNumbers(migration.DirectoryNumbers), migration.RequestOrderCode,
                migration.SessionCode, migration.OppositeOperatorCode, migration.OppositeOperatorName, migration.RequestedOnUtc, migration.VerificationDeadlineOnUtc,
                migration.MigrationAppointmentDate, migrationId);

            return (int)migrationId.Value;
        }

        public void UpdateFiberServiceMigration(int migrationId, DTO.FiberServiceMigration migration, DateTime modifiedOnUtc)
        {
            _arubaDeliveryFullDAL.Context.UpdateFiberServiceMigration(migrationId, modifiedOnUtc, migration.ServiceId, migration.OrderId, migration.CowCode, migration.CorCode,
                migration.CosCode, migration.MigrationCodeChecksum, SerializeFiberServiceMigrationDirectoryNumbers(migration.DirectoryNumbers), migration.RequestOrderCode,
                migration.SessionCode, migration.OppositeOperatorCode, migration.OppositeOperatorName, migration.RequestedOnUtc, migration.VerificationDeadlineOnUtc,
                migration.MigrationAppointmentDate);
        }

        private string SerializeFiberServiceMigrationDirectoryNumbers(List<string> directoryNumbers)
        {
            string serializedNumbers = null;

            int endIndex = directoryNumbers?.FindLastIndex(number => !string.IsNullOrWhiteSpace(number)) ?? -1;
            if (endIndex > -1)
            {
                string[] normalizedNumbers = directoryNumbers
                    .Take(endIndex + 1)
                    .Select(entry => entry?.Trim() ?? string.Empty)
                    .ToArray();

                serializedNumbers = string.Join(";", normalizedNumbers);
            }

            return serializedNumbers;
        }

        public void SetFiberServiceMigrationRequestOrder(int migrationId, string requestOrderCode, DateTime requestedOnUtc, DateTime modifiedOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceMigrationRequestOrder(migrationId, requestOrderCode, requestedOnUtc, modifiedOnUtc);
        }

        public void SetFiberServiceMigrationStateReason(int migrationId, string stateReasonCode, string stateReasonMessage, DateTime modifiedOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceMigrationStateReason(migrationId, stateReasonCode, stateReasonMessage, modifiedOnUtc);
        }

        public void SetFiberServiceMigrationWorkOrderId(int migrationId, int workOrderId, DateTime modifiedOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceMigrationWorkOrderId(migrationId, workOrderId, modifiedOnUtc);
        }

        public void SetFiberServiceWorkOrderOloCode(int workOrderId, string orderCodeOlo)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceWorkOrderOLOCode(workOrderId, orderCodeOlo);
        }

        public int? SetFiberServiceMigrationProvisioningLock(int migrationId, int lockTimeoutSeconds)
        {
            var newProvisioningLockId = new ObjectParameter("NewProvisioningLockId", typeof(int?));
            _arubaDeliveryFullDAL.Context.SetFiberServiceMigrationProvisioningLock(migrationId, lockTimeoutSeconds, newProvisioningLockId);

            return newProvisioningLockId.Value != DBNull.Value ? (int?)newProvisioningLockId.Value : null;
        }

        public void SetFiberServiceMigrationProvisioningLockFree(int migrationId, int provisioningLockId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceMigrationProvisioningLockFree(migrationId, provisioningLockId);
        }

        public void SetFiberServiceMigratedOut(int serviceId, int migrationId, DateTime migratedOutOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceMigratedOut(serviceId, migrationId, migratedOutOnUtc);
        }

        public void SetFiberServiceActivatingMigration(int serviceId, int? migrationId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceActivatingMigration(serviceId, migrationId);
        }

        public void SetFiberServiceMigrationRetried(int migrationId, int retriedMigrationId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceMigrationRetried(migrationId, retriedMigrationId);
        }

        public void SetFiberServiceIpAddressFree(int serviceId, DTO.Enums.FiberServiceIpAddressType? ipAddressType, DateTime? freedOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceIpAddressFree(serviceId, (int?)ipAddressType, freedOnUtc);
        }

        public void SetFiberServiceStaticIpv4AdditionalService(int serviceId, int? additionalServiceId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceStaticIpv4AdditionalService(serviceId, additionalServiceId);
        }

        public void SetFiberServiceStaticIpv6AdditionalService(int serviceId, int? additionalServiceId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceStaticIpv6AdditionalService(serviceId, additionalServiceId);
        }

        public void SetFiberServiceAdditionalServiceStatus(int additionalServiceId, DTO.Enums.ServiceStatus serviceStatus)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceAdditionalServiceStatus(additionalServiceId, (int)serviceStatus);
        }

        public void SetFiberServiceAdditionalServiceFirstBilling(int additionalServiceId, DateTime firstBilledOnUtc, int? billingAdjustmentOrderItemId = null)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceAdditionalServiceFirstBilling(additionalServiceId, firstBilledOnUtc, billingAdjustmentOrderItemId);
        }

        public void SetFiberServiceAdditionalServiceLastBilling(int additionalServiceId, DateTime lastBilledOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceAdditionalServiceLastBilling(additionalServiceId, lastBilledOnUtc);
        }

        public void SetFiberServiceAdditionalServiceActivation(int additionalServiceId, DTO.Enums.ServiceStatus serviceStatus, DateTime? activatedOnUtc, int? pendingWorkOrderId = null)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceAdditionalServiceActivation(additionalServiceId, (int)serviceStatus, activatedOnUtc, pendingWorkOrderId);
        }

        public void SetFiberServiceAdditionalServiceDeactivation(int additionalServiceId, DTO.Enums.ServiceStatus serviceStatus, DateTime? deactivatedOnUtc, DateTime? deactivationScheduledOnUtc = null, int? pendingWorkOrderId = null)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceAdditionalServiceDeactivation(additionalServiceId, (int)serviceStatus, deactivatedOnUtc, deactivationScheduledOnUtc, pendingWorkOrderId);
        }

        public int CreateFiberServiceAdditionalService(int fiberServiceId, DTO.Enums.FiberServiceAdditionalServiceType serviceType, DTO.Enums.ServiceStatus serviceStatus, int instanceIndex = 0, int? linkedAdditionalServiceId = null)
        {
            var additionalServiceId = new ObjectParameter("AdditionalServiceId", typeof(int));
            _arubaDeliveryFullDAL.Context.CreateFiberServiceAdditionalService(fiberServiceId, (int)serviceType, (int)serviceStatus, instanceIndex, linkedAdditionalServiceId, additionalServiceId);

            return (int)additionalServiceId.Value;
        }

        public void AddFiberServiceAppliedDiscount(int serviceId, string discountCode, int? appliedDuration, bool isCurrent = true, DateTime? startDate = null, DateTime? endDate = null, string voucherCode = null)
        {
            _arubaDeliveryFullDAL.Context.AddFiberServiceAppliedDiscount(serviceId, discountCode, voucherCode, appliedDuration, isCurrent, startDate, endDate);
        }

        public void SetFiberServiceAppliedDiscount(int serviceId, string discountCode, int? appliedDuration, bool isCurrent, DateTime? startDate, DateTime? endDate)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceAppliedDiscount(serviceId, discountCode, appliedDuration, isCurrent, startDate, endDate);
        }

        public void SetFiberServiceActivationProblem(int serviceId, int fiberServiceActivationProblemTypeId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceActivationProblem(serviceId, fiberServiceActivationProblemTypeId);
        }

        public void ClearFiberServiceSvlansProvisioning()
        {
            _arubaDeliveryFullDAL.Context.ClearFiberServiceSvlansProvisioning();
        }

        public void ImportFiberServiceSvlansProvisioning(List<DTO.FiberServiceSvlanProvisioning> svlans, string importedFilename)
        {
            int index = 1;
            var importedOnUtc = DateTime.UtcNow;

            var dataTable = new DataTable();
            var dataColumns = new DataColumn[14]
            {
                new DataColumn("FiberServiceSvlanProvisioningId", typeof(int)),
                new DataColumn("Pop", typeof(string)),
                new DataColumn("Kit", typeof(string)),
                new DataColumn("Svlan", typeof(int)),
                new DataColumn("Uvlan", typeof(int)),
                new DataColumn("DeliveryPop", typeof(string)),
                new DataColumn("ProvisioningRequestCode", typeof(string)),
                new DataColumn("ProvisioningOrderCode", typeof(string)),
                new DataColumn("ProvisioningRequestType", typeof(string)),
                new DataColumn("ProvisioningStatus", typeof(string)),
                new DataColumn("ProvisioningRequestedOn", typeof(DateTime)),
                new DataColumn("ProvisioningCompletedOn", typeof(DateTime)),
                new DataColumn("ImportedOnUtc", typeof(DateTime)),
                new DataColumn("ImportedFilename", typeof(string))
            };

            dataTable.Columns.AddRange(dataColumns);

            foreach (DTO.FiberServiceSvlanProvisioning item in svlans)
            {
                dataTable.Rows.Add(index++, item.Pop, item.Kit, item.Svlan, item.Uvlan, item.DeliveryPop, item.ProvisioningRequestCode, item.ProvisioningOrderCode, item.ProvisioningRequestType, item.ProvisioningStatus,
                    item.ProvisioningRequestedOn, item.ProvisioningCompletedOn, importedOnUtc, importedFilename);
            }

            using (var sqlBulkCopy = new SqlBulkCopy((SqlConnection)_arubaDeliveryFullDAL.Context.Database.Connection, SqlBulkCopyOptions.Default, (SqlTransaction)_deliveryTransaction.UnderlyingTransaction))
            {
                sqlBulkCopy.DestinationTableName = "FiberServiceSvlansProvisioning";

                // Defining ColumnMappings allows to keep any columns order in DataTable.Columns
                sqlBulkCopy.ColumnMappings.Add("FiberServiceSvlanProvisioningId", "FiberServiceSvlanProvisioningId");
                sqlBulkCopy.ColumnMappings.Add("Pop", "Pop");
                sqlBulkCopy.ColumnMappings.Add("Kit", "Kit");
                sqlBulkCopy.ColumnMappings.Add("Svlan", "Svlan");
                sqlBulkCopy.ColumnMappings.Add("Uvlan", "Uvlan");
                sqlBulkCopy.ColumnMappings.Add("DeliveryPop", "DeliveryPop");
                sqlBulkCopy.ColumnMappings.Add("ProvisioningRequestCode", "ProvisioningRequestCode");
                sqlBulkCopy.ColumnMappings.Add("ProvisioningOrderCode", "ProvisioningOrderCode");
                sqlBulkCopy.ColumnMappings.Add("ProvisioningRequestType", "ProvisioningRequestType");
                sqlBulkCopy.ColumnMappings.Add("ProvisioningStatus", "ProvisioningStatus");
                sqlBulkCopy.ColumnMappings.Add("ProvisioningRequestedOn", "ProvisioningRequestedOn");
                sqlBulkCopy.ColumnMappings.Add("ProvisioningCompletedOn", "ProvisioningCompletedOn");
                sqlBulkCopy.ColumnMappings.Add("ImportedOnUtc", "ImportedOnUtc");
                sqlBulkCopy.ColumnMappings.Add("ImportedFilename", "ImportedFilename");

                sqlBulkCopy.WriteToServer(dataTable);
            }
        }

        public void SetFiberServiceVoiceAdditionalService(int serviceId, int? additionalServiceId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceVoiceAdditionalService(serviceId, additionalServiceId);
        }

        public int CreateFiberServiceVoice(int fiberServiceId, ServiceStatus serviceStatus, DateTime createdOnUtc, DTO.Enums.FiberServiceVoiceActivationType voiceActivationType, int voiceProfileId, string phoneNumber = null, string migrationCode = null, TypologyRequestedFrom requestedFrom = TypologyRequestedFrom.Carrello)
        {
            var additionalServiceId = new ObjectParameter("AdditionalServiceId", typeof(int));
            _arubaDeliveryFullDAL.Context.CreateFiberServiceVoice(fiberServiceId, (int)serviceStatus, createdOnUtc, (int)voiceActivationType, phoneNumber, migrationCode, additionalServiceId, (int)requestedFrom, voiceProfileId);

            return (int)additionalServiceId.Value;
        }

        public void AddFiberServiceAppliedExtraCost(int serviceId, int extraCostTypeId, int? appliedDuration, bool isCurrent = true)
        {
            _arubaDeliveryFullDAL.Context.AddFiberServiceAppliedExtraCost(serviceId, extraCostTypeId, appliedDuration, isCurrent);
        }

        public void SetFiberServiceAppliedExtraCost(int serviceId, int extraCostTypeId, int? appliedDuration, bool isCurrent)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceAppliedExtraCost(serviceId, extraCostTypeId, appliedDuration, isCurrent);
        }

        public void SetFiberServiceAreaCode(int serviceId, string areaCode)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceAreaCode(serviceId, areaCode);
        }

        public void SetFiberServiceFWe2eId(int serviceId, string fWe2eId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceFWe2eId(serviceId, fWe2eId);
        }

        public void SetFiberServiceOperationRequestNotificationId(int operationId, string requestNotificationId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceOperationRequestNotificationId(operationId, requestNotificationId);
        }

        public void SetFiberServiceMiseProcessFinalized(int serviceId, bool? isFinalized)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceMiseProcessFinalized(serviceId, isFinalized);
        }
        public void UpdateMigrationKitLineWorkOrder(int? migrationKitLineId, int? workOrderId, string lastModifiedByUser)
        {
            _arubaDeliveryFullDAL.Context.MigrationKitUpdateLineWorkOrder(migrationKitLineId, workOrderId, lastModifiedByUser);
        }

        public void UpdateMigrationKitListWorkOrdersStatus(int? migrationKitListId, int? workOrdersCreationStatusId, string lastModifiedByUser)
        {
            _arubaDeliveryFullDAL.Context.MigrationKitUpdateListWorkOrdersStatus(migrationKitListId, workOrdersCreationStatusId, lastModifiedByUser);
        }

        public void SetFiberServiceOrderCustomerType(int serviceId, int fiberServiceOrderCustomerTypeId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceOrderCustomerType(serviceId, fiberServiceOrderCustomerTypeId);
        }

        public void DeleteFiberServiceActivationProblems(int fiberServiceId)
        {
            _arubaDeliveryFullDAL.Context.DeleteFiberServiceActivationProblems(fiberServiceId);
        }

        public void PassiveInvoiceDeleteEntry(int passiveInvoiceEntryId, string lastModificationByUser)
        {
            _arubaDeliveryFullDAL.Context.PassiveInvoiceDeleteEntry(passiveInvoiceEntryId, lastModificationByUser);
        }

        public void PassiveInvoiceDeleteMatchCriteria(int passiveInvoiceMatchCriteriaId, string lastModificationByUser)
        {
            _arubaDeliveryFullDAL.Context.PassiveInvoiceDeleteMatchCriteria(passiveInvoiceMatchCriteriaId, lastModificationByUser);
        }

        public void PassiveInvoiceDeleteTemplate(int passiveInvoiceTemplateId, string lastModificationByUser)
        {
            _arubaDeliveryFullDAL.Context.PassiveInvoiceDeleteTemplate(passiveInvoiceTemplateId, lastModificationByUser);
        }

        public void PassiveInvoiceDeleteTemplateEntry(int passiveInvoiceTemplateEntryId, string lastModificationByUser)
        {
            _arubaDeliveryFullDAL.Context.PassiveInvoiceDeleteTemplateEntry(passiveInvoiceTemplateEntryId, lastModificationByUser);
        }

        public void PassiveInvoiceDeleteTemplateEntryMatchCriterias(int passiveInvoiceTemplateEntryId)
        {
            _arubaDeliveryFullDAL.Context.PassiveInvoiceDeleteTemplateEntryMatchCriterias(passiveInvoiceTemplateEntryId);
        }

        public int PassiveInvoiceInsertEntry(DTO.Enums.PassiveInvoiceProvider passiveInvoiceProviderId, DTO.Enums.PassiveInvoiceEntryType passiveInvoiceEntryTypeId, DTO.Enums.PassiveInvoiceEntryMode? passiveInvoiceEntryModeId, int? passiveInvoiceEntryBoundsStyleId, string code, string description, DateTime validityStart, DateTime validityEnd, decimal? unitPrice, int currencyId, string createdByUser)
        {
            return _arubaDeliveryFullDAL.Context.PassiveInvoiceInsertEntry((int)passiveInvoiceProviderId, (int)passiveInvoiceEntryTypeId, (int?)passiveInvoiceEntryModeId, passiveInvoiceEntryBoundsStyleId, code, description, validityStart.Date, validityEnd.Date, unitPrice, currencyId, createdByUser).FirstOrDefault().Value;
        }

        public int PassiveInvoiceInsertMatchCriteria(DTO.Enums.PassiveInvoiceProvider passiveInvoiceProviderId, DTO.Enums.PassiveInvoiceEntryType passiveInvoiceEntryTypeId, string name, string value, string createdByUser)
        {
            return _arubaDeliveryFullDAL.Context.PassiveInvoiceInsertMatchCriteria((int)passiveInvoiceProviderId, (int)passiveInvoiceEntryTypeId, name, value, createdByUser).FirstOrDefault().Value;
        }

        public int PassiveInvoiceInsertTemplate(int passiveInvoiceTypeId, string name, string description, string createdByUser)
        {
            return _arubaDeliveryFullDAL.Context.PassiveInvoiceInsertTemplate(passiveInvoiceTypeId, name, description, createdByUser).FirstOrDefault().Value;
        }

        public int PassiveInvoiceInsertTemplateEntry(int templateId, int entryId, int priority, string createdByUser)
        {
            return _arubaDeliveryFullDAL.Context.PassiveInvoiceInsertTemplateEntry(templateId, entryId, priority, createdByUser).FirstOrDefault().Value;
        }

        public int PassiveInvoiceInsertTemplateEntryMatchCriteria(int passiveInvoiceTemplateEntryId, int passiveInvoiceMatchCriteriaId)
        {
            return _arubaDeliveryFullDAL.Context.PassiveInvoiceInsertTemplateEntryMatchCriterias(passiveInvoiceTemplateEntryId, passiveInvoiceMatchCriteriaId);
        }

        public void PassiveInvoiceUpdateEntry(int passiveInvoiceEntryId, DTO.Enums.PassiveInvoiceProvider passiveInvoiceProviderId, DTO.Enums.PassiveInvoiceEntryType passiveInvoiceEntryType, DTO.Enums.PassiveInvoiceEntryMode? passiveInvoiceEntryModeId, int? passiveInvoiceEntryBoundsStyleId, string code, string description, DateTime validityStart, DateTime validityEnd, decimal? unitPrice, int currencyId, string lastModificationByUser)
        {
            _arubaDeliveryFullDAL.Context.PassiveInvoiceUpdateEntry(passiveInvoiceEntryId, (int)passiveInvoiceProviderId, (int)passiveInvoiceEntryType, (int?)passiveInvoiceEntryModeId, passiveInvoiceEntryBoundsStyleId, code, description, validityStart.Date, validityEnd.Date, unitPrice, currencyId, lastModificationByUser);
        }

        public void PassiveInvoiceUpdateMatchCriteria(int passiveInvoiceMatchCriteriaId, DTO.Enums.PassiveInvoiceProvider passiveInvoiceProviderId, DTO.Enums.PassiveInvoiceEntryType passiveInvoiceEntryTypeId, string name, string value, string lastModificationByUser)
        {
            _arubaDeliveryFullDAL.Context.PassiveInvoiceUpdateMatchCriteria(passiveInvoiceMatchCriteriaId, (int)passiveInvoiceProviderId, (int)passiveInvoiceEntryTypeId, name, value, lastModificationByUser);
        }

        public void PassiveInvoiceUpdateTemplate(int passiveInvoiceTemplateId, int passiveInvoiceTypeId, string name, string description, string lastModificationByUser)
        {
            _arubaDeliveryFullDAL.Context.PassiveInvoiceUpdateTemplate(passiveInvoiceTemplateId, passiveInvoiceTypeId, name, description, lastModificationByUser);
        }

        public void PassiveInvoiceUpdateTemplateEntry(int passiveInvoiceTemplateEntryId, int entryId, int priority, string lastModificationByUser)
        {
            _arubaDeliveryFullDAL.Context.PassiveInvoiceUpdateTemplateEntry(passiveInvoiceTemplateEntryId, entryId, priority, lastModificationByUser);
        }

        public void PassiveInvoiceCancelInvoiceExecution(int executionId, string cancelledByUser)
        {
            _arubaDeliveryFullDAL.Context.PassiveInvoiceCancelInvoiceExecution(executionId, cancelledByUser);
        }

        public int PassiveInvoiceCreateInvoiceExecution(int passiveInvoiceId, string createdByUser)
        {
            return _arubaDeliveryFullDAL.Context.PassiveInvoiceCreateInvoiceExecution(passiveInvoiceId, createdByUser).FirstOrDefault().Value;
        }

        public void PassiveInvoiceUpdateInvoiceExecutionEnd(int executionId, DateTime endDate, DTO.Enums.PassiveInvoiceReconciliationExecutionStatus statusId, int exitCode, string exitDescription)
        {
            _arubaDeliveryFullDAL.Context.PassiveInvoiceUpdateInvoiceExecutionEnd(executionId, endDate, (int)statusId, exitCode, exitDescription);
        }

        public void PassiveInvoiceUpdateInvoiceExecutionStart(int executionId, DateTime startDate)
        {
            _arubaDeliveryFullDAL.Context.PassiveInvoiceUpdateInvoiceExecutionStart(executionId, startDate);
        }

        public int PassiveInvoiceCreateInvoice(int templateId, string numberParams, DateTime dateParams, int currencyId, decimal totalNoVat, decimal vatPercentage, decimal vatValue, decimal totalVat, string fileNamePdf, string fileName)
        {
            return _arubaDeliveryFullDAL.Context.PassiveInvoiceCreateInvoice(templateId, numberParams, dateParams.Date, currencyId, totalNoVat, vatPercentage, vatValue, totalVat, fileNamePdf, fileName).FirstOrDefault().Value;
        }

        public void PassiveInvoiceDeleteInvoice(int passiveInvoiceId)
        {
            _arubaDeliveryFullDAL.Context.PassiveInvoiceDeleteInvoice(passiveInvoiceId);
        }

        public void PassiveInvoiceUpdateInvoice(int passiveInvoiceId, string numberParams, DateTime dateParams, int currencyId, decimal totalNoVat, decimal vatPercentage, decimal vatValue, decimal totalVat, string fileNamePdf)
        {
            _arubaDeliveryFullDAL.Context.PassiveInvoiceUpdateInvoice(passiveInvoiceId, numberParams, dateParams.Date, currencyId, totalNoVat, vatPercentage, vatValue, totalVat, fileNamePdf);
        }

        public void PassiveInvoiceUpdateInvoiceReconciliationStatus(int passiveInvoiceId, DTO.Enums.PassiveInvoiceReconciliationStatus reconciliationStatusId, int? reconciliationErrorCode, string reconciliationErrorDescription)
        {
            _arubaDeliveryFullDAL.Context.PassiveInvoiceUpdateInvoiceReconciliationStatus(passiveInvoiceId, (int)reconciliationStatusId, reconciliationErrorCode, reconciliationErrorDescription);
        }

        public void PassiveInvoiceUpdateInvoiceItemReconciliationStatus(int passiveInvoiceItemId, int? templateEntryId, DTO.Enums.PassiveInvoiceReconciliationStatus reconciliationStatusId, int? reconciliationErrorCode, string reconciliationErrorDescription, decimal? expectedUnitPrice, decimal? expectedTotalPrice)
        {
            _arubaDeliveryFullDAL.Context.PassiveInvoiceUpdateInvoiceItemReconciliationStatus(passiveInvoiceItemId, templateEntryId, (int)reconciliationStatusId, reconciliationErrorCode, reconciliationErrorDescription, expectedUnitPrice, expectedTotalPrice);
        }

        public int PassiveInvoiceCreateInvoiceItem(int passiveInvoiceId, string code, string description, string resourceId, DateTime periodStart, DateTime? periodEnd, int quantity, decimal unitPrice, decimal totalPrice, string customDataXml)
        {
            return _arubaDeliveryFullDAL.Context.PassiveInvoiceCreateInvoiceItem(passiveInvoiceId, code, description, resourceId, periodStart, periodEnd, quantity, unitPrice, totalPrice, customDataXml).FirstOrDefault().Value;
        }

        public int PassiveInvoiceDeleteExecutions(int PassiveInvoiceReconciliationExecutionId)
        {
            return _arubaDeliveryFullDAL.Context.PassiveInvoiceDeleteExecutions(PassiveInvoiceReconciliationExecutionId);
        }

        public int FiberServiceAnonymizeContactData(int serviceId)
        {
            return _arubaDeliveryFullDAL.Context.FiberServiceAnonymizeContactData(serviceId);
        }

        public int FiberServiceAnonymizeUserReferentHistory(int serviceUserReferentHistoryId)
        {
            return _arubaDeliveryFullDAL.Context.FiberServiceAnonymizeUserReferentHistory(serviceUserReferentHistoryId);
        }

        public void SetFiberServiceMiseVoucherInfo(int serviceId, string code, DateTime? requestDate)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceMiseVoucherInfo(serviceId, code, requestDate);
        }

        public int PassiveInvoiceInsertTemplateEntryExclusions(int passiveInvoiceTemplateEntryId, int passiveInvoiceReconciliationExclusionId)
        {
            return _arubaDeliveryFullDAL.Context.PassiveInvoiceInsertTemplateEntryExclusions(passiveInvoiceTemplateEntryId, passiveInvoiceReconciliationExclusionId);
        }

        public void PassiveInvoiceDeleteTemplateEntryExclusions(int templateEntryId)
        {
            _arubaDeliveryFullDAL.Context.PassiveInvoiceDeleteTemplateEntryExclusions(templateEntryId);
        }

        public void SetFiberServicePriceListCode(int serviceId, string priceListCode)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServicePriceListCode(serviceId, priceListCode);
        }

        public void SetFiberServiceActivationWorkOrderId(int serviceId, int activationWorkOrderId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceActivationWorkOrderId(serviceId, activationWorkOrderId);
        }

        public int CreateFiberServiceFastwebBulkProvisioning(int serviceId, string oloRequestId, int workOrderId)
        {
            return _arubaDeliveryFullDAL.Context.CreateFiberServiceFastwebBulkProvisioning(serviceId, oloRequestId, workOrderId);
        }

        public int CreateFiberServiceFastwebBulkRequestFile(string fileName, string fileNamePrefix)
        {
            return _arubaDeliveryFullDAL.Context.CreateFiberServiceFastwebBulkRequestFile(fileName, fileNamePrefix).FirstOrDefault().Value;
        }

        public int CreateFiberServiceFastwebBulkResponseFile(DTO.Enums.FiberServiceFastwebBulkFileTypes fiberServiceFastwebBulkFileTypeId, string fileName, string fileNamePrefix)
        {
            return _arubaDeliveryFullDAL.Context.CreateFiberServiceFastwebBulkResponseFile((int)fiberServiceFastwebBulkFileTypeId, fileName, fileNamePrefix).FirstOrDefault().Value;
        }

        public void SetFiberServiceFastwebBulkProvisioningRequestFile(int serviceId, string oloRequestId, int fiberServiceFastwebBulkRequestFileId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceFastwebBulkProvisioningRequestFile(serviceId, oloRequestId, fiberServiceFastwebBulkRequestFileId);
        }

        public void SetFiberServiceFastwebBulkProvisioningResponseFile(int serviceId, string oloRequestId, int fiberServiceFastwebBulkResponseFileId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceFastwebBulkProvisioningResponseFile(serviceId, oloRequestId, fiberServiceFastwebBulkResponseFileId);
        }

        public void SetFiberServiceFastwebBulkRequestFileUploaded(int fiberServiceFastwebBulkRequestFileId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceFastwebBulkRequestFileUploaded(fiberServiceFastwebBulkRequestFileId);
        }

        public void SetFiberServiceFastwebBulkResponseFileArchived(int fiberServiceFastwebBulkResponseFileId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceFastwebBulkResponseFileArchived(fiberServiceFastwebBulkResponseFileId);
        }

        public void SetFiberServiceFastwebBulkResponseFileProcessed(int fiberServiceFastwebBulkResponseFileId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceFastwebBulkResponseFileProcessed(fiberServiceFastwebBulkResponseFileId);
        }

        public void SetFiberServiceFastwebBulkResponseFileDeleted(int fiberServiceFastwebBulkResponseFileId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceFastwebBulkResponseFileDeleted(fiberServiceFastwebBulkResponseFileId);
        }

        public void SetFiberServiceFastwebBulkRequestFileDeleted(int fiberServiceFastwebBulkRequestFileId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceFastwebBulkRequestFileDeleted(fiberServiceFastwebBulkRequestFileId);
        }

        public void SetFiberServiceFastwebBulkRequestFileArchived(int fiberServiceFastwebBulkRequestFileId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceFastwebBulkRequestFileArchived(fiberServiceFastwebBulkRequestFileId);
        }

        public void CreateFiberServiceMetric(int serviceId)
        {
            _arubaDeliveryFullDAL.Context.CreateFiberServiceMetric(serviceId);
        }

        public void UpdateFiberServiceMetric(int serviceId, DateTime? arubaActivationRequestDate, DateTime? arubaActivationCompleteDate, DateTime? providerActivationRequestDate, DateTime? providerActivationCompleteDate, DateTime? agreedActivationCompleteDate, 
            int? providerActivationDurationDays, int? arubaActivationDurationDays, int? providerActivationDelayDays, int? arubaActivationDelayDays,
            bool? isProviderActivationWithinSla, bool? isArubaActivationWithinSla, bool? isPerformanceMeasurable, int? activationDurationDays, int? providerPerformance, int? netPerformance, int? providerSuspensionDays, int? oloSuspensionDays, int? oloDacDelayDays,
            bool isFinalized, string errors)
        {
            _arubaDeliveryFullDAL.Context.UpdateFiberServiceMetric(serviceId, arubaActivationRequestDate, arubaActivationCompleteDate, providerActivationRequestDate, providerActivationCompleteDate, agreedActivationCompleteDate,
                providerActivationDurationDays, arubaActivationDurationDays, providerActivationDelayDays, arubaActivationDelayDays,
                isProviderActivationWithinSla, isArubaActivationWithinSla, isPerformanceMeasurable, activationDurationDays, providerPerformance, netPerformance, providerSuspensionDays, oloSuspensionDays, oloDacDelayDays,
                isFinalized, errors);
        }

        public void SetFiberServiceAdditionalServicePriceListCode(int additionalServiceId, string priceListCode)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceAdditionalServicePriceListCode(additionalServiceId, priceListCode);
        }

        public void SetFiberServiceVoiceProvisioningStatus(int serviceId, DTO.Enums.FiberServiceVoiceProvisioningStatus provisioningStatus, DTO.Enums.ServiceStatus? serviceStatus = null)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceVoiceProvisioningStatus(serviceId, (int)provisioningStatus, (int?)serviceStatus);
        }

        public int AddFiberServiceVoiceModule(int serviceId, int serviceCustomerDocumentFileId)
        {
            return _arubaDeliveryFullDAL.Context.AddFiberServiceVoiceModule(serviceId, serviceCustomerDocumentFileId).FirstOrDefault().Value;
        }

        public void SetFiberServiceVoiceModuleMessageNetDocumentId(int moduleId, string messageNetDocumentId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceVoiceModuleMessageNetDocumentId(moduleId, messageNetDocumentId);
        }

        public void SetFiberServiceVoiceModuleStatus(int moduleId, DTO.Enums.CustomerDocumentFileStatus fileStatus, string rejectionReason)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceVoiceModuleStatus(moduleId, (int)fileStatus, rejectionReason);
        }

        public void SetFiberServiceVoiceModuleReplaced(int serviceId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceVoiceModuleReplaced(serviceId);
        }

        public void SetFiberServiceVoiceNumberPortabilityId(int serviceId, string numberPortabilityId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceVoiceNumberPortabilityId(serviceId, numberPortabilityId);
        }

        public void SetFiberServiceVoiceMessageNetUserId(int serviceId, string messageNetUserId, string messageNetUri)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceVoiceMessageNetUserId(serviceId, messageNetUserId, messageNetUri);
        }

        public void SetFiberServiceVoiceAssignedPhoneNumber(int serviceId, string assignedPhoneNumber)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceVoiceAssignedPhoneNumber(serviceId, assignedPhoneNumber);
        }

        public void SetFiberServiceActivationIstatCode(int serviceId, string activationIstatCode)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceActivationIstatCode(serviceId, activationIstatCode);
        }

        public void SetFiberServiceWorkOrderOrderCodeWhs(int workOrderId, string orderCodeWhs)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceWorkOrderOrderCodeWhs(workOrderId, orderCodeWhs);
        }

        public void SetFiberServiceVoiceCustomerDocumentId(int serviceId, int? customerDocumentId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceVoiceCustomerDocumentId(serviceId, customerDocumentId);
        }

        public void SetFiberServiceVoiceActivationType(int serviceId, DTO.Enums.FiberServiceVoiceActivationType voiceActivationType)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceVoiceActivationType(serviceId, (int)voiceActivationType);
        }

        public void SetFiberServiceContractEndDate(int serviceId, DateTime contractEndDate)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceContractEndDate(serviceId, contractEndDate);
        }

        public void SetFiberServiceAutoSuspension(int serviceId, bool isAutoSuspensionEnabled)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceAutoSuspension(serviceId, isAutoSuspensionEnabled);
        }

        public void SetFiberServiceAutoDeactivation(int serviceId, bool isAutoDeactivationEnabled)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceAutoDeactivation(serviceId, isAutoDeactivationEnabled);
        }

        public int PassiveInvoiceInsertTemplateEntryCheckCriteriaParameter(int passiveInvoiceTemplateEntryId, int passiveInvoiceCheckCriteriaParameterId)
        {
            return _arubaDeliveryFullDAL.Context.PassiveInvoiceInsertTemplateEntryCheckCriteriaParameter(passiveInvoiceTemplateEntryId, passiveInvoiceCheckCriteriaParameterId);
        }

        public int PassiveInvoiceInsertTemplateEntryCheckCriteriaParameterValue(int passiveInvoiceTemplateEntryId, int passiveInvoiceCheckCriteriaParameterId, int passiveInvoiceCheckCriteriaParameterValueId)
        {
            return _arubaDeliveryFullDAL.Context.PassiveInvoiceInsertTemplateEntryCheckCriteriaParameterValue(passiveInvoiceTemplateEntryId, passiveInvoiceCheckCriteriaParameterId, passiveInvoiceCheckCriteriaParameterValueId);
        }

        public void PassiveInvoiceDeleteTemplateEntryCheckCriteriaParameters(int passiveInvoiceTemplateEntryId)
        {
            _arubaDeliveryFullDAL.Context.PassiveInvoiceDeleteTemplateEntryCheckCriteriaParameters(passiveInvoiceTemplateEntryId);
        }

        public void FiberServiceEmptyInterventionUpdateOperation(int fiberServiceEmptyInterventionId, int? operationId)
        {
            _arubaDeliveryFullDAL.Context.FiberServiceEmptyInterventionUpdateOperation(fiberServiceEmptyInterventionId, operationId);
        }

        public void FiberServiceEmptyInterventionUpdateOrderInformation(int fiberServiceEmptyInterventionId, int orderId, DateTime orderCreationDateUtc)
        {
            _arubaDeliveryFullDAL.Context.FiberServiceEmptyInterventionUpdateOrderInformation(fiberServiceEmptyInterventionId, orderId, orderCreationDateUtc);
        }

        public void FiberServiceEmptyInterventionUpdateStatus(int fiberServiceEmptyInterventionId, DTO.Enums.FiberServiceEmptyInterventionPinStatuses fiberServiceEmptyInterventionStatus)
        {
            _arubaDeliveryFullDAL.Context.FiberServiceEmptyInterventionUpdateStatus(fiberServiceEmptyInterventionId, (int)fiberServiceEmptyInterventionStatus);
        }

        public int FiberServiceEmptyInterventionInsertPin(int workOrderId, string pin, string operatorReason, DTO.Enums.FiberServiceEmptyInterventionPinStatuses fiberServiceEmptyInterventionStatus, DateTime creationDateUtc, string createdBy)
        {
            return _arubaDeliveryFullDAL.Context.FiberServiceEmptyInterventionInsertPin(workOrderId, pin, operatorReason, (int)fiberServiceEmptyInterventionStatus, creationDateUtc, createdBy).FirstOrDefault().Value;
        }

        public void SetFiberServicePendingDeactivation(int serviceId, bool isDeactivationPending)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServicePendingDeactivation(serviceId, isDeactivationPending);
        }

        public void SetFiberServiceExternalIdsDismissed(int serviceId, bool areExternalIdsDismissed)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceExternalIdsDismissed(serviceId, areExternalIdsDismissed);
        }

        public bool SetFiberServiceRenewJobOrderId(int jobId, int? orderId)
        {
            var result = new ObjectParameter("Result", typeof(int));
            _arubaDeliveryFullDAL.Context.SetFiberServiceRenewJobOrderId(jobId, orderId, result);

            return (int)result.Value > 0;
        }

        public int CreateServiceNotification(int serviceId, DTO.Enums.ServiceNotificationType serviceNotificationTypeId, string notificationKey, DTO.Enums.ServiceNotificationStatus serviceNotificationStatusId, DateTime sentAtUtc, string sendErrorMessage = null)
        {
            return _arubaDeliveryFullDAL.Context.CreateServiceNotification(serviceId, (int)serviceNotificationTypeId, notificationKey, (int)serviceNotificationStatusId, sentAtUtc, sendErrorMessage).FirstOrDefault().Value;
        }

        public bool SetFiberServiceRenewJobStarted(int jobId, int? jobWorkflowMessageId, DateTime startedOnUtc)
        {
            var result = new ObjectParameter("Result", typeof(int));
            _arubaDeliveryFullDAL.Context.SetFiberServiceRenewJobStarted(jobId, jobWorkflowMessageId, startedOnUtc, result);

            return (int)result.Value > 0;
        }

        public void SetFiberServiceRenewJobSuccess(int jobId, bool? isSuccess)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceRenewJobSuccess(jobId, isSuccess);
        }

        public void SetFiberServiceRenewJobType(int jobId, string jobType)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceRenewJobType(jobId, jobType);
        }

        public int CreateFiberServiceComplianceCommunication(int year, DTO.Enums.FiberServiceComplianceCommunicationTypes communicationType)
        {
            return _arubaDeliveryFullDAL.Context.CreateFiberServiceComplianceCommunication(year, (int)communicationType).FirstOrDefault().Value;
        }

        public int CreateFiberServiceComplianceCommunicationDetail(int fiberServiceComplianceCommunicationId, DTO.Enums.FiberServiceComplianceCommunicationDetailStatuses fiberServiceComplianceCommunicationDetailStatusId, DTO.Enums.FiberServiceComplianceCommunicationServiceTypes fiberServiceComplianceCommunicationServiceTypeId, int serviceId, string lineIdentificationCode, string login, string customerSurname, string customerName, string email, string service, bool? hasVoice, DateTime? contractRenewDate, int? orderId, decimal? monthlyFeePriceList, decimal? monthlyFeePromotion, decimal? activationCost, decimal? vatRate, int? paymentPeriod)
        {
            return _arubaDeliveryFullDAL.Context.CreateFiberServiceComplianceCommunicationDetail(fiberServiceComplianceCommunicationId, (int)fiberServiceComplianceCommunicationDetailStatusId, (int)fiberServiceComplianceCommunicationServiceTypeId, serviceId, lineIdentificationCode, login, customerSurname, customerName, email, service, hasVoice, contractRenewDate, orderId, monthlyFeePriceList, monthlyFeePromotion, activationCost, vatRate, paymentPeriod)
                .FirstOrDefault().Value;
        }

        public void SetFiberServiceComplianceCommunicationDetailStatus(int fiberServiceComplianceCommunicationDetailId, DTO.Enums.FiberServiceComplianceCommunicationDetailStatuses fiberServiceComplianceCommunicationDetailStatusId, string sendErrorMessage = null, DateTime? sendAtUtc = null)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceComplianceCommunicationDetailStatus(fiberServiceComplianceCommunicationDetailId, (int)fiberServiceComplianceCommunicationDetailStatusId, sendErrorMessage, sendAtUtc);
        }

        public void SetFiberServiceComplianceCommunicationExecutionStarted(int fiberServiceComplianceCommunicationId, DateTime startExecutionDateUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceComplianceCommunicationExecutionStarted(fiberServiceComplianceCommunicationId, startExecutionDateUtc);
        }

        public void SetFiberServiceComplianceCommunicationStatus(int fiberServiceComplianceCommunicationId, DTO.Enums.ServiceNotificationsStatuses fiberServiceComplianceCommunicationStatusId, string errorMessage = null)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceComplianceCommunicationStatus(fiberServiceComplianceCommunicationId, (int)fiberServiceComplianceCommunicationStatusId, errorMessage);
        }

        public void SetFiberServiceRenewJobBatchResult(int jobId, string processingDetails = null, int? jobEnqueuedMessageId = null)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceRenewJobBatchResult(jobId, processingDetails, jobEnqueuedMessageId);
        }

        public void CreateFiberServiceVoucher(int serviceId, string code, DateTime createdOnUtc, DateTime updatedOnUtc, DTO.Enums.FiberServiceVoucherType fiberServiceVoucherType)
        {
            _arubaDeliveryFullDAL.Context.CreateFiberServiceVoucher(serviceId, code, createdOnUtc, updatedOnUtc, (int)fiberServiceVoucherType);
        }

        public void SetFiberServiceVoucherCode(int fiberServiceVoucherId, string code)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceVoucherCode(fiberServiceVoucherId, code);
        }

        public void SetFiberServiceVoucherProcessed(int fiberServiceVoucherId, bool processed, int numberOfAttempts)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceVoucherProcessed(fiberServiceVoucherId, processed, numberOfAttempts);
        }

        public void SetFiberServiceCgnatEnabled(int serviceId, bool isEnabled)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceCgnatEnabled(serviceId, isEnabled);
        }

        public void SetFiberServiceCgnatPendingWorkOrderId(int serviceId, int? workOrderId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceCgnatPendingWorkOrderId(serviceId, workOrderId);
        }

        public int AddFiberServiceParentalControlSetting(int serviceId, int? dnsServerId, DTO.Enums.ServiceStatus status, DateTime requestedOnUtc, string requestedBy)
        {
            var result = new ObjectParameter("ParentalControlSettingId", typeof(int));
            _arubaDeliveryFullDAL.Context.AddFiberServiceParentalControlSetting(serviceId, dnsServerId, (int)status, requestedOnUtc, requestedBy, result);

            return (int)result.Value;
        }

        public void SetFiberServiceParentalControlSettingId(int serviceId, int? settingId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceParentalControlSettingId(serviceId, settingId);
        }

        public bool SetFiberServiceParentalControlSettingProcessingResult(int settingId, string processingId, DTO.Enums.ServiceStatus status, bool isProcessed, string processingDetails = null, string radiusRequest = null, string radiusResponse = null)
        {
            var result = new ObjectParameter("Result", typeof(int));
            _arubaDeliveryFullDAL.Context.SetFiberServiceParentalControlSettingProcessingResult(settingId, processingId, (int)status, isProcessed, processingDetails, radiusRequest, radiusResponse, result);

            return (int)result.Value > 0;
        }

        public void AddFiberServiceRevertedSddOrder(int orderId, int serviceId, string customer, decimal totalWithVat, DateTime suspensionDate, DateTime deactivationDate)
        {
            _arubaDeliveryFullDAL.Context.AddFiberServiceRevertedSddOrder(orderId, serviceId, customer, totalWithVat, suspensionDate, deactivationDate);
        }

        public void SetFiberServiceRevertedSddProcessed(int orderId, bool isProcessed)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceRevertedSddProcessed(orderId, isProcessed);
        }

        public void SetFiberServiceRevertedSddResolved(int orderId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceRevertedSddResolved(orderId);
        }

        public void AddFiberServiceTypeChangeLog(int serviceId, DTO.Enums.FiberServiceType sourceServiceType, DTO.Enums.FiberServiceType destinationServiceType, DateTime changedOnUtc, string changedBy)
        {
            _arubaDeliveryFullDAL.Context.AddFiberServiceTypeChangeLog(serviceId, (int)sourceServiceType, (int)destinationServiceType, changedOnUtc, changedBy);
        }

        public void SetFiberServiceType(int serviceId, DTO.Enums.FiberServiceType serviceType)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceType(serviceId, (int)serviceType);
        }

        public void SetFiberServiceRouterType(int serviceId, int? routerTypeId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceRouterType(serviceId, routerTypeId);
        }

        public void SetFiberServiceSupportType(int serviceId, int? supportTypeId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceSupportType(serviceId, supportTypeId);
        }

        public void SetFiberServiceActivationBillingType(int serviceId, int? activationBillingTypeId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceActivationBillingType(serviceId, activationBillingTypeId);
        }

        public void CreateFiberXboxGamePassVoucher(int serviceId, int orderId, DateTime requestedOnUtc, DTO.Enums.FiberXboxGamePassVoucherStatus voucherStatus)
        {
            _arubaDeliveryFullDAL.Context.CreateFiberXboxGamePassVoucher(serviceId, orderId, requestedOnUtc, (int)voucherStatus);
        }

        public bool UpdateFiberXboxGamePassVoucherProcessingState(int voucherId, int processingJobId, DTO.FiberXboxGamePassVoucherProcessingState processingState)
        {
            var result = new ObjectParameter("Result", typeof(int));
            _arubaDeliveryFullDAL.Context.UpdateFiberXboxGamePassVoucherProcessingState(voucherId, processingJobId, (int)processingState.VoucherStatus, processingState.SerialNumber, processingState.PinCode, processingState.GeneratedOnUtc,
                processingState.RevokedOnUtc, processingState.IsProcessed, processingState.IsProcessing, processingState.IsAborted, (int?)processingState.ProcessingStatus, processingState.GenerationTransactionId, processingState.ReversalTransactionId,
                processingState.ProcessingAttempt, processingState.GenerationAttempt, processingState.ReversalAttempt, processingState.ProcessingLockedUntilUtc, result);

            return (int)result.Value > 0;
        }

        public bool SetFiberXboxGamePassVoucherProcessingStarted(int voucherId, DateTime startedOnUtc, int processingJobId, DTO.Enums.FiberXboxGamePassVoucherProcessingStatus? processingStatus, DTO.Enums.FiberXboxGamePassVoucherStatus voucherStatus, DateTime? processingLockedUntilUtc)
        {
            var result = new ObjectParameter("Result", typeof(int));
            _arubaDeliveryFullDAL.Context.SetFiberXboxGamePassVoucherProcessingStarted(voucherId, startedOnUtc, processingJobId, (int?)processingStatus, (int)voucherStatus, processingLockedUntilUtc, result);

            return (int)result.Value > 0;
        }

        public int AddFiberXboxGamePassVoucherProcessingJob(int voucherId, DateTime createdOnUtc)
        {
            var processingJobId = new ObjectParameter("Result", typeof(int));
            _arubaDeliveryFullDAL.Context.AddFiberXboxGamePassVoucherProcessingJob(voucherId, createdOnUtc, processingJobId);

            return (int)processingJobId.Value;
        }

        public void AddFiberXboxGamePassVoucherUsedEpayTransactionId(string epayTransactionId)
        {
            _arubaDeliveryFullDAL.Context.AddFiberXboxGamePassVoucherUsedEpayTransactionId(epayTransactionId);
        }

        public void SetFiberXboxGamePassVoucherProcessingJobEnqueueResult(int jobId, int? messageId, string errorLog)
        {
            _arubaDeliveryFullDAL.Context.SetFiberXboxGamePassVoucherProcessingJobEnqueueResult(jobId, messageId, errorLog);
        }

        public void UpdateFiberXboxGamePassVoucherProcessingJobState(int jobId, FiberXboxGamePassVoucherProcessingJobState processingJobState)
        {
            _arubaDeliveryFullDAL.Context.UpdateFiberXboxGamePassVoucherProcessingJobState(jobId, processingJobState.ProcessingMessageId, processingJobState.StartedOnUtc, processingJobState.FinishedOnUtc, processingJobState.UpdatedOnUtc,
                processingJobState.ProcessingAttempt, (int?)processingJobState.InitialProcessingStatus, (int?)processingJobState.ResultProcessingStatus, processingJobState.GenerationTransactionId, processingJobState.GenerationAttempt,
                processingJobState.ReversalTransactionId, processingJobState.ReversalAttempt, processingJobState.IsStale, processingJobState.IsCompleted, processingJobState.ApiCommLog, processingJobState.ErrorLog);
        }

        public void SetFiberXboxGamePassVoucherProcessingReady(int voucherId, DateTime readyFromUtc, DTO.Enums.FiberXboxGamePassVoucherStatus voucherStatus)
        {
            _arubaDeliveryFullDAL.Context.SetFiberXboxGamePassVoucherProcessingReady(voucherId, readyFromUtc, (int)voucherStatus);
        }

        public bool SetFiberXboxGamePassVoucherProcessingJobStarted(int jobId, int voucherId, int? processingMessageId, DateTime startedOnUtc)
        {
            var result = new ObjectParameter("Result", typeof(int));
            _arubaDeliveryFullDAL.Context.SetFiberXboxGamePassVoucherProcessingJobStarted(jobId, voucherId, processingMessageId, startedOnUtc, result);

            return (int)result.Value > 0;
        }

        public bool SetFiberXboxGamePassVoucherProcessingAborted(int voucherId, DateTime abortedOnUtc, int processingJobId, DTO.Enums.FiberXboxGamePassVoucherProcessingStatus? processingStatus, DTO.Enums.FiberXboxGamePassVoucherStatus voucherStatus)
        {
            var result = new ObjectParameter("Result", typeof(int));
            _arubaDeliveryFullDAL.Context.SetFiberXboxGamePassVoucherProcessingAborted(voucherId, abortedOnUtc, processingJobId, (int?)processingStatus, (int)voucherStatus, result);

            return (int)result.Value > 0;
        }

        public void SetFiberXboxGamePassVoucherProcessingAbortRequested(int voucherId, bool isAborted)
        {
            _arubaDeliveryFullDAL.Context.SetFiberXboxGamePassVoucherProcessingAbortRequested(voucherId, isAborted);
        }

        public void SetFiberXboxGamePassVoucherManualProcessing(int voucherId, int processingJobId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberXboxGamePassVoucherManualProcessing(voucherId, processingJobId);
        }

        public void SetPSAToken(string type, string value)
        {
            _arubaDeliveryFullDAL.Context.SetPSAToken(type, value);
        }

        public void SetPSAFileChecksum(string type, string checksum)
        {
            _arubaDeliveryFullDAL.Context.SetPSAFileChecksum(type, checksum);
        }

        public void CreatePSAItem(string ticketId, PiracyShieldAgentProcessingStatuses pSAProcessingStatusId, string type, string value, Nullable<System.DateTime> ticketCreationDate, Nullable<System.DateTime> creationDate, Nullable<System.DateTime> lastUpdateDate, Nullable<System.DateTime> expirationDate)
        {
            _arubaDeliveryFullDAL.Context.CreatePSAItem(ticketId, (int)pSAProcessingStatusId, type, value, ticketCreationDate, creationDate, lastUpdateDate, expirationDate);
        }

        public void SetPSAItemErrorDescription(string value, string errorDescription)
        {
            _arubaDeliveryFullDAL.Context.SetPSAItemErrorDescription(value, errorDescription);
        }

        public void SetPSAItemStatus(string value, PiracyShieldAgentProcessingStatuses processingStatuses)
        {
            _arubaDeliveryFullDAL.Context.SetPSAItemStatus(value, (int?)processingStatuses);
        }

        public void SetPSAProcessingStartDate(string value, DateTime processingStartDate)
        {
            _arubaDeliveryFullDAL.Context.SetPSAProcessingStartDate(value, processingStartDate);
        }

        public void SetPSAProcessingEndDate(string value, DateTime processingEndDate)
        {
            _arubaDeliveryFullDAL.Context.SetPSAProcessingEndDate(value, processingEndDate);
        }

        public int CreateFiberServiceRouterReturn(int serviceId, int workOrderId, DateTime processingStartedOnUtc)
        {
            var result = new ObjectParameter("RouterReturnId", typeof(int));
            _arubaDeliveryFullDAL.Context.CreateFiberServiceRouterReturn(serviceId, workOrderId, processingStartedOnUtc, result);

            return (int)result.Value;
        }

        public void UpdateFiberServiceRouterReturn(int routerReturnId, DTO.FiberServiceRouterReturn routerReturn)
        {
            _arubaDeliveryFullDAL.Context.UpdateFiberServiceRouterReturn(routerReturnId, routerReturn.PickupCode, routerReturn.PickupScheduledOnUtc, routerReturn.ReturnedOnUtc, routerReturn.RouterReturnOrderId, routerReturn.IsCustomerUnreachable);
        }

        public void SetFiberServiceRouterReturnId(int serviceId, int routerReturnId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceRouterReturnId(serviceId, routerReturnId);
        }

        public int? SetFiberServiceRouterReturnChanged(int routerReturnId, int changeNumber)
        {
            var result = new ObjectParameter("Result", typeof(int));
            _arubaDeliveryFullDAL.Context.SetFiberServiceRouterReturnChanged(routerReturnId, changeNumber, result);

            return result.Value != DBNull.Value ? (int?)result.Value : null;
        }

        public string GetFiberServiceReferralCodeToAssign()
        {
            return _arubaDeliveryFullDAL.Context.GetFiberServiceReferralCodeToAssign().SingleOrDefault();
        }

        public bool SetFiberServiceReferralCodeAssigned(string code, int serviceId)
        {
            var result = new ObjectParameter("Result", typeof(int));
            _arubaDeliveryFullDAL.Context.SetFiberServiceReferralCodeAssigned(code, serviceId, result);

            return (int)result.Value > 0;
        }

        public void AddFiberServiceReferral(int referredServiceId, int referrerServiceId, int campaignId, string priceListCode)
        {
            _arubaDeliveryFullDAL.Context.AddFiberServiceReferral(referredServiceId, referrerServiceId, campaignId, priceListCode);
        }

        public void SetFiberServiceReferralCode(int serviceId, string code)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceReferralCode(serviceId, code);
        }

        public void SetFiberServiceReferralEffective(int referralId, bool isEffective, DateTime effectiveOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceReferralEffective(referralId, isEffective, effectiveOnUtc);
        }

        public void SetFiberServiceReferralApplied(int referralId, decimal discountedAmount, bool isFinalized, DateTime? finalizedOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceReferralApplied(referralId, discountedAmount, isFinalized, finalizedOnUtc);
        }

        public void CreateFiberYoloCyberSecurityService(int additionalServiceId, FiberYoloCyberSecurityOrder yoloServiceOrder)
        {
            _arubaDeliveryFullDAL.Context.CreateFiberYoloCyberSecurityService(additionalServiceId, yoloServiceOrder.SerialNumber1, yoloServiceOrder.SerialNumber2);
        }

        public void CreateFiberYoloHomeAssistanceService(int additionalServiceId, FiberYoloHomeAssistanceOrder yoloServiceOrder)
        {
            _arubaDeliveryFullDAL.Context.CreateFiberYoloHomeAssistanceService(additionalServiceId, yoloServiceOrder.EgonAddressId, yoloServiceOrder.ProvinceCode, yoloServiceOrder.ZipCode, yoloServiceOrder.CityName, yoloServiceOrder.AddressName, yoloServiceOrder.AddressNumber, yoloServiceOrder.AddressNumberExtension);
        }

        public int? SetFiberServiceAdditionalServiceChanged(int additionalServiceId, int lastChangeId)
        {
            var result = new ObjectParameter("Result", typeof(int));
            _arubaDeliveryFullDAL.Context.SetFiberServiceAdditionalServiceChanged(additionalServiceId, lastChangeId, result);

            return result.Value != DBNull.Value ? (int?)result.Value : null;
        }

        public void SetFiberServiceAdditionalServiceActivationWorkOrder(int additionalServiceId, int workOrderId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceAdditionalServiceActivationWorkOrder(additionalServiceId, workOrderId);
        }

        public void SetFiberServiceAdditionalServiceDectivationWorkOrder(int additionalServiceId, int workOrderId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceAdditionalServiceDectivationWorkOrder(additionalServiceId, workOrderId);
        }

        public void SetFiberYoloCyberSecurityServiceNumber(int additionalServiceId, string serviceNumber, string serviceNumber2)
        {
            _arubaDeliveryFullDAL.Context.SetFiberYoloCyberSecurityServiceNumber(additionalServiceId, serviceNumber, serviceNumber2);
        }

        public void SetFiberYoloHomeAssistanceServiceNumber(int additionalServiceId, string serviceNumber)
        {
            _arubaDeliveryFullDAL.Context.SetFiberYoloHomeAssistanceServiceNumber(additionalServiceId, serviceNumber);
        }

        public void SetFiberYoloProvisioningJobExecuted(int jobId, DateTime executedOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberYoloProvisioningJobExecuted(jobId, executedOnUtc);
        }

        public void SetFiberYoloProvisioningJobCompleted(int jobId, DateTime completedOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberYoloProvisioningJobCompleted(jobId, completedOnUtc);
        }

        public void SetFiberYoloProvisioningJobStatistics(int jobId, int cyberSecurityRemoteFilesCount, int homeAssistanceRemoteFilesCount)
        {
            _arubaDeliveryFullDAL.Context.SetFiberYoloProvisioningJobStatistics(jobId, cyberSecurityRemoteFilesCount, homeAssistanceRemoteFilesCount);
        }

        public void AddFiberYoloProvisioningRequest(int additionalServiceId, int workOrderId, string serviceNumber, DTO.Enums.FiberYoloProvisioningRequestActionType actionType, DateTime actionDate, DateTime processingDate, string batchId)
        {
            _arubaDeliveryFullDAL.Context.AddFiberYoloProvisioningRequest(additionalServiceId, workOrderId, serviceNumber, (int)actionType, actionDate, processingDate, batchId);
        }

        public void SetFiberYoloProvisioningRequestSent(int requestId, DateTime sentOnUtc, string filename)
        {
            _arubaDeliveryFullDAL.Context.SetFiberYoloProvisioningRequestSent(requestId, sentOnUtc, filename);
        }

        public void SetFiberYoloProvisioningResultReceived(int requestId, DateTime? receivedOnUtc, string filename, bool? isSuccess, string reason)
        {
            _arubaDeliveryFullDAL.Context.SetFiberYoloProvisioningResultReceived(requestId, receivedOnUtc, filename, isSuccess, reason);
        }

        public void SetFiberYoloProvisioningRequestNotified(int requestId, DateTime notifiedOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberYoloProvisioningRequestNotified(requestId, notifiedOnUtc);
        }

        public int AddFiberYoloProvisioningJob(DateTime processingDate, DateTime lastExecutedOnUtc)
        {
            var jobId = new ObjectParameter("JobId", typeof(int));
            _arubaDeliveryFullDAL.Context.AddFiberYoloProvisioningJob(processingDate, lastExecutedOnUtc, jobId);

            return (int)jobId.Value;
        }

        public void SetFiberYoloProvisioningJobBatchCreated(int jobId, DateTime batchCreatedOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberYoloProvisioningJobBatchCreated(jobId, batchCreatedOnUtc);
        }

        public void SetFiberYoloProvisioningRequestProcessingBatch(int requestId, DateTime processingDate, string batchId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberYoloProvisioningRequestProcessingBatch(requestId, processingDate, batchId);
        }

        public void SetFiberServiceAdditionalServiceAlwaysBillFrom(int additionalServiceId, DateTime alwaysBillFromDate)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceAdditionalServiceAlwaysBillFrom(additionalServiceId, alwaysBillFromDate);
        }

        public void SetFiberServiceAdditionalServiceAlwaysBillTo(int additionalServiceId, DateTime alwaysBillToDate)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceAdditionalServiceAlwaysBillTo(additionalServiceId, alwaysBillToDate);
        }

        public void UpdateStopGoWithBilledDateAndDiscount(int stopGoId, DateTime billedDate, decimal discount, int idOrder)
        {
            _arubaDeliveryFullDAL.Context.UpdateStopGoWithBilledDateAndDiscount(stopGoId, billedDate, discount, idOrder);
        }

        public bool SetReverseDNSZoneLock(string zone, string IPAddress, int lockInMin)
        {
            var result = new ObjectParameter("Result", typeof(int));
            _arubaDeliveryFullDAL.Context.SetReverseDnsLock(zone, IPAddress, lockInMin, result);

            return result.Value.ToBool();
        }

        public bool DeleteReverseDNSZoneLock(string zone)
        {
            var result = new ObjectParameter("Result", typeof(int));
            _arubaDeliveryFullDAL.Context.DeleteReverseDnsLock(zone, result);

            return result.Value.ToBool();
        }

        public void SetFiberServiceVoiceProfileId(int additionalServiceId, int voiceProfile)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceVoiceProfileId(additionalServiceId, voiceProfile);
        }

        public void SetFiberServiceDeactivationReason(int serviceId, DTO.Enums.FiberServiceDeactivationReason reason)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceDeactivationReason(serviceId, (int)reason);
        }

        public void SetFiberServiceAppointmentSurveySent(int surveyId, DateTime sendOnUtc)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceAppointmentSurveySent(surveyId, sendOnUtc);
        }

        public void UpdateFiberServiceAppointmentSurveysToSend(DateTime minDacDate, DateTime maxDacDate)
        {
            _arubaDeliveryFullDAL.Context.UpdateFiberServiceAppointmentSurveysToSend(minDacDate, maxDacDate);
        }

        public void SetFiberServiceBillingRate(int serviceId, int rateId)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceBillingRate(serviceId, rateId);
        }

        public void SetFiberServiceAppliedDiscountValidity(int appliedDiscountId, bool isCurrent, DateTime? startDate, DateTime? endDate)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceAppliedDiscountValidity(appliedDiscountId, isCurrent, startDate, endDate);
        }

        public int AddFiberServiceCostSummaryReport(DateTime lastModificationOnUtc, int yar, int month, string createdByUser)
        {
            return _arubaDeliveryFullDAL.Context.AddFiberServiceCostSummaryReport(lastModificationOnUtc, yar, month, createdByUser);
        }

        public int DeleteFiberServiceCostSummaryReport(int fiberServiceCostSummaryReportId)
        {
            return _arubaDeliveryFullDAL.Context.DeleteFiberServiceCostSummaryReport(fiberServiceCostSummaryReportId);
        }

        public int SetFiberServiceCostSummaryReportModified(int fiberServiceCostSummaryReportId, string lastModificationByUser)
        {
            return _arubaDeliveryFullDAL.Context.SetFiberServiceCostSummaryReportModified(fiberServiceCostSummaryReportId, lastModificationByUser);
        }

        public int SetFiberServiceCostSummaryReportStatus(int fiberServiceCostSummaryReportId, FiberServiceCostSummaryReportStatuses fiberServiceCostSummaryReportStatus)
        {
            return _arubaDeliveryFullDAL.Context.SetFiberServiceCostSummaryReportStatus(fiberServiceCostSummaryReportId, (int)fiberServiceCostSummaryReportStatus);
        }

        public int SetFiberServiceCostSummaryReportClosed(int fiberServiceCostSummaryReportId)
        {
            return _arubaDeliveryFullDAL.Context.SetFiberServiceCostSummaryReportClosed(fiberServiceCostSummaryReportId);
        }

        public int AddFiberServiceCostSummaryReportInvoiceFile(int fiberServiceCostSummaryReportId, int fiberServiceCostSummaryReportInvoiceFileTypeId, string code, DateTime referenceDate, string fileName, DateTime uploadedOnUtc)
        {
            var fiberServiceCostSummaryReportInvoiceFileId_ObjectParameter = new ObjectParameter("FiberServiceCostSummaryReportInvoiceFileId", typeof(int));

            _arubaDeliveryFullDAL.Context.AddFiberServiceCostSummaryReportInvoiceFile(fiberServiceCostSummaryReportId, fiberServiceCostSummaryReportInvoiceFileTypeId, code, referenceDate, fileName, uploadedOnUtc, fiberServiceCostSummaryReportInvoiceFileId_ObjectParameter);

            return (int)fiberServiceCostSummaryReportInvoiceFileId_ObjectParameter.Value;
        }

        public void DeleteFiberServiceCostSummaryReportInvoiceFile(int fiberServiceCostSummaryReportId, int fiberServiceCostSummaryReportInvoiceFileTypeId)
        {
            _arubaDeliveryFullDAL.Context.DeleteFiberServiceCostSummaryReportInvoiceFile(fiberServiceCostSummaryReportId, fiberServiceCostSummaryReportInvoiceFileTypeId);
        }

        public void SetFiberServiceCostSummaryReportInvoiceFileProcessed(int fiberServiceCostSummaryReportInvoiceFileId, decimal totalCost, decimal arubaCost, decimal seflowCost, decimal employeeCost, decimal unknownCost)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceCostSummaryReportInvoiceFileProcessed(fiberServiceCostSummaryReportInvoiceFileId, totalCost: totalCost, arubaCost: arubaCost, seflowCost: seflowCost, employeeCost: employeeCost, unknownCost: unknownCost);
        }

        public void SetFiberServiceCostSummaryReportInvoiceFileStatus(int fiberServiceCostSummaryReportInvoiceFileId, FiberServiceCostSummaryReportInvoiceFileStatuses fiberServiceCostSummaryReportInvoiceFileStatus)
        {
            _arubaDeliveryFullDAL.Context.SetFiberServiceCostSummaryReportInvoiceFileStatus(fiberServiceCostSummaryReportInvoiceFileId, (int)fiberServiceCostSummaryReportInvoiceFileStatus);
        }

        public void ImportFiberServiceCostSummaryReportDataCollection(List<FiberServiceCostSummaryReportDataCollection> dataColletions)
        {
            var importedOnUtc = DateTime.UtcNow;

            var dataTable = new DataTable();
            var dataColumns = new DataColumn[9]
            {
                new DataColumn("FiberServiceCostSummaryReportInvoiceFileId", typeof(int)),
                new DataColumn("ResourceId", typeof(string)),
                new DataColumn("WorkOrderId", typeof(string)),
                new DataColumn("FWe2eId", typeof(string)),
                new DataColumn("OperatorCode", typeof(string)),
                new DataColumn("CompetenceDateFrom", typeof(DateTime)),
                new DataColumn("CompetenceDateTo", typeof(DateTime)),
                new DataColumn("ItemDescription", typeof(string)),
                new DataColumn("Amount", typeof(decimal))
            };

            dataTable.Columns.AddRange(dataColumns);

            foreach (FiberServiceCostSummaryReportDataCollection item in dataColletions)
            {
                dataTable.Rows.Add(item.FiberServiceCostSummaryReportInvoiceFileId, item.ResourceId, item.WorkOrderId, item.FWe2eId, item.OperatorCode, item.CompetenceDateFrom, item.CompetenceDateTo, item.ItemDescription, item.Amount);
            }

            using (var sqlBulkCopy = new SqlBulkCopy((SqlConnection)_arubaDeliveryFullDAL.Context.Database.Connection, SqlBulkCopyOptions.Default, (SqlTransaction)_deliveryTransaction.UnderlyingTransaction))
            {
                sqlBulkCopy.DestinationTableName = "FiberServiceCostSummaryReportDataCollections";

                // Defining ColumnMappings allows to keep any columns order in DataTable.Columns
                sqlBulkCopy.ColumnMappings.Add("FiberServiceCostSummaryReportInvoiceFileId", "FiberServiceCostSummaryReportInvoiceFileId");
                sqlBulkCopy.ColumnMappings.Add("ResourceId", "ResourceId");
                sqlBulkCopy.ColumnMappings.Add("WorkOrderId", "WorkOrderId");
                sqlBulkCopy.ColumnMappings.Add("FWe2eId", "FWe2eId");
                sqlBulkCopy.ColumnMappings.Add("OperatorCode", "OperatorCode");
                sqlBulkCopy.ColumnMappings.Add("CompetenceDateFrom", "CompetenceDateFrom");
                sqlBulkCopy.ColumnMappings.Add("CompetenceDateTo", "CompetenceDateTo");
                sqlBulkCopy.ColumnMappings.Add("ItemDescription", "ItemDescription");
                sqlBulkCopy.ColumnMappings.Add("Amount", "Amount");

                sqlBulkCopy.WriteToServer(dataTable);
            }
        }

        public int AddFiberServiceEInvoicingOrderQueueItem(int orderId, int fiberServiceId, bool isRenew = false, string invoicePec = null, string sdiCode = null, int? invoiceCustomerType = null, int? processingId = null)
        {
            var result = new ObjectParameter("QueueItemId", typeof(int));
            _arubaDeliveryFullDAL.Context.AddFiberServiceEInvoicingOrderQueueItem(orderId, fiberServiceId, isRenew, invoicePec, sdiCode, invoiceCustomerType, processingId, result);

            return (int)result.Value;
        }

        public void DeleteFiberServiceEInvoicingOrderQueueItem(int queueItemId)
        {
            _arubaDeliveryFullDAL.Context.DeleteFiberServiceEInvoicingOrderQueueItem(queueItemId);
        }

        public bool UpdateFiberServiceEInvoicingOrderQueueItemProcessing(int queueItemId, int? processingId, string processingDetails = null)
        {
            var result = new ObjectParameter("Result", typeof(int));
            _arubaDeliveryFullDAL.Context.UpdateFiberServiceEInvoicingOrderQueueItemProcessing(queueItemId, processingId, processingDetails, result);

            return (int)result.Value > 0;
        }

        public int SaveFiberServiceIdentityDocumentSelfVerification(DTO.FiberServiceIdentityDocumentSelfVerification documentSelfVerification)
        {
            var verificationAttempt = new ObjectParameter("VerificationAttempt", typeof(int));
            _arubaDeliveryFullDAL.Context.SaveFiberServiceIdentityDocumentSelfVerification(documentSelfVerification.SessionId, documentSelfVerification.LoginId, documentSelfVerification.Login, 
                (int)documentSelfVerification.DocumentType, documentSelfVerification.DocumentNumber, documentSelfVerification.IssueDate, documentSelfVerification.ExpirationDate,
                documentSelfVerification.FirstName, documentSelfVerification.LastName, documentSelfVerification.PhoneNumber, documentSelfVerification.VerificationId, documentSelfVerification.VerificationRequestedOnUtc, verificationAttempt);

            return (int)verificationAttempt.Value;
        }

        public bool SetFiberServiceIdentityDocumentSelfVerificationOtpAuthRequest(string sessionId, int loginId, string verificationId, string otpAuthRequestId)
        {
            var result = new ObjectParameter("Result", typeof(int));
            _arubaDeliveryFullDAL.Context.SetFiberServiceIdentityDocumentSelfVerificationOtpAuthRequest(sessionId, loginId, verificationId, otpAuthRequestId, result);

            return (int)result.Value > 0;
        }

        public bool SetFiberServiceIdentityDocumentSelfVerificationCompleted(string sessionId, int loginId, string verificationId, DateTime verifiedOnUtc)
        {
            var result = new ObjectParameter("Result", typeof(int));
            _arubaDeliveryFullDAL.Context.SetFiberServiceIdentityDocumentSelfVerificationCompleted(sessionId, loginId, verificationId, verifiedOnUtc, result);

            return (int)result.Value > 0;
        }

        public void CreateFiberServiceIdentityDocument(DTO.FiberServiceIdentityDocument identityDocument)
        {
            _arubaDeliveryFullDAL.Context.CreateFiberServiceIdentityDocument(identityDocument.FiberServiceId, identityDocument.LoginId, identityDocument.Login, (int)identityDocument.DocumentType, identityDocument.DocumentNumber,
                identityDocument.IssueDate, identityDocument.ExpirationDate, identityDocument.FirstName, identityDocument.LastName, identityDocument.SelfVerifyOnUtc, identityDocument.SelfVerifyPhoneNumber);
        }

        public int DeleteFiberServiceIdentityDocumentSelfVerifications(DateTime verificationRequestedBeforeUtc)
        {
            var deletedCount = new ObjectParameter("DeletedCount", typeof(int));
            _arubaDeliveryFullDAL.Context.DeleteFiberServiceIdentityDocumentSelfVerifications(verificationRequestedBeforeUtc, deletedCount);

            return (int)deletedCount.Value;
        }

        public int AddFiberCartSavedOfferConfiguration(string configurationCode)
        {
            var addedConfigurationId = new ObjectParameter("AddedConfigurationId", typeof(int));
            _arubaDeliveryFullDAL.Context.AddFiberCartSavedOfferConfiguration(configurationCode, addedConfigurationId);

            return (int)addedConfigurationId.Value;
        }

        public void AddFiberCartSavedOfferConfigurationEntry(int configurationId, string entryKey, string entryValue)
        {
            _arubaDeliveryFullDAL.Context.AddFiberCartSavedOfferConfigurationEntry(configurationId, entryKey, entryValue);
        }

        public int DeleteFiberCartSavedOfferConfigurations(DateTime configurationSavedBeforeUtc)
        {
            var deletedCount = new ObjectParameter("DeletedCount", typeof(int));
            _arubaDeliveryFullDAL.Context.DeleteFiberCartSavedOfferConfigurations(configurationSavedBeforeUtc, deletedCount);

            return (int)deletedCount.Value;
        }
    }
}
