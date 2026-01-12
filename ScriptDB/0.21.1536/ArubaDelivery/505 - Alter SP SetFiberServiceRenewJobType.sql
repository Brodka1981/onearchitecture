USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceRenewJobType')
    DROP PROCEDURE [dbo].[SetFiberServiceRenewJobType]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceRenewJobType]
(
    @JobId INT,
    @JobType VARCHAR(100)
)
AS
BEGIN

    UPDATE FiberServiceRenewJobs
    SET JobType = @JobType,
		UpdatedOnUtc = GETUTCDATE()
    WHERE FiberServiceRenewJobId = @JobId

END