USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberYoloProvisioningJobBatchCreated')
    DROP PROCEDURE [dbo].[SetFiberYoloProvisioningJobBatchCreated]
GO

CREATE PROCEDURE [dbo].[SetFiberYoloProvisioningJobBatchCreated]
(
    @JobId INT,
    @BatchCreatedOnUtc DATETIME
)
AS
BEGIN

    UPDATE FiberYoloProvisioningJobs
    SET BatchCreatedOnUtc = @BatchCreatedOnUtc
    WHERE JobId = @JobId

END