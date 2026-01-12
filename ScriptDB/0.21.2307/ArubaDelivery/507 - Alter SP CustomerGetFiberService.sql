USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CustomerGetFiberService')
    DROP PROCEDURE [dbo].[CustomerGetFiberService]
GO

CREATE PROCEDURE [dbo].[CustomerGetFiberService]
(
    @ServiceId INT
)
AS
BEGIN

    SELECT
        S.ServiceID as ServiceId,
        S.LoginID as LoginId,
        FS.ConnectivityServiceStatusId as ServiceStatusId,
        S.ActivatedOnUtc,
        S.ExpiresOnUtc,
        FS.FiberServiceType AS FiberServiceTypeId,
        FST.Code,
        FST.IsMise,
        FST.IsStaticIpv4Included,
        FS.IsCgnatEnabled,
        FS.BillingRateId,
        FS.ActivationCity as City,
        FS.ActivationAddress as Address,
        FS.ActivationAddressNumber as AddressNumber,
        FS.ActivationZipCode as ZipCode,
        FS.ActivationProvinceCode as ProvinceCode,
        FS.ContactFirstName as FirstName,
        FS.ContactLastName as LastName,
        FS.ContactPhoneNumber as PhoneNumber,
        FS.ContactPhoneCountryCode as PhoneCountryCode,
        FS.ActivationAppointmentDate as ActivationAppointmentDate,
        FSDacStatuses.IsConfirmed AS IsActivationAppointmentDateConfirmed,
        FS.AutoRenewFrequency,
        FS.Duration,
        FS.OFResourceId as IdentificationCode,
        FS.DeactivationRequestedOnUtc,
        FS.FiberServiceActivationAppointmentStatusId,
        FS.FiberServiceActivationTypeId,
        FSRouter.Code AS RouterTypeCode,
        FSRouter.OFDeviceType AS ProviderDeviceCode,
        FS.AreaCode,
        FSAS_Ipv4.ServiceStatusId AS StaticIpv4ServiceStatusId,
        FSAS_Ipv6.ServiceStatusId AS StaticIpv6ServiceStatusId,
        FSCT.FiberServiceConnectionTypeId AS ConnectionTypeId,
        FSCT.Code AS ConnectionTypeCode,
        FSProvider.FiberServiceProviderId AS ProviderId,
        FSProvider.Code AS ProviderCode,
        FSCT.FiberServiceTechnologyId AS TechnologyId,
        FSTech.Code AS TechnologyCode,
        FS.MigrationCode,
        FS.ReferralCode,
        SCD.ServiceCustomerDocumentMISEStatusId AS DocumentMISEStatus,
        SCD.ServiceCustomerDocumentStatusId AS DocumentStatus,
        FSProfile.MaxDownloadMbps,
        FSProfile.MaxUploadMbps
    FROM FiberServices FS 
        INNER JOIN FiberServiceTypes FST ON FS.FiberServiceType = FST.Id
        INNER JOIN Services S ON S.ServiceID = FS.ServiceId
        INNER JOIN FiberServiceActivationAppointmentStatuses FSDacStatuses ON FSDacStatuses.FiberServiceActivationAppointmentStatusId = FS.FiberServiceActivationAppointmentStatusId
        INNER JOIN FiberServiceConnectionTypes FSCT ON FSCT.FiberServiceConnectionTypeId = FS.FiberServiceConnectionTypeId
        INNER JOIN FiberServiceProviders FSProvider ON FSProvider.FiberServiceProviderId = FSCT.FiberServiceProviderId
        INNER JOIN FiberServiceTechnologies FSTech ON FSTech.FiberServiceTechnologyId = FSCT.FiberServiceTechnologyId
        LEFT JOIN FiberServiceProfiles FSProfile ON FSProfile.FiberServiceProfileId = FS.ProfileId
        LEFT JOIN FiberServiceRouterTypes FSRouter ON FSRouter.FiberServiceRouterTypeId = FS.RouterTypeId
        LEFT JOIN FiberServiceAdditionalServices FSAS_Ipv4 ON FSAS_Ipv4.FiberServiceAdditionalServiceId = FS.StaticIpv4AdditionalServiceId
        LEFT JOIN FiberServiceAdditionalServices FSAS_Ipv6 ON FSAS_Ipv6.FiberServiceAdditionalServiceId = FS.StaticIpv6AdditionalServiceId
        LEFT JOIN ServiceCustomerDocuments SCD ON SCD.ServiceCustomerDocumentId = FS.ServiceCustomerDocumentId
        WHERE S.ServiceID = @ServiceId
            AND FSCT.Code != 'OF_PACPAL'
            AND (FS.ConnectivityServiceStatusId != 3 OR EXISTS
                (SELECT 1
                FROM FiberServiceWorkOrders FSWO 
                WHERE FSWO.FiberServiceId = FS.ServiceId AND FiberServiceWorkOrderTypeId = 1))
 
END
