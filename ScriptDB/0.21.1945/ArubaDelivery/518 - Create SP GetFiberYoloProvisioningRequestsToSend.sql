USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberYoloProvisioningRequestsToSend')
    DROP PROCEDURE [dbo].[GetFiberYoloProvisioningRequestsToSend]
GO

CREATE PROCEDURE [dbo].[GetFiberYoloProvisioningRequestsToSend]
(
    @ProcessingDate DATETIME
)
AS
BEGIN

    SELECT 
        YPR.RequestId,
        S.ServiceID AS FiberServiceId,
        S.CustomerID AS CustomerId,
        S.[Login],
        YPR.AdditionalServiceId,
        FSAS.AdditionalServiceTypeId,
        YPR.WorkOrderId,
        WO.FiberServiceWorkOrderTypeId AS WorkOrderTypeId,
        FSAS.ServiceStatusId,
        YPR.ServiceNumber,
        YPR.ActionTypeId,
        RAT.[Code] AS ActionTypeCode,
        YPR.ActionDate,
        YPR.ProcessingDate,
        YPR.BatchId
    FROM FiberYoloProvisioningRequests YPR
    JOIN FiberServiceAdditionalServices FSAS ON FSAS.FiberServiceAdditionalServiceId = YPR.AdditionalServiceId
    JOIN FiberServiceWorkOrders WO ON WO.FiberServiceWorkOrderId = YPR.WorkOrderId
    JOIN [Services] S ON S.ServiceID = WO.FiberServiceId
    JOIN FiberYoloProvisioningRequestActionTypes RAT ON RAT.ActionTypeId = YPR.ActionTypeId
    WHERE YPR.RequestSentOnUtc IS NULL AND (YPR.ProcessingDate IS NULL OR YPR.ProcessingDate <= @ProcessingDate)

END