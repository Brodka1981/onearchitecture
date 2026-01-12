USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberXboxGamePassVoucherProcessingPendingJobs')
    DROP PROCEDURE [dbo].[GetFiberXboxGamePassVoucherProcessingPendingJobs]
GO

CREATE PROCEDURE [dbo].[GetFiberXboxGamePassVoucherProcessingPendingJobs]
AS
BEGIN

    SET XACT_ABORT ON

    DECLARE @vouchersToProcess TABLE (VoucherId INT)
    DECLARE @processingJobs TABLE (VoucherId INT, ProcessingJobId INT)

    INSERT INTO @vouchersToProcess
    SELECT VoucherId
    FROM FiberXboxGamePassVouchers
    WHERE IsProcessing = 1 AND (ProcessingLockedUntilUtc IS NULL OR ProcessingLockedUntilUtc < GETUTCDATE())

    BEGIN TRANSACTION

    UPDATE FiberServiceProcessingLocks
    SET AcquiredOnUtc = GETUTCDATE()
    WHERE LockId = 'XBOXGAMEPASS_PROVISIONING'

    INSERT INTO FiberXboxGamePassVoucherProcessingJobs (VoucherId, CreatedOnUtc)
    OUTPUT INSERTED.VoucherId, INSERTED.ProcessingJobId INTO @processingJobs
    SELECT VoucherId, GETUTCDATE() FROM @vouchersToProcess

    UPDATE V
    SET V.ProcessingJobId = J.ProcessingJobId
    FROM FiberXboxGamePassVouchers V
    JOIN @processingJobs J ON J.VoucherId = V.VoucherId

    COMMIT

    SELECT VoucherId, ProcessingJobId FROM @processingJobs

END