USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceReferrals')
    DROP PROCEDURE [dbo].[GetFiberServiceReferrals]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceReferrals]
(
    @ReferrerServiceId INT = NULL,    
    @ReferredServiceId INT = NULL
)
AS
BEGIN

    SELECT
        R.ReferralId,
        R.ReferrerServiceId,
        FS_Referrer.ReferralCode AS ReferrerReferralCode,
        R.ReferredServiceId,
        R.VoucherCampaignId,
        R.PriceListCode,
        R.IsEffective,
        R.EffectiveOnUtc,
        R.IsFinalized,
        R.FinalizedOnUtc,
        R.DiscountedAmount
    FROM FiberServiceReferrals R
    JOIN FiberServices FS_Referrer ON FS_Referrer.ServiceId = R.ReferrerServiceId 
    WHERE 
        (@ReferrerServiceId IS NULL OR R.ReferrerServiceId = @ReferrerServiceId)
        AND (@ReferredServiceId IS NULL OR R.ReferredServiceId = @ReferredServiceId)

END