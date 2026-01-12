USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateFiberServiceWorkOrder')
    DROP PROCEDURE [dbo].[CreateFiberServiceWorkOrder]
GO

CREATE PROCEDURE [dbo].[CreateFiberServiceWorkOrder]
(
    @FiberServiceWorkOrderTypeId INT,
    @FiberServiceId INT,
    @OrderCodeOLO VARCHAR(18),
    @OrderId INT,
    @StartDateUtc DATETIME,
    @UpdateDateUtc DATETIME = NULL,
    @EndDateUtc DATETIME = NULL,
    @CompletionDateUtc DATETIME = NULL,
    @FiberServiceWorkOrderStatusId INT,
    @FiberServiceWorkOrderId INT OUTPUT
)
AS
BEGIN

    INSERT INTO FiberServiceWorkOrders (
        FiberServiceWorkOrderTypeId,
        FiberServiceId,
        OrderCodeOLO,
        OrderId,
        StartDateUtc,
        UpdateDateUtc,
        EndDateUtc,
        CompletionDateUtc,
        FiberServiceWorkOrderStatusId,
        IsFinalized,
        IsRadiusProcessed,
        IsAcsProcessed
    )
    VALUES (
        @FiberServiceWorkOrderTypeId,
        @FiberServiceId,
        @OrderCodeOLO,
        @OrderId,
        @StartDateUtc,
        ISNULL(@UpdateDateUtc, @StartDateUtc),
        @EndDateUtc,
        @CompletionDateUtc,
        @FiberServiceWorkOrderStatusId,
        0,
        NULL,
        NULL
    )

    SELECT @FiberServiceWorkOrderId = SCOPE_IDENTITY();

END