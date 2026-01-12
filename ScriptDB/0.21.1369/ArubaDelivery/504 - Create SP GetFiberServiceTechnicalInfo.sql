USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceTechnicalInfo')
    DROP PROCEDURE [dbo].[GetFiberServiceTechnicalInfo]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceTechnicalInfo]
(
    @ServiceId INT
)
AS
BEGIN

    SELECT
        FSCT.FiberServiceTechnologyId AS TechnologyId,
        FSCT.FiberServiceProviderId AS ProviderId,
        FS.FiberServiceConnectionTypeId AS ConnectionTypeId,
        FSP.OFProfile AS ProviderBandwidthCode,
        FSP.RadiusProfile AS RadiusProfileCode,
        FS.ProfileId AS ProvisioningProfileId,
        FS.Pop,
        FS.Kit,
        FS.Uvlan,
        FS.Svlan,
        FS.Cvlan,
        FS.RadiusUserId,
        FSRT.OFDeviceType AS ProviderDeviceCode,
        FSCT.ProviderProvisioningCode AS ProviderConnectionTypeCode,
        FSP.ProviderInterfaceCode,
        FSP.MaxDownloadMbps,
        FSP.MaxUploadMbps 
    FROM FiberServices FS
    JOIN FiberServiceConnectionTypes FSCT ON FSCT.FiberServiceConnectionTypeId = FS.FiberServiceConnectionTypeId
    LEFT JOIN FiberServiceProfiles FSP ON FSP.FiberServiceProfileId = FS.ProfileId
    LEFT JOIN FiberServiceRouterTypes FSRT ON FSRT.FiberServiceRouterTypeId = FS.RouterTypeId
    WHERE FS.ServiceId = @ServiceId
 
END