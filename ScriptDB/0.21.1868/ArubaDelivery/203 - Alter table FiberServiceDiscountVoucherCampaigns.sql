USE [ArubaDelivery]
GO


-- FiberServiceDiscountVoucherCampaigns

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceDiscountVoucherCampaigns') AND [name] = 'VoucherCodePrefix')
BEGIN
    ALTER TABLE FiberServiceDiscountVoucherCampaigns ADD VoucherCodePrefix NVARCHAR(10) NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceDiscountVoucherCampaigns') AND [name] = 'IsGeneric')
BEGIN
    ALTER TABLE FiberServiceDiscountVoucherCampaigns ADD IsGeneric BIT NOT NULL DEFAULT(1)
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceDiscountVoucherCampaigns') AND [name] = 'IsReferral')
BEGIN
    ALTER TABLE FiberServiceDiscountVoucherCampaigns ADD IsReferral BIT NOT NULL DEFAULT(0)
END