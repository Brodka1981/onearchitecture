USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'UpdateFiberXboxGamePassVoucherProcessingState')
    DROP PROCEDURE [dbo].[UpdateFiberXboxGamePassVoucherProcessingState]
GO

CREATE PROCEDURE [dbo].[UpdateFiberXboxGamePassVoucherProcessingState]
(
    @VoucherId INT,
    @ProcessingJobId INT,
    @VoucherStatusId INT,
    @SerialNumber NVARCHAR(100),
    @PinCode NVARCHAR(255),
    @GeneratedOnUtc DATETIME,
    @RevokedOnUtc DATETIME,
    @IsProcessed BIT,
    @IsProcessing BIT,
	@IsAborted BIT,
    @ProcessingStatusId INT,
    @GenerationTransactionId NVARCHAR(40),
    @ReversalTransactionId NVARCHAR(40),
    @ProcessingAttempt INT,
    @GenerationAttempt INT,
    @ReversalAttempt INT,
    @ProcessingLockedUntilUtc DATETIME,
    @Result INT OUTPUT
)
AS
BEGIN

    UPDATE FiberXboxGamePassVouchers
    SET VoucherStatusId = @VoucherStatusId,
        SerialNumber = @SerialNumber,
        PinCode = @PinCode,
        GeneratedOnUtc = @GeneratedOnUtc,
        RevokedOnUtc = @RevokedOnUtc,
        IsProcessed = @IsProcessed,
        IsProcessing = @IsProcessing,
		IsAborted = ISNULL(@IsAborted, IsAborted),
        ProcessingStatusId = @ProcessingStatusId,
        GenerationTransactionId = @GenerationTransactionId,
        ReversalTransactionId = @ReversalTransactionId,
        ProcessingAttempt = @ProcessingAttempt,
        GenerationAttempt = @GenerationAttempt,
        ReversalAttempt = @ReversalAttempt,
        ProcessingLockedUntilUtc = @ProcessingLockedUntilUtc
    WHERE VoucherId = @VoucherId AND ProcessingJobId = @ProcessingJobId

    SET @Result = @@ROWCOUNT

END