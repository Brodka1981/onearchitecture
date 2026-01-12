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

    DECLARE @fibersToRenew TABLE (ServiceId INT, [ExpireDate] DATE, FrequencyDuration INT, PendingRenewOrderId INT)

    INSERT INTO @fibersToRenew
    SELECT
        FiberServices.ServiceId ServiceId,
        CAST(Services.ExpiresOnUtc AS DATE) [ExpireDate],
        FiberServices.Duration AS AutoRenewFrequencyDuration,
        FiberServices.PendingRenewOrderId
    FROM FiberServices
    JOIN Services ON Services.ServiceID = FiberServices.ServiceID
    WHERE Services.ActivatedOnUtc IS NOT NULL
        AND CAST(Services.ExpiresOnUtc AS DATE) <= CAST(GETDATE() AS DATE) -- GETDATE is not a mistake here
        -- column ExpiresOnUtc contains only the day part (without time) which is the exact day on which service expires 
        -- (it's not an UTC time date, so no need to use GETUTCDATE for comparison)
        AND FiberServices.ConnectivityServiceStatusId <> 7 -- Deactivated
    ORDER BY CAST(Services.ExpiresOnUtc AS DATE) DESC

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
        F.PendingRenewOrderId
    FROM FiberServiceRenewJobs J
    JOIN @fibersToRenew F ON F.ServiceId = J.FiberServiceId
	ORDER BY J.FiberServiceRenewJobId

END