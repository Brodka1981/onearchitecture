USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'AddFiberYoloProvisioningJob')
    DROP PROCEDURE [dbo].[AddFiberYoloProvisioningJob]
GO

CREATE PROCEDURE [dbo].[AddFiberYoloProvisioningJob]
(
    @ProcessingDate DATETIME,
    @LastExecutedOnUtc DATETIME,
    @JobId INT OUTPUT
)
AS
BEGIN

    INSERT INTO FiberYoloProvisioningJobs(ProcessingDate, LastExecutedOnUtc)
    VALUES (CAST(@ProcessingDate AS DATE), @LastExecutedOnUtc)

    SELECT @JobId = SCOPE_IDENTITY();

END