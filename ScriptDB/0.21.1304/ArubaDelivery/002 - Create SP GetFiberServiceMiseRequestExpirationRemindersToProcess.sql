USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceMiseRequestExpirationRemindersToProcess')
    DROP PROCEDURE [dbo].[GetFiberServiceMiseRequestExpirationRemindersToProcess]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceMiseRequestExpirationRemindersToProcess]
(
    @ReminderCode VARCHAR(255),
    @RequestedFromDate DATETIME,
    @RequestedToDate DATETIME
)
AS
BEGIN

    SELECT 
        FS.ServiceId,
        S.OrderID AS OrderId
    FROM FiberServices FS
    JOIN [Services] S ON S.ServiceID = FS.ServiceId
    JOIN FiberServiceTypes FST ON FST.Id = FS.FiberServiceType
    LEFT JOIN FiberServiceReminders FSR ON FSR.FiberServiceId = FS.ServiceId AND FSR.ReminderCode = @ReminderCode
    WHERE FST.IsMise = 1
        AND FS.MiseVoucherRequestDate IS NOT NULL
		AND CAST(FS.MiseVoucherRequestDate AS DATE) >= CAST(@RequestedFromDate AS DATE) AND CAST(FS.MiseVoucherRequestDate AS DATE) <= CAST(@RequestedToDate AS DATE)
        AND S.ActivatedOnUtc IS NULL
        AND (FSR.ReminderCode IS NULL OR (FSR.ReminderContext <> CONVERT(VARCHAR, FS.MiseVoucherRequestDate, 23) AND FSR.IsProcessingAborted IS NULL))

END