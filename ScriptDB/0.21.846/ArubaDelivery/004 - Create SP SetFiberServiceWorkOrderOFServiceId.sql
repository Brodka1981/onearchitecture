USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceWorkOrderOFServiceId')
	DROP PROCEDURE [dbo].[SetFiberServiceWorkOrderOFServiceId]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceWorkOrderOFServiceId]
(
	@WorkOrderId INT,
	@OFServiceId VARCHAR(50)
)
AS
BEGIN

    UPDATE FiberServiceWorkOrders
    SET OFServiceId = @OFServiceId
	WHERE FiberServiceWorkOrderId = @WorkOrderId

END