USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceRenewJobOrderId')
    DROP PROCEDURE [dbo].[SetFiberServiceRenewJobOrderId]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceRenewJobOrderId]
(
    @JobId INT,
    @OrderId INT,
    @Result INT OUTPUT
)
AS
BEGIN

    UPDATE FiberServiceRenewJobs
    SET OrderId = @OrderId,
		UpdatedOnUtc = GETUTCDATE()
    WHERE FiberServiceRenewJobId = @JobId

    SET @Result = @@ROWCOUNT

END