USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberXboxGamePassVoucherProcessingState')
    DROP PROCEDURE [dbo].[GetFiberXboxGamePassVoucherProcessingState]
GO

CREATE PROCEDURE [dbo].[GetFiberXboxGamePassVoucherProcessingState]
(
    @VoucherId INT
)
AS
BEGIN

    SELECT
        FiberServiceId AS ServiceId,
        OrderId,
        VoucherStatusId,
        SerialNumber,
        PinCode,
        GeneratedOnUtc,
        RevokedOnUtc,
        IsProcessed,
        IsProcessing,
        ProcessingStatusId,
        ProcessingStartedOnUtc,
        ProcessingJobId,
        IsAborted,
        GenerationTransactionId,
        ReversalTransactionId,
        ProcessingAttempt,
        GenerationAttempt,
        ReversalAttempt,
        ProcessingLockedUntilUtc
    FROM FiberXboxGamePassVouchers
    WHERE VoucherId = @VoucherId

END