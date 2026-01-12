USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberYoloProvisioningRequestPendingResult')
    DROP PROCEDURE [dbo].[GetFiberYoloProvisioningRequestPendingResult]
GO

CREATE PROCEDURE [dbo].[GetFiberYoloProvisioningRequestPendingResult]
(
    @ServiceNumber VARCHAR(50),
    @ActionTypeId INT
)
AS
BEGIN

    SELECT TOP 1
        YPR.RequestId,
        FSAS.FiberServiceId,
        YPR.AdditionalServiceId,
        FSAS.AdditionalServiceTypeId,
        YPR.WorkOrderId,
        WO.FiberServiceWorkOrderTypeId AS WorkOrderTypeId,
        FSAS.ServiceStatusId,
        YPR.ServiceNumber,
        YPR.ActionTypeId
    FROM FiberYoloProvisioningRequests YPR
    JOIN FiberServiceAdditionalServices FSAS ON FSAS.FiberServiceAdditionalServiceId = YPR.AdditionalServiceId
    JOIN FiberServiceWorkOrders WO ON WO.FiberServiceWorkOrderId = YPR.WorkOrderId
    WHERE YPR.ServiceNumber = @ServiceNumber
        AND YPR.ActionTypeId = @ActionTypeId
        AND YPR.RequestSentOnUtc IS NOT NULL 
        AND YPR.ResultReceivedOnUtc IS NULL
    ORDER BY YPR.RequestSentOnUtc DESC

END