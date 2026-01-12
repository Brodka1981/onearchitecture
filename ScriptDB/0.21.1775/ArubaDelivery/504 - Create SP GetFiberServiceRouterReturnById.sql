USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceRouterReturnById')
    DROP PROCEDURE [dbo].[GetFiberServiceRouterReturnById]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceRouterReturnById]
(
    @RouterReturnId INT = NULL
)
AS
BEGIN
   
    SELECT
        FSRR.RouterReturnId,
        FS.ServiceId,
        FS.OFResourceId,
        FSRR.WorkOrderId,
        FSRR.OrderId,
        FSRR.ProcessingStartedOnUtc,
        FSWO.FiberServiceWorkOrderStatusId AS RouterReturnStatusId,
        FSRR.PickupCode,
        FSRR.PickupScheduledOnUtc,
        FSRR.ReturnedOnUtc,
        FSRR.IsCustomerUnreachable,
        FSRR.ChangeNumber               
    FROM FiberServiceRouterReturns FSRR
    JOIN FiberServices FS ON FS.ServiceId = FSRR.FiberServiceId
    JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceWorkOrderId = FSRR.WorkOrderId
    WHERE
        FSRR.RouterReturnId = @RouterReturnId

END