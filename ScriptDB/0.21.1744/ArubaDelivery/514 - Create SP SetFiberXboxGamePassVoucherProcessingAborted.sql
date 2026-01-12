USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberXboxGamePassVoucherProcessingAborted')
    DROP PROCEDURE [dbo].[SetFiberXboxGamePassVoucherProcessingAborted]
GO

CREATE PROCEDURE [dbo].[SetFiberXboxGamePassVoucherProcessingAborted]
(
    @VoucherId INT, 
    @AbortedOnUtc DATETIME,
    @ProcessingJobId INT,
    @ProcessingStatusId INT,
    @VoucherStatusId INT, 
    @Result INT OUTPUT
)
AS
BEGIN

    UPDATE FiberXboxGamePassVouchers
    SET IsProcessed = 1,
		IsAborted = 1,
		ProcessingStartedOnUtc = @AbortedOnUtc,
        ProcessingJobId = @ProcessingJobId,
        ProcessingStatusId = @ProcessingStatusId,
        VoucherStatusId = @VoucherStatusId,
		RevokedOnUtc = @AbortedOnUtc
    WHERE VoucherId = @VoucherId AND ProcessingStartedOnUtc IS NULL

    SET @Result = @@ROWCOUNT

END