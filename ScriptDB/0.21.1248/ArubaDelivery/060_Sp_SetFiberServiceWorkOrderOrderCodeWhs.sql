USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceWorkOrderOrderCodeWhs')
    DROP PROCEDURE [dbo].SetFiberServiceWorkOrderOrderCodeWhs
GO

CREATE PROCEDURE [dbo].SetFiberServiceWorkOrderOrderCodeWhs
(
	@WorkOrderId INT,
	@OrderCodeWHS VARCHAR(18)
)
AS
BEGIN
	UPDATE FiberServiceWorkOrders
		SET OrderCodeWHS = @OrderCodeWHS
		WHERE FiberServiceWorkOrderId = @WorkOrderId
END
GO
