USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceAppliedDiscounts')
    DROP PROCEDURE [dbo].[GetFiberServiceAppliedDiscounts]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceAppliedDiscounts]
(
    @ServiceId INT
)
AS
BEGIN

    SELECT
        FSAD.FiberServiceAppliedDiscountId,
        FSAD.DiscountCode,
        FSDT.PromoName,
        FSAD.StartDate,
        FSAD.EndDate,
        FSAD.IsCurrent,
        FSDT.IsPromo,
        FSDT.IsVoucher,
        FSDT.ApplyDuration,
        FSAD.AppliedDuration
    FROM FiberServiceAppliedDiscounts FSAD
    JOIN FiberServiceDiscountTypes FSDT ON FSDT.DiscountCode = FSAD.DiscountCode
    WHERE FSAD.FiberServiceId = @ServiceId AND FSDT.IsApplyHidden = 0

END
