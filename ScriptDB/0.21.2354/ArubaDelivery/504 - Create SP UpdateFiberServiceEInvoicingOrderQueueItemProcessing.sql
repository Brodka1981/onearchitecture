USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'UpdateFiberServiceEInvoicingOrderQueueItemProcessing')
    DROP PROCEDURE [dbo].[UpdateFiberServiceEInvoicingOrderQueueItemProcessing]
GO

CREATE PROCEDURE [dbo].[UpdateFiberServiceEInvoicingOrderQueueItemProcessing]
(
    @QueueItemId INT,
    @ProcessingId INT,
    @ProcessingDetails NVARCHAR(MAX) = NULL,
    @Result INT OUTPUT
)
AS
BEGIN

    UPDATE FiberServiceEInvoicingOrderQueue
    SET ProcessingDetails = @ProcessingDetails,
        UpdatedOnUtc = GETUTCDATE()
    WHERE QueueItemId = @QueueItemId
        AND (@ProcessingId IS NULL AND ProcessingId IS NULL OR ProcessingId = @ProcessingId)

    SET @Result = @@ROWCOUNT

END
