USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberXboxGamePassVoucherProcessingJobEnqueueResult')
    DROP PROCEDURE [dbo].[SetFiberXboxGamePassVoucherProcessingJobEnqueueResult]
GO

CREATE PROCEDURE [dbo].[SetFiberXboxGamePassVoucherProcessingJobEnqueueResult]
(
    @JobId INT,
    @MessageId INT,
    @ErrorLog NVARCHAR(MAX)
)
AS
BEGIN

    UPDATE FiberXboxGamePassVoucherProcessingJobs
    SET EnqueuedMessageId = @MessageId,
        ErrorLog = @ErrorLog
    WHERE ProcessingJobId = @JobId 

END