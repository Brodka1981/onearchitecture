USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceAdditionalServices')
    DROP PROCEDURE [dbo].[GetFiberServiceAdditionalServices]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceAdditionalServices]
(
    @FiberServiceId INT
)
AS
BEGIN

    SELECT
        FSAS.FiberServiceAdditionalServiceId,
        FSAS.FiberServiceId,
        FSAS.AdditionalServiceTypeId,
        FSAS.ServiceStatusId,
        FSAS.ActivatedOnUtc,
        FSAS.DeactivatedOnUtc,
        FSAS.DeactivationScheduledOnUtc,
        FSAS.PendingWorkOrderId,
        FSAS.FirstBilledOnUtc,
        FSAS.LastBilledOnUtc,
        FSAS.AlwaysBillFromDate,
        FSAS.AlwaysBillToDate,
        FSAS.BillingAdjustmentOrderItemId,
        FSAST.ProductCode,
        FSAST.IsExtraBandwidth,
        FSAS.PriceListCode,
        FSAS.LinkedAdditionalServiceId
    FROM FiberServiceAdditionalServices FSAS
    JOIN FiberServiceAdditionalServiceTypes FSAST ON FSAST.FiberServiceAdditionalServiceTypeId = FSAS.AdditionalServiceTypeId
    WHERE FSAS.FiberServiceId = @FiberServiceId

END