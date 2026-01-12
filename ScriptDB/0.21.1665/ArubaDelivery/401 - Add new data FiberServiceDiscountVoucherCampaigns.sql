USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountVoucherCampaigns WHERE DiscountVoucherCampaignId = 1)
BEGIN
    INSERT INTO FiberServiceDiscountVoucherCampaigns(DiscountVoucherCampaignId, CampaignCode, [Description], Affiliated, DiscountContext)
    VALUES (1, 'FIBRA1EURO', 'Fibra 1 Euro', 'Aruba', 'VC_FIBRA1EURO')
END