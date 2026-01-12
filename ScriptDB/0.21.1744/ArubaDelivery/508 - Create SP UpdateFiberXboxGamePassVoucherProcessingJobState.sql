USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'UpdateFiberXboxGamePassVoucherProcessingJobState')
    DROP PROCEDURE [dbo].[UpdateFiberXboxGamePassVoucherProcessingJobState]
GO

CREATE PROCEDURE [dbo].[UpdateFiberXboxGamePassVoucherProcessingJobState]
(
    @JobId INT,
    @ProcessingMessageId INT,
    @StartedOnUtc DATETIME,
    @FinishedOnUtc DATETIME,
    @UpdatedOnUtc DATETIME,
    @ProcessingAttempt INT,
    @InitialProcessingStatusId INT,
    @ResultProcessingStatusId INT,
    @GenerationTransactionId NVARCHAR(40),
    @GenerationAttempt INT,
    @ReversalTransactionId NVARCHAR(40),
    @ReversalAttempt INT,
    @IsStale BIT,
    @IsCompleted BIT,
    @ApiCommLog NVARCHAR(MAX),
    @ErrorLog NVARCHAR(MAX)
)
AS
BEGIN

    UPDATE FiberXboxGamePassVoucherProcessingJobs
    SET ProcessingMessageId = @ProcessingMessageId,
        StartedOnUtc = @StartedOnUtc,
        FinishedOnUtc = @FinishedOnUtc,
        UpdatedOnUtc = @UpdatedOnUtc,
        ProcessingAttempt = @ProcessingAttempt,
        InitialProcessingStatusId = @InitialProcessingStatusId,
        ResultProcessingStatusId = @ResultProcessingStatusId,
        GenerationTransactionId = @GenerationTransactionId,
        GenerationAttempt = @GenerationAttempt,
        ReversalTransactionId = @ReversalTransactionId,
        ReversalAttempt = @ReversalAttempt,
        IsStale = @IsStale,
        IsCompleted = @IsCompleted,
        ApiCommLog = @ApiCommLog,
        ErrorLog = @ErrorLog
    WHERE ProcessingJobId = @JobId

END