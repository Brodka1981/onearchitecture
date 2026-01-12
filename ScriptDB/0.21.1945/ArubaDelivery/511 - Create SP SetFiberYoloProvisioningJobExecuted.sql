USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberYoloProvisioningJobExecuted')
    DROP PROCEDURE [dbo].[SetFiberYoloProvisioningJobExecuted]
GO

CREATE PROCEDURE [dbo].[SetFiberYoloProvisioningJobExecuted]
(
    @JobId INT,
    @ExecutedOnUtc DATETIME
)
AS
BEGIN

    UPDATE FiberYoloProvisioningJobs
    SET LastExecutedOnUtc = @ExecutedOnUtc
    WHERE JobId = @JobId

END