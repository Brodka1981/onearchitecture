USE [ArubaDelivery]
GO

SET XACT_ABORT ON
GO

BEGIN TRANSACTION

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountVoucherCampaigns WHERE DiscountVoucherCampaignId = 2)
BEGIN
    INSERT INTO FiberServiceDiscountVoucherCampaigns(DiscountVoucherCampaignId, CampaignCode, [Description], Affiliated, DiscountContext)
    VALUES (2, 'Mastercard15x12', 'Mastercard 15%x12m', 'Mastercard', 'VC_MASTERCARD15X12')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountVoucherCampaigns WHERE DiscountVoucherCampaignId = 3)
BEGIN
    INSERT INTO FiberServiceDiscountVoucherCampaigns(DiscountVoucherCampaignId, CampaignCode, [Description], Affiliated, DiscountContext)
    VALUES (3, 'Lottomatica20x6', 'Lottomatica 20%x6m', 'Lottomatica', 'VC_LOTTOMATICA20X6')
END

COMMIT
