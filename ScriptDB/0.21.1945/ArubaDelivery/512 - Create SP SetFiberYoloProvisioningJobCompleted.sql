USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberYoloProvisioningJobCompleted')
    DROP PROCEDURE [dbo].[SetFiberYoloProvisioningJobCompleted]
GO

CREATE PROCEDURE [dbo].[SetFiberYoloProvisioningJobCompleted]
(
    @JobId INT,
    @CompletedOnUtc DATETIME
)
AS
BEGIN

    UPDATE FiberYoloProvisioningJobs
    SET LastCompletedOnUtc = @CompletedOnUtc
    WHERE JobId = @JobId

END