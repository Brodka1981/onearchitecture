USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServicePendingRenewOrderId')
    DROP PROCEDURE [dbo].[SetFiberServicePendingRenewOrderId]
GO

CREATE PROCEDURE [dbo].[SetFiberServicePendingRenewOrderId]
(
    @ServiceId INT,
	@OrderId INT
)
AS
BEGIN

    UPDATE FiberServices
	SET PendingRenewOrderId = @OrderId
	WHERE ServiceId = @ServiceId

END