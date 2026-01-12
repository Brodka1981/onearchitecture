USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceBillingRates')
BEGIN

    CREATE TABLE FiberServiceBillingRates
    (
        RateId INT NOT NULL,
        Code VARCHAR(50) NOT NULL,
        [Description] NVARCHAR(150) NOT NULL,
        OrderVatRate DECIMAL(5, 2) NOT NULL,
        OrderVatRateCode VARCHAR(50) NOT NULL,
        DiscountContext NVARCHAR(50) NULL,
        IsStandard BIT NOT NULL
    CONSTRAINT PK_FiberServiceBillingRates PRIMARY KEY CLUSTERED (RateId ASC)
    )

END
