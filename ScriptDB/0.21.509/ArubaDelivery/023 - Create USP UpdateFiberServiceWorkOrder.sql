USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'UpdateFiberServiceWorkOrder')
	DROP PROCEDURE [dbo].[UpdateFiberServiceWorkOrder]
GO

CREATE PROCEDURE [dbo].[UpdateFiberServiceWorkOrder]
(
	@FiberServiceWorkOrderId INT,
	@FiberServiceWorkOrderStatusId INT,
	@UpdateDateUtc DATETIME,
	@EndDateUtc DATETIME,
	@CompletionDateUtc DATETIME
)
AS
BEGIN

	UPDATE FiberServiceWorkOrders
	SET FiberServiceWorkOrderStatusId = @FiberServiceWorkOrderStatusId,
		UpdateDateUtc = @UpdateDateUtc,
		EndDateUtc = @EndDateUtc,
		CompletionDateUtc = @CompletionDateUtc
	WHERE FiberServiceWorkOrderId = @FiberServiceWorkOrderId

END