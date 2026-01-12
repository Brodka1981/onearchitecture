USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberYoloProvisioningRequestsPendingNotification')
    DROP PROCEDURE [dbo].[GetFiberYoloProvisioningRequestsPendingNotification]
GO

CREATE PROCEDURE [dbo].[GetFiberYoloProvisioningRequestsPendingNotification]
AS
BEGIN

    SELECT
        YPR.RequestId,
        YPR.ActionTypeId AS RequestActionTypeId,
        FSAS.FiberServiceId,
        FSAST.FiberServiceAdditionalServiceTypeId AS AdditionalServiceTypeId,
        FSAST.[Description] AS AdditionalServiceTypeDescription,
        FS.OFResourceId,
        YPR.ServiceNumber,
        YPR.ResultReason
    FROM FiberYoloProvisioningRequests YPR
    JOIN FiberServiceAdditionalServices FSAS ON FSAS.FiberServiceAdditionalServiceId = YPR.AdditionalServiceId
    JOIN FiberServiceAdditionalServiceTypes FSAST ON FSAST.FiberServiceAdditionalServiceTypeId = FSAS.AdditionalServiceTypeId
    JOIN FiberServices FS ON FS.ServiceId = FSAS.FiberServiceId
    WHERE YPR.ResultSuccess = 0 AND YPR.ResultNotifiedOnUtc IS NULL

END