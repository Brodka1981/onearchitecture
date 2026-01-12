USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceDiscountVoucherCampaigns')
BEGIN

    CREATE TABLE FiberServiceDiscountVoucherCampaigns
    (
        DiscountVoucherCampaignId INT NOT NULL,
        CampaignCode NVARCHAR(255) NOT NULL,
        [Description] NVARCHAR(255) NOT NULL,
        Affiliated NVARCHAR(255) NOT NULL,
        DiscountContext NVARCHAR(50) NOT NULL
    CONSTRAINT PK_FiberServiceDiscountVoucherCampaigns PRIMARY KEY CLUSTERED (DiscountVoucherCampaignId ASC)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceDiscountVoucherCampaigns') AND [name] = 'IX_FiberServiceDiscountVoucherCampaigns_CampaignCode')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServiceDiscountVoucherCampaigns_CampaignCode ON FiberServiceDiscountVoucherCampaigns(CampaignCode)
END