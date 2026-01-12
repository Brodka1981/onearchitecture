USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberXboxGamePassVoucherProcessingStarted')
    DROP PROCEDURE [dbo].[SetFiberXboxGamePassVoucherProcessingStarted]
GO

CREATE PROCEDURE [dbo].[SetFiberXboxGamePassVoucherProcessingStarted]
(
    @VoucherId INT, 
    @StartedOnUtc DATETIME,
    @ProcessingJobId INT,
    @ProcessingStatusId INT,
    @VoucherStatusId INT,
    @ProcessingLockedUntilUtc DATETIME,
    @Result INT OUTPUT
)
AS
BEGIN

    UPDATE FiberXboxGamePassVouchers
    SET IsProcessing = 1,
		ProcessingStartedOnUtc = @StartedOnUtc,
        ProcessingJobId = @ProcessingJobId,
        ProcessingStatusId = @ProcessingStatusId,
        VoucherStatusId = @VoucherStatusId,
        ProcessingLockedUntilUtc = @ProcessingLockedUntilUtc
    WHERE VoucherId = @VoucherId AND ProcessingStartedOnUtc IS NULL

    SET @Result = @@ROWCOUNT

END