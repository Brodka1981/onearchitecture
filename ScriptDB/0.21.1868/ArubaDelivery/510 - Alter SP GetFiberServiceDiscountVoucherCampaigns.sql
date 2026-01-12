USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceDiscountVoucherCampaigns')
    DROP PROCEDURE [dbo].[GetFiberServiceDiscountVoucherCampaigns]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceDiscountVoucherCampaigns]
(
    @Code NVARCHAR(255) = NULL
)
AS
BEGIN

    SELECT
        DiscountVoucherCampaignId,
        CampaignCode,
		[Description] AS CampaignDescription,
        DiscountContext,
        VoucherCodePrefix,
        IsGeneric,
        IsReferral
    FROM FiberServiceDiscountVoucherCampaigns
    WHERE
        @Code IS NULL OR CampaignCode = @Code

END