USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberService')
    DROP PROCEDURE [dbo].[GetFiberService]
GO

CREATE PROCEDURE [dbo].[GetFiberService]
    @ServiceId INT
AS
BEGIN

    SET NOCOUNT ON

    SELECT
        S.ServiceID,
        S.CompanyID,
        S.CustomerID,
        S.ProvisioningTypeID,
        FS.ActivationRequestedOnUtc,
        FS.ActivationOrderConfirmedOnUtc,
        S.ActivatedOnUtc,
        S.ExpiresOnUtc,
        FS.DeactivationRequestedOnUtc,
        S.DeactivatedOnUtc,
        S.ClassOfServiceID,
        S.Quantity,
        S.ServiceStatusID,
        S.OrderID,
        S.SuspendedOnUtc,
        S.LoginID,
        S.[Login],
        S.CreatedOnUtc,
        ClOS.[Description] AS ClassOfServiceName,
        FS.FiberServiceType AS FiberServiceTypeId,
        FSTypes.Code AS FiberServiceTypeCode,
        FSTypes.[Description] AS FiberServiceTypeDescription,
        FSTypes.IsMise,
        FS.ConnectivityServiceStatusId,
        FS.Duration,
        FS.ContactFirstName,
        FS.ContactLastName,
        FS.ContactPhoneNumber,
        FS.ContactPhoneCountryCode,
        FS.ActivationBuildingId,
        FS.ActivationEgonAddressNumberId,
        FS.ActivationCity,
        FS.ActivationAddress,
        FS.ActivationAddressNumber,
        FS.ActivationZipCode,
        FS.ActivationIstatCode,
        FS.ActivationProvinceCode,
        FS.ActivationAppointmentDate,
        FS.MigrationCode,
        FS.CosCode,
        FS.AutoRenewFrequency,
        S.OrderID FirstOrderId,
        S.CreatedOnUtc FirstOrderDate,
        NULL AS LastOrderId,
        FSBR.OrderVatRateCode,
        FSDacStatuses.IsConfirmed AS IsActivationAppointmentDateConfirmed,
        FS.FiberServiceActivationAppointmentStatusId,
        FS.OFResourceId,
        FS.OFServiceId,
        FS.FWe2eId,
        FS.OFRouterId,
        FSProfile.OFProfile,
        FSProfile.RadiusProfile,
        FS.ProfileId,
        FS.Pop,
        FS.Kit,
        FS.Uvlan,
        FS.Svlan,
        FS.Cvlan,
        FS.RadiusUserId,
        FS.FiberServiceActivationTypeId,
        FSSupport.Code AS SupportTypeCode,
        FSSupport.OFServiceName AS SupportOFServiceName,
        FSRouter.Code AS RouterTypeCode,
        FSRouter.OFDeviceType AS RouterOFDeviceType,
        FSActivationBilling.Code AS ActivationBillingTypeCode,
        FSActivationBilling.MainProductCode AS ActivationMainProductCode,
        FSActivationBilling.ExtraProductCode AS ActivationExtraProductCode,
        FSRouterDR.FiberServiceAdditionalDeliveryStatusId AS RouterDeliveryStatusId,
        FSSupportDR.FiberServiceAdditionalDeliveryStatusId AS SupportDeliveryStatusId,
        FSCustomInstallationDR.FiberServiceAdditionalDeliveryStatusId AS CustomInstallationDeliveryStatusId,
        FS.RouterDeliveryResultId,
        FS.SupportDeliveryResultId,
        FS.CustomInstallationDeliveryResultId,
        FS.CustomInstallationOrderId,
        FS.PostDeliveryCheckOnUtc,
        FS.IsPostDeliveryCheckPerformed,
        FS.IsAutoSuspensionEnabled,
        FS.IsAutoDeactivationEnabled,
        FS.AutoSuspensionRequested,
        FS.AutoDeactivationRequested,
        FS.IsDeactivationPending,
        FS.PendingRenewOrderId,
        FS.ActivationWorkOrderId,
        FS.FirstOrderAdditionalInfoId,
        FS.ServiceCustomerDocumentId,
        FS.MigratedOutOnUtc,
        FS.ActivatingMigrationId,
        FS.DeactivatingMigrationId,
        FS.AreaCode,
        FS.StaticIpv4AdditionalServiceId,
        FS.StaticIpv6AdditionalServiceId,
        FSIpv4AS.ServiceStatusId AS StaticIpv4ServiceStatusId,
        FSIpv6AS.ServiceStatusId AS StaticIpv6ServiceStatusId,
        FS.VoiceAdditionalServiceId,
        FSV.FiberServiceVoiceActivationTypeId,
        FSVoiceAS.ServiceStatusId AS VoiceServiceStatusId,
        FS.PriceListCode,
        FSTypes.EnableStopGo,
        FS.FiberServiceConnectionTypeId AS ConnectionTypeId,
        FSCT.Code AS ConnectionTypeCode,
        FS.FiberServiceConnectionTypeVariantId AS ConnectionTypeVariantId,
        FSCTV.Code AS ConnectionTypeVariantCode,
        FSCT.FiberServiceProviderId AS ProviderId,
        FSProvider.Code AS ProviderCode,
        FSCT.FiberServiceTechnologyId AS TechnologyId,
        FSTech.Code AS TechnologyCode,
        FSTypes.VoiceIncluded,
        FSTypes.IsStaticIpv4Included,
        FS.FiberServiceOrderCustomerTypeId,
        FSV.FiberServiceVoiceProvisioningStatusId AS VoiceProvisioningStatusId,
        FS.ContractEndDate AS ContractRenewDate,
        FS.SuspensionReasonId,
        FS.DeactivationReasonId
    FROM FiberServices FS
    JOIN [Services] S ON S.ServiceID = FS.ServiceId
    JOIN FiberServiceConnectionTypes FSCT ON FSCT.FiberServiceConnectionTypeId = FS.FiberServiceConnectionTypeId
    LEFT JOIN FiberServiceConnectionTypeVariants FSCTV ON FSCTV.FiberServiceConnectionTypeVariantId = FS.FiberServiceConnectionTypeVariantId
    JOIN FiberServiceProviders FSProvider ON FSProvider.FiberServiceProviderId = FSCT.FiberServiceProviderId
    JOIN FiberServiceTechnologies FSTech ON FSTech.FiberServiceTechnologyId = FSCT.FiberServiceTechnologyId
    LEFT JOIN FiberServiceProfiles FSProfile ON FSProfile.FiberServiceProfileId = FS.ProfileId
    JOIN FiberServiceTypes FSTypes ON FSTypes.Id = FS.FiberServiceType
    JOIN ClassesOfService ClOS ON ClOS.ClassOfServiceID = S.ClassOfServiceID
    JOIN FiberServiceActivationAppointmentStatuses FSDacStatuses ON FSDacStatuses.FiberServiceActivationAppointmentStatusId = FS.FiberServiceActivationAppointmentStatusId
    JOIN FiberServiceBillingRates FSBR ON FSBR.RateId = FS.BillingRateId
    LEFT JOIN FiberServiceSupportTypes FSSupport ON FSSupport.FiberServiceSupportTypeId = FS.SupportTypeId
    LEFT JOIN FiberServiceRouterTypes FSRouter ON FSRouter.FiberServiceRouterTypeId = FS.RouterTypeId
    LEFT JOIN FiberServiceActivationBillingTypes FSActivationBilling ON FSActivationBilling.FiberServiceActivationBillingTypeId = FS.ActivationBillingTypeId
    LEFT JOIN FiberServiceAdditionalDeliveryResults FSRouterDR ON FSRouterDR.FiberServiceAdditionalDeliveryResultId = FS.RouterDeliveryResultId
    LEFT JOIN FiberServiceAdditionalDeliveryResults FSSupportDR ON FSSupportDR.FiberServiceAdditionalDeliveryResultId = FS.SupportDeliveryResultId
    LEFT JOIN FiberServiceAdditionalDeliveryResults FSCustomInstallationDR ON FSCustomInstallationDR.FiberServiceAdditionalDeliveryResultId = FS.CustomInstallationDeliveryResultId
    LEFT JOIN FiberServiceAdditionalServices FSIpv4AS ON FSIpv4AS.FiberServiceAdditionalServiceId = FS.StaticIpv4AdditionalServiceId
    LEFT JOIN FiberServiceAdditionalServices FSIpv6AS ON FSIpv6AS.FiberServiceAdditionalServiceId = FS.StaticIpv6AdditionalServiceId
    LEFT JOIN FiberServiceAdditionalServices FSVoiceAS ON FSVoiceAS.FiberServiceAdditionalServiceId = FS.VoiceAdditionalServiceId
    LEFT JOIN FiberServiceVoices FSV ON FSV.FiberServiceAdditionalServiceId = FS.VoiceAdditionalServiceId
    WHERE S.ServiceID = @ServiceId

END
