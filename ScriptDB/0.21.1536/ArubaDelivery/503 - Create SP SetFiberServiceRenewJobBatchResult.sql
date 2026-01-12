USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceRenewJobBatchResult')
    DROP PROCEDURE [dbo].[SetFiberServiceRenewJobBatchResult]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceRenewJobBatchResult]
(
    @JobId INT,
    @ProcessingDetails NVARCHAR(MAX) = NULL,
    @JobEnqueuedMessageId INT = NULL
)
AS
BEGIN

    UPDATE FiberServiceRenewJobs
    SET BatchProcessingDetails = @ProcessingDetails,
        JobEnqueuedMessageId = @JobEnqueuedMessageId,
		UpdatedOnUtc = GETUTCDATE()
    WHERE FiberServiceRenewJobId = @JobId

END