USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceEInvoicingOrderQueueItemsToProcess')
    DROP PROCEDURE [dbo].[GetFiberServiceEInvoicingOrderQueueItemsToProcess]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceEInvoicingOrderQueueItemsToProcess]
(
    @ProcessingExpiresOnUtc DATETIME
)
AS
BEGIN

    SET XACT_ABORT ON

    DECLARE @batchStartedOnUtc DATETIME = GETUTCDATE()

    IF EXISTS (SELECT 1 FROM FiberServiceProcessingLocks WHERE LockId = 'EINVOICING_PROCESSING' AND ExpiresOnUtc > @batchStartedOnUtc)
    BEGIN
        RAISERROR('ERR_CONNECTIVITY_EINVOICING_BATCHNOTALLOWED|New eInvoicing order queue batch processing is not allowed yet. Check last batch execution time.', 16, 1)
        RETURN
    END

    DECLARE @processingId INT
    DECLARE @queueItemsToProcess TABLE (QueueItemId INT)

    BEGIN TRANSACTION

    UPDATE FiberServiceProcessingLocks
    SET AcquiredOnUtc = @batchStartedOnUtc,
        ExpiresOnUtc = @ProcessingExpiresOnUtc,
        @processingId = ProcessingId = ProcessingId + 1
    WHERE LockId = 'EINVOICING_PROCESSING'

    UPDATE FiberServiceEInvoicingOrderQueue WITH(READPAST)
    SET ProcessingId = @processingId
    OUTPUT INSERTED.QueueItemId INTO @queueItemsToProcess
    WHERE IsRenew = 0

    COMMIT

    SELECT
        QI.QueueItemId,
        QI.OrderId,
        QI.FiberServiceId,
        QI.InvoicePec,
        QI.SdiCode,
        QI.InvoiceCustomerType,
        QI.UpdatedOnUtc,
        @processingId AS ProcessingId
    FROM FiberServiceEInvoicingOrderQueue QI WITH(READPAST)
    JOIN @queueItemsToProcess QITP ON QITP.QueueItemId = QI.QueueItemId

END
