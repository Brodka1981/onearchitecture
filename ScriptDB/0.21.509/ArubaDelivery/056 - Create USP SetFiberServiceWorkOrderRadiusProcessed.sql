USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceWorkOrderRadiusProcessed')
	DROP PROCEDURE [dbo].[SetFiberServiceWorkOrderRadiusProcessed]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceWorkOrderRadiusProcessed]
(
	@WorkOrderId INT,
	@IsProcessed BIT
)
AS
BEGIN
    
    UPDATE FiberServiceWorkOrders
    SET IsRadiusProcessed = @IsProcessed
    WHERE FiberServiceWorkOrderId = @WorkOrderId

END