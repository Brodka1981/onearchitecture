USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceRenewJobStarted')
    DROP PROCEDURE [dbo].[SetFiberServiceRenewJobStarted]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceRenewJobStarted]
(
    @JobId INT,
    @JobWorkflowMessageId INT,
    @StartedOnUtc DATETIME,
    @Result INT OUTPUT
)
AS
BEGIN

    UPDATE FiberServiceRenewJobs
    SET JobWorkflowMessageId = @JobWorkflowMessageId,
        JobStartedOnUtc = @StartedOnUtc,
        IsSuccess = 0,
		UpdatedOnUtc = GETUTCDATE()
    WHERE FiberServiceRenewJobId = @JobId AND JobStartedOnUtc IS NULL AND BatchExpiresOnUtc > @StartedOnUtc

    SET @Result = @@ROWCOUNT

END