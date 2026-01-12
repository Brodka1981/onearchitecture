USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceParentalControlSettingHistory')
    DROP PROCEDURE [dbo].[GetFiberServiceParentalControlSettingHistory]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceParentalControlSettingHistory]
(
    @ServiceId INT,
    @SettingIdLowerThan INT,
    @ResultsLimit INT
)
AS
BEGIN

    SELECT
        PCS.ParentalControlSettingId AS SettingId,
        PCDS.[Name] AS DnsServerName,
        PCDM.ParentalControlFilterId,
        PCS.RequestedBy,
        PCS.RequestedOnUtc,
        PCS.IsProcessed,
        PCS.ProcessingDetails,
        PCS.RadiusRequest,
        PCS.RadiusResponse
    FROM FiberServiceParentalControlSettings PCS
    LEFT JOIN FiberServiceParentalControlDnsServers PCDS ON PCDS.ParentalControlDnsServerId = PCS.ParentalControlDnsServerId
    LEFT JOIN FiberServiceParentalControlDnsMappings PCDM ON PCDM.ParentalControlDnsServerId = PCS.ParentalControlDnsServerId
	WHERE PCS.ParentalControlSettingId IN 
	(
		SELECT TOP (@ResultsLimit) ParentalControlSettingId
		FROM FiberServiceParentalControlSettings
		WHERE FiberServiceId = @ServiceId
			AND (@SettingIdLowerThan IS NULL OR ParentalControlSettingId < @SettingIdLowerThan)
		ORDER BY ParentalControlSettingId DESC
	)
    ORDER BY PCS.ParentalControlSettingId DESC

END