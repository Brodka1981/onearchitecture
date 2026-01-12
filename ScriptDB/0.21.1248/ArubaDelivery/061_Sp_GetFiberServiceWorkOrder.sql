USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

ALTER PROCEDURE [dbo].[GetFiberServiceWorkOrder]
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
		FSWO.OrderCodeWHS,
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
GO
