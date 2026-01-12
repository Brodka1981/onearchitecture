USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceRenewJobSuccess')
    DROP PROCEDURE [dbo].[SetFiberServiceRenewJobSuccess]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceRenewJobSuccess]
(
    @JobId INT,
    @IsSuccess BIT
)
AS
BEGIN

    UPDATE FiberServiceRenewJobs
    SET IsSuccess = @IsSuccess,
		UpdatedOnUtc = GETUTCDATE()
    WHERE FiberServiceRenewJobId = @JobId

END