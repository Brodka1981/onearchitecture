USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceParentalControlSettingProcessingData')
    DROP PROCEDURE [dbo].[GetFiberServiceParentalControlSettingProcessingData]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceParentalControlSettingProcessingData]
(
    @ParentalControlSettingId INT,
    @ProcessingId VARCHAR(255)
)
AS
BEGIN

    SELECT
        FS.OFServiceId AS RadiusUserName,
        FS.ConnectivityServiceStatusId,
        DS.ParentalControlDnsServerId,
        DS.PrimaryIpv4Address,
        DS.SecondaryIpv4Address,
        DS.PrimaryIpv6Address,
        DS.SecondaryIpv6Address
    FROM FiberServiceParentalControlSettings S
    JOIN FiberServices FS ON FS.ServiceId = S.FiberServiceId
    LEFT JOIN FiberServiceParentalControlDnsServers DS ON DS.ParentalControlDnsServerId = S.ParentalControlDnsServerId
    WHERE S.ParentalControlSettingId = @ParentalControlSettingId 
        AND (@ProcessingId IS NULL AND ProcessingId IS NULL OR ProcessingId = @ProcessingId) 
        AND S.IsProcessed = 0

END