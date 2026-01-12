USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceBillingRates')
    DROP PROCEDURE [dbo].[GetFiberServiceBillingRates]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceBillingRates]
(
    @ServiceId INT = NULL
)
AS
BEGIN

    SELECT
        RateId,
        Code,
        OrderVatRate,
        OrderVatRateCode,
        DiscountContext,
        IsStandard
    FROM FiberServiceBillingRates
    WHERE @ServiceId IS NULL OR RateId = (SELECT BillingRateId FROM FiberServices WHERE ServiceId = @ServiceId)

END
