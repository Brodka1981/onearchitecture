USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceParentalControlSetting')
    DROP PROCEDURE [dbo].[GetFiberServiceParentalControlSetting]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceParentalControlSetting]
(
    @ServiceId INT
)
AS
BEGIN

    SELECT
        FS.ServiceId,
        PCS.ParentalControlSettingId,
        PCS.ParentalControlStatusId,
        PCS.ParentalControlDnsServerId,
        PCDM.ParentalControlFilterId
    FROM FiberServices FS
    LEFT JOIN FiberServiceParentalControlSettings PCS ON PCS.ParentalControlSettingId = FS.ParentalControlSettingId
    LEFT JOIN FiberServiceParentalControlDnsMappings PCDM ON PCDM.ParentalControlDnsServerId = PCS.ParentalControlDnsServerId
    WHERE FS.ServiceId = @ServiceId

END