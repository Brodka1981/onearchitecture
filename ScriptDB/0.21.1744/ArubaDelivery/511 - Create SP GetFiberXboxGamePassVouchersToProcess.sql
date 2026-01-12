USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberXboxGamePassVouchersToProcess')
    DROP PROCEDURE [dbo].[GetFiberXboxGamePassVouchersToProcess]
GO

CREATE PROCEDURE [dbo].[GetFiberXboxGamePassVouchersToProcess]
AS
BEGIN

    SELECT
        V.VoucherId,
        V.OrderId,
        V.VoucherStatusId,
        FS.OFResourceId
    FROM FiberXboxGamePassVouchers V
    JOIN FiberXboxGamePassVoucherStatuses VS ON VS.VoucherStatusId = V.VoucherStatusId
    JOIN FiberServices FS ON FS.ServiceId = V.FiberServiceId
    JOIN Services S ON S.ServiceID = FS.ServiceId
    WHERE V.IsProcessed = 0
		AND V.IsAborted = 0
        AND V.ProcessingStatusId IS NULL
		AND VS.[Name] IN ('WaitingForParentService', 'WaitingForPayment', 'Generating')
        AND S.ActivatedOnUtc IS NOT NULL
        AND FS.DeactivationRequestedOnUtc IS NULL

END