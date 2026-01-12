USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberYoloPendingProvisionings')
    DROP PROCEDURE [dbo].[GetFiberYoloPendingProvisionings]
GO

CREATE PROCEDURE [dbo].[GetFiberYoloPendingProvisionings]
(
    @ProcessingDate DATETIME
)
AS
BEGIN

    SELECT
        WO.FiberServiceWorkOrderId AS WorkOrderId,
        WO.OrderCodeOLO AS WorkOrderCode,
        FSAS.FiberServiceAdditionalServiceId AS AdditionalServiceId,
        FSAS.AdditionalServiceTypeId,
        WO.FiberServiceWorkOrderTypeId AS WorkOrderTypeId,
        WO.StartDateUtc AS ActionDate,
        ISNULL(CSS.ServiceNumber, HAS.ServiceNumber) AS ServiceNumber,
        CSS.ServiceNumber2 AS ServiceNumber2
    FROM FiberServiceWorkOrders WO
    JOIN FiberServices FS ON FS.ServiceId = WO.FiberServiceId
    JOIN ConnectivityServiceStatuses CSStatus ON CSStatus.ConnectivityServiceStatusId = FS.ConnectivityServiceStatusId
    JOIN FiberServiceAdditionalServices FSAS ON (FSAS.ActivationWorkOrderId = WO.FiberServiceWorkOrderId OR FSAS.DeactivationWorkOrderId = WO.FiberServiceWorkOrderId)
    JOIN FiberServiceWorkOrderStatuses WOS ON WOS.FiberServiceWorkOrderStatusId = WO.FiberServiceWorkOrderStatusId
    LEFT JOIN FiberYoloCyberSecurityServices CSS ON CSS.AdditionalServiceId = FSAS.FiberServiceAdditionalServiceId
    LEFT JOIN FiberYoloHomeAssistanceServices HAS ON HAS.AdditionalServiceId = FSAS.FiberServiceAdditionalServiceId
    WHERE WO.StartDateUtc <= @ProcessingDate AND WO.EndDateUtc IS NULL
        AND (WOS.[Name] = 'YoloServiceActivationNotStarted' AND CSStatus.[Name] = 'Active' OR WOS.[Name] = 'YoloServiceDeactivationNotStarted')

END