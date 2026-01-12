USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberYoloProvisioningJob')
    DROP PROCEDURE [dbo].[GetFiberYoloProvisioningJob]
GO

CREATE PROCEDURE [dbo].[GetFiberYoloProvisioningJob]
(
    @ProcessingDate DATETIME
)
AS
BEGIN

    SELECT
        JobId,
        BatchCreatedOnUtc
    FROM FiberYoloProvisioningJobs
    WHERE ProcessingDate = CAST(@ProcessingDate AS DATE)

END