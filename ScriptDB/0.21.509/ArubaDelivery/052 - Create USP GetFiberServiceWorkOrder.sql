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

    SELECT FiberServiceWorkOrderId,
        FiberServiceWorkOrderTypeId,
        FiberServiceId,
        OrderCodeOLO,
        OrderId,
        StartDateUtc,
        UpdateDateUtc,
        EndDateUtc,
        CompletionDateUtc,
        FiberServiceWorkOrderStatusId,
        IsRadiusProcessed,
        IsAcsProcessed,
        IsFinalized
    FROM FiberServiceWorkOrders
    WHERE FiberServiceWorkOrderId = @FiberServiceWorkOrderId

END