USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceWorkOrderOLOCode')
    DROP PROCEDURE [dbo].[SetFiberServiceWorkOrderOLOCode]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceWorkOrderOLOCode]
(
    @FiberServiceWorkOrderId INT,
    @OrderCodeOLO VARCHAR(18)
)
AS
BEGIN

	UPDATE FiberServiceWorkOrders
	SET OrderCodeOLO = @OrderCodeOLO
	WHERE FiberServiceWorkOrderId = @FiberServiceWorkOrderId

END