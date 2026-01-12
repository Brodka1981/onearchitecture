USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'AddFiberServiceReferral')
    DROP PROCEDURE [dbo].[AddFiberServiceReferral]
GO

CREATE PROCEDURE [dbo].[AddFiberServiceReferral]
(
    @ReferredServiceId INT,
    @ReferrerServiceId INT,
    @VoucherCampaignId INT,
    @PriceListCode VARCHAR(50)
)
AS
BEGIN

    INSERT INTO FiberServiceReferrals (
        ReferredServiceId,
        ReferrerServiceId,
        VoucherCampaignId,
        PriceListCode
    )
    VALUES (
        @ReferredServiceId,
        @ReferrerServiceId,
        @VoucherCampaignId,
        @PriceListCode
    )

END