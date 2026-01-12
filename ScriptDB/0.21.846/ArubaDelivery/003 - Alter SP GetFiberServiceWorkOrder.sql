USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceWorkOrder')
	DROP PROCEDURE [dbo].[GetFiberServiceWorkOrder]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceWorkOrder]
(
	@FiberServiceWorkOrderId INT
)
AS
BEGIN

    SELECT 
		FSWO.FiberServiceWorkOrderId,
        FSWO.FiberServiceWorkOrderTypeId,
        FSWO.FiberServiceId,
        FSWO.OrderCodeOLO,
        FSWO.OrderId,
        FSWO.StartDateUtc,
        FSWO.UpdateDateUtc,
        FSWO.EndDateUtc,
        FSWO.CompletionDateUtc,
        FSWO.FiberServiceWorkOrderStatusId,
        FSWO.IsRadiusProcessed,
        FSWO.IsAcsProcessed,
        FSWO.IsFinalized,
        FSWO.OFServiceId,
		SOTP.Processed AS IsServiceOrderProcessingCompleted
    FROM FiberServiceWorkOrders FSWO
	LEFT JOIN ServiceOrdersToProcess SOTP ON SOTP.ServiceId = FSWO.FiberServiceId AND SOTP.OrderId = FSWO.OrderId
    WHERE FSWO.FiberServiceWorkOrderId = @FiberServiceWorkOrderId

END