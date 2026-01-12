USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberXboxGamePassVoucherProcessingJobStarted')
    DROP PROCEDURE [dbo].[SetFiberXboxGamePassVoucherProcessingJobStarted]
GO

CREATE PROCEDURE [dbo].[SetFiberXboxGamePassVoucherProcessingJobStarted]
(
    @JobId INT,
    @VoucherId INT,
    @ProcessingMessageId INT,
    @StartedOnUtc DATETIME, 
    @Result INT OUTPUT
)
AS
BEGIN

    UPDATE FiberXboxGamePassVoucherProcessingJobs
    SET ProcessingMessageId = @ProcessingMessageId,
        StartedOnUtc = @StartedOnUtc
    WHERE ProcessingJobId = @JobId AND VoucherId = @VoucherId AND StartedOnUtc IS NULL

    SET @Result = @@ROWCOUNT

END