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
        DT.DiscountCode,
        DT.ApplyDuration,
        DT.IsPromo,
        DT.PromoName,
        DT.IsVoucher,
        DT.MaxOneTimeAmount,
        DT.IsCustomApply,
        DT.IsBundle,
        DVC.IsReferral AS IsReferralCampaign,
        DVC.DiscountVoucherCampaignId AS VoucherCampaignId
    FROM FiberServiceDiscountTypes DT
    LEFT JOIN FiberServiceDiscountVoucherCampaigns DVC ON DVC.DiscountVoucherCampaignId = DT.DiscountVoucherCampaignId

END
GO