USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceWorkOrderFinalized')
	DROP PROCEDURE [dbo].[SetFiberServiceWorkOrderFinalized]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceWorkOrderFinalized]
(	
	@WorkOrderId INT,
	@IsFinalized BIT
)
AS
BEGIN

    UPDATE FiberServiceWorkOrders
    SET IsFinalized = @IsFinalized
    WHERE FiberServiceWorkOrderId = @WorkOrderId

END