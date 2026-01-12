USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceWorkOrderAcsProcessed')
	DROP PROCEDURE [dbo].[SetFiberServiceWorkOrderAcsProcessed]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceWorkOrderAcsProcessed]
(
	@WorkOrderId INT,
	@IsProcessed BIT
)
AS
BEGIN
    
    UPDATE FiberServiceWorkOrders
    SET IsAcsProcessed = @IsProcessed
    WHERE FiberServiceWorkOrderId = @WorkOrderId

END