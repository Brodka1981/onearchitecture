USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServicePendingRouterReturns')
    DROP PROCEDURE [dbo].[GetFiberServicePendingRouterReturns]
GO

CREATE PROCEDURE [dbo].[GetFiberServicePendingRouterReturns]
(
    @DeactivationRequestedBeforeUtc DATETIME,
    @ReminderCode VARCHAR(255)
)
AS
BEGIN

    SELECT
        RR.RouterReturnId,
        FSWO.FiberServiceWorkOrderStatusId AS RouterReturnStatusId,
        RR.ChangeNumber,
        RR.PickupScheduledOnUtc,
        FS.ServiceId,
        RR.OrderId,
        FSWO.FiberServiceWorkOrderId AS WorkOrderId,
        FS.DeactivationRequestedOnUtc,
        CONVERT(BIT, (CASE WHEN R.ReminderCode IS NULL THEN 0 ELSE 1 END)) AS IsReminderSend
    FROM FiberServiceRouterReturns RR
    JOIN FiberServices FS ON FS.RouterReturnId = RR.RouterReturnId
    JOIN FiberServiceOrderCustomerTypes OCT ON OCT.FiberServiceOrderCustomerTypeId = FS.FiberServiceOrderCustomerTypeId
    JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceWorkOrderId = RR.WorkOrderId
    JOIN FiberServiceWorkOrderStatuses FSWOS ON FSWOS.FiberServiceWorkOrderStatusId = FSWO.FiberServiceWorkOrderStatusId
    LEFT JOIN FiberServiceReminders R ON R.FiberServiceId = FS.ServiceId AND R.ReminderCode = @ReminderCode
    WHERE OCT.[Name] <> 'PianetaFibra' 
        AND (FSWOS.[Name] = 'RouterReturnNotCompleted' 
            OR (FSWOS.[Name] IN ('RouterReturnPending', 'RouterReturnAppointed') AND CAST(FS.DeactivationRequestedOnUtc AS DATE) < CAST(@DeactivationRequestedBeforeUtc AS DATE)))

END