USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceRenewJobs')
    DROP PROCEDURE [dbo].[GetFiberServiceRenewJobs]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceRenewJobs]
(
    @BatchWorkflowMessageId INT,
    @BatchExpiresOnUtc DATETIME
)
AS
BEGIN

    SET XACT_ABORT ON

    DECLARE @batchStartedOnUtc DATETIME = GETUTCDATE()

    IF EXISTS (SELECT 1 FROM FiberServiceProcessingLocks WHERE LockId = 'BATCH_RENEW' AND ExpiresOnUtc > @batchStartedOnUtc)
    BEGIN
        RAISERROR('ERR_CONNECTIVITY_AUTORENEW_BATCHEXECUTIONNOTALLOWED|New renew batch execution is not allowed yet. Check last renew batch execution time.', 16, 1)
        RETURN
    END

    DECLARE @fibersToRenew TABLE (ServiceId INT, [ExpireDate] DATE, FrequencyDuration INT, PendingRenewOrderId INT, OrderCustomerTypeId INT)
    DECLARE @eInvoicingToRetry TABLE (ServiceId INT, [ExpireDate] DATE, FrequencyDuration INT, PendingRenewOrderId INT, OrderCustomerTypeId INT, EInvoicingOrderQueueItemId INT)

    INSERT INTO @fibersToRenew
    SELECT
        FS.ServiceId,
        CAST(S.ExpiresOnUtc AS DATE),
        FS.Duration,
        FS.PendingRenewOrderId,
        FS.FiberServiceOrderCustomerTypeId
    FROM FiberServices FS
    JOIN [Services] S ON S.ServiceID = FS.ServiceID
    WHERE S.ActivatedOnUtc IS NOT NULL
        AND CAST(S.ExpiresOnUtc AS DATE) <= CAST(GETDATE() AS DATE) -- GETDATE is not a mistake here
        -- column ExpiresOnUtc contains only the day part (without time) which is the exact day on which service expires
        -- (it's not an UTC time date, so no need to use GETUTCDATE for comparison)
        AND FS.ConnectivityServiceStatusId <> 7 -- Deactivated
    ORDER BY CAST(S.ExpiresOnUtc AS DATE) DESC

    INSERT INTO @eInvoicingToRetry
    SELECT
        EOQ.FiberServiceId,
        CAST(S.ExpiresOnUtc AS DATE),
        FS.Duration,
        EOQ.OrderId,
        FS.FiberServiceOrderCustomerTypeId,
        EOQ.QueueItemId
    FROM FiberServiceEInvoicingOrderQueue EOQ WITH(READPAST)
    JOIN FiberServices FS ON FS.ServiceID = EOQ.FiberServiceId
    JOIN [Services] S ON S.ServiceID = FS.ServiceID
    WHERE EOQ.IsRenew = 1

    DECLARE @canRun BIT = 0

    BEGIN TRANSACTION

    UPDATE FiberServiceProcessingLocks
    SET AcquiredOnUtc = @batchStartedOnUtc,
        ExpiresOnUtc = @BatchExpiresOnUtc
    WHERE LockId = 'BATCH_RENEW' AND (ExpiresOnUtc IS NULL OR ExpiresOnUtc <= @batchStartedOnUtc)

    IF @@ROWCOUNT > 0
    BEGIN

        SET @canRun = 1

        INSERT INTO FiberServiceRenewJobsFailed (FiberServiceRenewJobId, FiberServiceId, BatchWorkflowMessageId, BatchStartedOnUtc, BatchExpiresOnUtc, JobType, JobWorkflowMessageId, JobStartedOnUtc, OrderId, IsSuccess, JobEnqueuedMessageId, BatchProcessingDetails, UpdatedOnUtc)
        SELECT FiberServiceRenewJobId, FiberServiceId, BatchWorkflowMessageId, BatchStartedOnUtc, BatchExpiresOnUtc, JobType, JobWorkflowMessageId, JobStartedOnUtc, OrderId, IsSuccess, JobEnqueuedMessageId, BatchProcessingDetails, UpdatedOnUtc
        FROM FiberServiceRenewJobs WITH(NOLOCK)
        WHERE JobType IS NULL OR BatchProcessingDetails IS NOT NULL OR JobType NOT IN ('IDLE_WAITING_FOR_PAYMENT', 'IDLE_WAITING_FOR_PROVISIONING') AND (JobEnqueuedMessageId IS NULL OR JobWorkflowMessageId IS NULL OR IsSuccess IS NULL OR IsSuccess = 0)

        DELETE FROM FiberServiceRenewJobs

        INSERT INTO FiberServiceRenewJobs (FiberServiceId, BatchWorkflowMessageId, BatchStartedOnUtc, BatchExpiresOnUtc)
        SELECT ServiceId, @BatchWorkflowMessageId, @batchStartedOnUtc, @BatchExpiresOnUtc FROM @fibersToRenew

        INSERT INTO FiberServiceRenewJobs (FiberServiceId, BatchWorkflowMessageId, BatchStartedOnUtc, BatchExpiresOnUtc, EInvoicingOrderQueueItemId)
        SELECT ServiceId, @BatchWorkflowMessageId, @batchStartedOnUtc, @BatchExpiresOnUtc, EInvoicingOrderQueueItemId FROM @eInvoicingToRetry

    END

    COMMIT

    IF @canRun = 0
    BEGIN
        RAISERROR('ERR_CONNECTIVITY_AUTORENEW_BATCHEXECUTIONNOTALLOWED|New renew batch execution is not allowed yet. Check last renew batch execution time.', 16, 1)
        RETURN
    END

    SELECT
        J.FiberServiceRenewJobId,
        F.ServiceId,
        F.[ExpireDate],
        F.FrequencyDuration,
        F.PendingRenewOrderId,
        F.OrderCustomerTypeId,
        J.EInvoicingOrderQueueItemId
    FROM FiberServiceRenewJobs J
    JOIN @fibersToRenew F ON F.ServiceId = J.FiberServiceId
    WHERE J.EInvoicingOrderQueueItemId IS NULL

    UNION ALL

    SELECT
        J.FiberServiceRenewJobId,
        F.ServiceId,
        F.[ExpireDate],
        F.FrequencyDuration,
        F.PendingRenewOrderId,
        F.OrderCustomerTypeId,
        J.EInvoicingOrderQueueItemId
    FROM FiberServiceRenewJobs J
    JOIN @eInvoicingToRetry F ON F.ServiceId = J.FiberServiceId AND F.EInvoicingOrderQueueItemId = J.EInvoicingOrderQueueItemId

    ORDER BY J.FiberServiceRenewJobId

END
