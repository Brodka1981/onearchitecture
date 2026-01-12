USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceDiscountVoucherCampaigns WHERE DiscountVoucherCampaignId = 8)
BEGIN
    INSERT INTO FiberServiceDiscountVoucherCampaigns (DiscountVoucherCampaignId, CampaignCode, [Description], Affiliated, DiscountContext, VoucherCodePrefix, IsGeneric, IsReferral)
    VALUES (8, 'Fibra in Comune', 'Fibra in Comune', 'Aruba', 'VC_FIBRAINCOMUNE', NULL, 1, 0)
END
