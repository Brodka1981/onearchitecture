using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Common;
using System;
using System.Data.Entity.Core.Objects;
using System.Linq;

namespace Aruba.Interfaces.Model
{
    public partial class DELIVERY_ModelInterface : ModelInterfaceBase
    {
        public SslCertificateServiceActivatingResult SetSslCertificateServiceActivating(SslCertificateServiceActivating sslCertificateServiceActivating)
        {
            var serviceID_ObjectParameter = new ObjectParameter("ServiceID", typeof(int));

            var companyID = cust_ReadModelInterface.GetCompanyIdByCode(sslCertificateServiceActivating.CompanyCode);
            var customerID = cust_ReadModelInterface.GetCustomerIdByCode(sslCertificateServiceActivating.CustomerCode);

            using (var dbTransaction = _arubaDeliveryFullDAL.Context.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
            {
                _arubaDeliveryFullDAL.Context.CreateService(
                        companyID, customerID, null,
                        (int)Aruba.Business.DTO.Enums.ProvisioningType.SSLCertificate,
                        (int)Aruba.Business.DTO.Enums.ClassOfService.DVCertificate, 1, null, UserContext.UserID, UserContext.UserName,
                        serviceID_ObjectParameter);

                var by = !string.IsNullOrEmpty(sslCertificateServiceActivating.UserIns) ?
                    sslCertificateServiceActivating.UserIns : UserContext.UserName;

                _arubaDeliveryFullDAL.Context.CreateSslCertificateService(
                    (int)serviceID_ObjectParameter.Value, sslCertificateServiceActivating.DomainName,
                    by, DateTime.UtcNow,
                    sslCertificateServiceActivating.UserIpAddress,
                    sslCertificateServiceActivating.Name,
                    sslCertificateServiceActivating.Surname,
                    sslCertificateServiceActivating.CodiceFiscale,
                    sslCertificateServiceActivating.PartitaIva,
                    sslCertificateServiceActivating.Email,
                    sslCertificateServiceActivating.ServicesStatus
                        != null ? sslCertificateServiceActivating.ServicesStatus : 1
                    );

                dbTransaction.Commit();
            }

            return new SslCertificateServiceActivatingResult
            {
                ServiceID = (int)serviceID_ObjectParameter.Value,
            };
        }

        public void ChangeSslCertificateServiceStatus(SslCertificateServiceChangeStatus sslCertificateServiceChangeStatus)
        {
            var serviceStatus = default(ServiceStatus);
            switch (sslCertificateServiceChangeStatus.Status)
            {
                case SslCertificateServiceStatus.Generating:
                case SslCertificateServiceStatus.Reactivating:
                    serviceStatus = ServiceStatus.Activating;
                    break;
                case SslCertificateServiceStatus.Generated:
                case SslCertificateServiceStatus.Reactivated:
                    serviceStatus = ServiceStatus.Active;
                    break;
                case SslCertificateServiceStatus.Suspending:
                    serviceStatus = ServiceStatus.Suspending;
                    break;
                case SslCertificateServiceStatus.Suspended:
                    serviceStatus = ServiceStatus.Suspended;
                    break;
                case SslCertificateServiceStatus.Revoking:
                    serviceStatus = ServiceStatus.Deactivating;
                    break;
                case SslCertificateServiceStatus.Revoked:
                    serviceStatus = ServiceStatus.Deactivated;
                    break;
                case SslCertificateServiceStatus.GeneratingError:
                case SslCertificateServiceStatus.GeneratingErrorBlackList:
                    serviceStatus = ServiceStatus.ActivatingError;
                    break;
                case SslCertificateServiceStatus.RenewingError:
                case SslCertificateServiceStatus.RenewingErrorBlackList:
                    serviceStatus = ServiceStatus.RenewingError;
                    break;
                case SslCertificateServiceStatus.RevokingError:
                    serviceStatus = ServiceStatus.DeactivatingError;
                    break;
                case SslCertificateServiceStatus.Renewing:
                    serviceStatus = ServiceStatus.Renewing;
                    break;
                case SslCertificateServiceStatus.Renewed:
                    serviceStatus = ServiceStatus.Renewed;
                    break;
                case SslCertificateServiceStatus.Cancelled:
                    serviceStatus = ServiceStatus.Deleted;
                    break;
                case SslCertificateServiceStatus.ToBeRevoke:
                    serviceStatus = ServiceStatus.ToBeDeactivated;
                    break;
                default:
                    throw new NotImplementedException("SslCertificateServiceChangeStatus not implemented: " +
                        sslCertificateServiceChangeStatus.Status.ToString());
            }

            using (var dbTransaction = _arubaDeliveryFullDAL.Context.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
            {
                var by = !string.IsNullOrEmpty(sslCertificateServiceChangeStatus.Operator) ?
                    sslCertificateServiceChangeStatus.Operator : UserContext.UserName;

                _arubaDeliveryFullDAL.Context.ChangeSslCertificateServiceStatus(
                    sslCertificateServiceChangeStatus.ServiceID,
                    sslCertificateServiceChangeStatus.CSR_ID,
                    sslCertificateServiceChangeStatus.CA_Certificate_ID,
                    sslCertificateServiceChangeStatus.Certificate_SerialNumber,
                    sslCertificateServiceChangeStatus.Certificate_Policy,
                    (int)sslCertificateServiceChangeStatus.Status,
                    DateTime.UtcNow, by,
                    sslCertificateServiceChangeStatus.UserIpAddress,
                    sslCertificateServiceChangeStatus.Name,
                    sslCertificateServiceChangeStatus.Surname,
                    sslCertificateServiceChangeStatus.CodiceFiscale,
                    sslCertificateServiceChangeStatus.PartitaIva,
                    sslCertificateServiceChangeStatus.Email);

                _arubaDeliveryFullDAL.Context.ChangeServiceStatus(sslCertificateServiceChangeStatus.ServiceID,
                     (int)serviceStatus, sslCertificateServiceChangeStatus.Certificate_ExpiresOnUtc,
                     sslCertificateServiceChangeStatus.ServiceDeliveryMessage,
                     DateTime.UtcNow, UserContext.UserName);

                dbTransaction.Commit();
            }
        }

        public SslCertificateInstallServiceActivatingResult SetSslCertificateInstallServiceActivating(SslCertificateInstallServiceActivating sslCertificateInstallServiceActivating)
        {
            var serviceID_Install = default(int);

            var sslCertificateInstallService = _arubaDeliveryFullDAL.Context
                .GetSslCertificateInstallServices(sslCertificateInstallServiceActivating.DomainName_Installing,
                    (int)sslCertificateInstallServiceActivating.HostingType, null, sslCertificateInstallServiceActivating.ServiceID)
                .SingleOrDefault();

            if (sslCertificateInstallService == null)
            {
                var serviceID_Install_ObjectParameter = new ObjectParameter("ServiceID", typeof(int));

                using (var dbTransaction = _arubaDeliveryFullDAL.Context.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
                {
                    _arubaDeliveryFullDAL.Context.CreateService(
                       sslCertificateInstallServiceActivating.CompanyID, sslCertificateInstallServiceActivating.CustomerID,
                       sslCertificateInstallServiceActivating.ServiceID,
                       (int)Aruba.Business.DTO.Enums.ProvisioningType.SSLCertificateInstallation,
                       (int)Aruba.Business.DTO.Enums.ClassOfService.DVCertificate, 1, null, UserContext.UserID, UserContext.UserName,
                       serviceID_Install_ObjectParameter);

                    var by = !string.IsNullOrEmpty(sslCertificateInstallServiceActivating.UserIns) ?
                        sslCertificateInstallServiceActivating.UserIns : UserContext.UserName;

                    _arubaDeliveryFullDAL.Context.CreateSslCertificateInstallService(
                        (int)serviceID_Install_ObjectParameter.Value, sslCertificateInstallServiceActivating.DomainName_Installing,
                        (int)sslCertificateInstallServiceActivating.HostingType,
                        by, DateTime.UtcNow,
                        sslCertificateInstallServiceActivating.IdDominio,
                        sslCertificateInstallServiceActivating.IdDominioTerzoLivello,
                        sslCertificateInstallServiceActivating.IdArticolo,
                        sslCertificateInstallServiceActivating.UserIpAddress,
                        sslCertificateInstallServiceActivating.Name,
                        sslCertificateInstallServiceActivating.Surname,
                        sslCertificateInstallServiceActivating.CodiceFiscale,
                        sslCertificateInstallServiceActivating.PartitaIva,
                        sslCertificateInstallServiceActivating.Email);

                    dbTransaction.Commit();
                }

                serviceID_Install = (int)serviceID_Install_ObjectParameter.Value;
            }
            else
            {
                this.ChangeSslCertificateInstallServiceStatus(new SslCertificateInstallServiceChangeStatus
                {
                    ServiceID_Install = sslCertificateInstallService.ServiceID,
                    Status = SslCertificateInstallServiceStatus.Provisioning,
                    IdDominio = sslCertificateInstallServiceActivating.IdDominio,
                    IdDominioTerzoLivello = sslCertificateInstallServiceActivating.IdDominioTerzoLivello,
                    IdArticolo = sslCertificateInstallServiceActivating.IdArticolo,
                    UserIpAddress = sslCertificateInstallServiceActivating.UserIpAddress,
                    Name = sslCertificateInstallServiceActivating.Name,
                    Surname = sslCertificateInstallServiceActivating.Surname,
                    CodiceFiscale = sslCertificateInstallServiceActivating.CodiceFiscale,
                    PartitaIva = sslCertificateInstallServiceActivating.PartitaIva,
                    Email = sslCertificateInstallServiceActivating.Email,
                    Operator = sslCertificateInstallServiceActivating.UserIns
                });

                serviceID_Install = sslCertificateInstallService.ServiceID;
            }

            return new SslCertificateInstallServiceActivatingResult
            {
                ServiceID_Install = serviceID_Install,
            };
        }

        public void ChangeSslCertificateInstallServiceStatus(SslCertificateInstallServiceChangeStatus sslCertificateInstallServiceChangeStatus)
        {
            var serviceStatus = default(ServiceStatus);
            switch (sslCertificateInstallServiceChangeStatus.Status)
            {
                case SslCertificateInstallServiceStatus.Provisioning:
                    serviceStatus = ServiceStatus.Activating;
                    break;
                case SslCertificateInstallServiceStatus.Provisioned:
                    serviceStatus = ServiceStatus.Active;
                    break;
                case SslCertificateInstallServiceStatus.Unprovisioning:
                    serviceStatus = ServiceStatus.Deactivating;
                    break;
                case SslCertificateInstallServiceStatus.Unprovisioned:
                    serviceStatus = ServiceStatus.Deactivated;
                    break;
                case SslCertificateInstallServiceStatus.ProvisioningError:
                    serviceStatus = ServiceStatus.ActivatingError;
                    break;
                case SslCertificateInstallServiceStatus.UnprovisioningError:
                    serviceStatus = ServiceStatus.DeactivatingError;
                    break;
                default:
                    throw new NotImplementedException("SslCertificateInstallServiceChangeStatus not implemented: " +
                        sslCertificateInstallServiceChangeStatus.Status.ToString());
            }

            using (var dbTransaction = _arubaDeliveryFullDAL.Context.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
            {
                var by = !string.IsNullOrEmpty(sslCertificateInstallServiceChangeStatus.Operator) ?
                    sslCertificateInstallServiceChangeStatus.Operator : UserContext.UserName;

                _arubaDeliveryFullDAL.Context.ChangeSslCertificateInstallServiceStatus(sslCertificateInstallServiceChangeStatus.ServiceID_Install,
                    (int)sslCertificateInstallServiceChangeStatus.Status, DateTime.UtcNow, by,
                    sslCertificateInstallServiceChangeStatus.IdDominio,
                    sslCertificateInstallServiceChangeStatus.IdDominioTerzoLivello,
                    sslCertificateInstallServiceChangeStatus.IdArticolo,
                    sslCertificateInstallServiceChangeStatus.UserIpAddress,
                    sslCertificateInstallServiceChangeStatus.Name,
                    sslCertificateInstallServiceChangeStatus.Surname,
                    sslCertificateInstallServiceChangeStatus.CodiceFiscale,
                    sslCertificateInstallServiceChangeStatus.PartitaIva,
                    sslCertificateInstallServiceChangeStatus.Email);

                _arubaDeliveryFullDAL.Context.ChangeServiceStatus(sslCertificateInstallServiceChangeStatus.ServiceID_Install,
                      (int)serviceStatus, null, sslCertificateInstallServiceChangeStatus.ServiceDeliveryMessage,
                      DateTime.UtcNow, UserContext.UserName);

                dbTransaction.Commit();
            }
        }

        public void SetSslCertificateServicesNotRenew(int serviceID, bool notRenew)
        {
            _arubaDeliveryFullDAL.Context.SetSslCertificateServiceNotRenew(serviceID, notRenew);
        }

        public void AddSslDomainsToRevoke(string domainName, int status, bool expiredService, bool skipEmailNotification, string notes, string userIns)
        {
            // REMARKS _arubaDeliveryFullDAL.Context.AddSslDomainsToRevoke is obsolete
            _arubaDeliveryFullDAL.AddSslDomainsToRevoke(domainName, status, expiredService, skipEmailNotification, notes, userIns);
        }

        public void SetSslCertificateInstallToRevoke()
        {
            var commandTimeout = _arubaDeliveryFullDAL.Context.Database.CommandTimeout;
            _arubaDeliveryFullDAL.Context.Database.CommandTimeout = 300;

            _arubaDeliveryFullDAL.Context.SetSslCertificateInstallToRevoke();
            _arubaDeliveryFullDAL.Context.Database.CommandTimeout = commandTimeout;
        }

        public void SetSslCertificateToRevokeStatus(int ServiceId, int serviceIdUninstalling, int Status)
        {
            _arubaDeliveryFullDAL.Context.SetSslCertificateToRevokeStatus(ServiceId, serviceIdUninstalling, Status);
        }

        public void SetSslCertificateToRevokeError(int ServiceId, string errorMessage)
        {
            _arubaDeliveryFullDAL.Context.SetSslCertificateToRevokeError(ServiceId, errorMessage);
        }

        public void AddExpiredSslDomainsToRevoke(int serviceID, string domainName, int status, bool skipEmailNotification)
        {
            // REMARKS _arubaDeliveryFullDAL.Context.AddExpiredSslDomainsToRevoke is obsolete
            _arubaDeliveryFullDAL.AddExpiredSslDomainsToRevoke(serviceID, domainName, status, skipEmailNotification);
        }
    }
}
