USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberYoloCyberSecurityService')
    DROP PROCEDURE [dbo].[GetFiberYoloCyberSecurityService]
GO

CREATE PROCEDURE [dbo].[GetFiberYoloCyberSecurityService]
(
    @FiberServiceId INT = NULL,
    @AdditionalServiceId INT = NULL
)
AS
BEGIN

    SELECT TOP 1
        FSAS.FiberServiceAdditionalServiceId AS AdditionalServiceId,
        YCSS.ServiceNumber,
        YCSS.ServiceNumber2,
        YCSS.SerialNumber1,
        YCSS.SerialNumber2,
        FSAS.ServiceStatusId,
        WO_Activation.FiberServiceWorkOrderStatusId AS ActivationWorkOrderStatusId,
        WO_Deactivation.FiberServiceWorkOrderStatusId AS DeactivationWorkOrderStatusId,
        FSAS.ActivatedOnUtc,
        FSAS.DeactivatedOnUtc,
        WO_Activation.StartDateUtc AS ActivationStartDate,
        WO_Deactivation.StartDateUtc AS DeactivationStartDate,
        FSAS.InstanceIndex,
        FSAS.LastChangeId
    FROM FiberServiceAdditionalServices FSAS
    JOIN FiberYoloCyberSecurityServices YCSS ON YCSS.AdditionalServiceId = FSAS.FiberServiceAdditionalServiceId
    LEFT JOIN FiberServiceWorkOrders WO_Activation ON WO_Activation.FiberServiceWorkOrderId = FSAS.ActivationWorkOrderId
    LEFT JOIN FiberServiceWorkOrders WO_Deactivation ON WO_Deactivation.FiberServiceWorkOrderId = FSAS.DeactivationWorkOrderId
    WHERE 
        (@FiberServiceId IS NULL OR FSAS.FiberServiceId = @FiberServiceId)
        AND (@AdditionalServiceId IS NULL OR FSAS.FiberServiceAdditionalServiceId = @AdditionalServiceId)
    ORDER BY FSAS.InstanceIndex DESC

END