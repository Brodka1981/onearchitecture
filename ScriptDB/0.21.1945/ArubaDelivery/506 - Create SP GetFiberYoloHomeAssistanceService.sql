USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberYoloHomeAssistanceService')
    DROP PROCEDURE [dbo].[GetFiberYoloHomeAssistanceService]
GO

CREATE PROCEDURE [dbo].[GetFiberYoloHomeAssistanceService]
(
    @FiberServiceId INT,
    @AdditionalServiceId INT
)
AS
BEGIN

    SELECT TOP 1
        FSAS.FiberServiceAdditionalServiceId AS AdditionalServiceId,
        YHAS.ServiceNumber,
        YHAS.EgonAddressId,
        YHAS.ProvinceCode,
        YHAS.ZipCode,
        YHAS.CityName,
        YHAS.AddressName,
        YHAS.AddressNumber,
        YHAS.AddressNumberExtension,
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
    JOIN FiberYoloHomeAssistanceServices YHAS ON YHAS.AdditionalServiceId = FSAS.FiberServiceAdditionalServiceId
    LEFT JOIN FiberServiceWorkOrders WO_Activation ON WO_Activation.FiberServiceWorkOrderId = FSAS.ActivationWorkOrderId
    LEFT JOIN FiberServiceWorkOrders WO_Deactivation ON WO_Deactivation.FiberServiceWorkOrderId = FSAS.DeactivationWorkOrderId
    WHERE 
        (@FiberServiceId IS NULL OR FSAS.FiberServiceId = @FiberServiceId)
        AND (@AdditionalServiceId IS NULL OR FSAS.FiberServiceAdditionalServiceId = @AdditionalServiceId)
    ORDER BY FSAS.InstanceIndex DESC

END