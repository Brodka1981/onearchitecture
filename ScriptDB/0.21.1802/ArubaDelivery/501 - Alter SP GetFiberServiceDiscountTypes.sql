USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceDiscountTypes')
    DROP PROCEDURE [dbo].[GetFiberServiceDiscountTypes]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceDiscountTypes]
AS
BEGIN

    SELECT
        DiscountCode,
        ApplyDuration,
        IsPromo,
        PromoName,
        IsVoucher
    FROM FiberServiceDiscountTypes

END