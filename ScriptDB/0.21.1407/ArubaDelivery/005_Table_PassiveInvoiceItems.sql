USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceItems') AND name = N'ExpectedUnitPrice')
BEGIN
    ALTER TABLE PassiveInvoiceItems ADD [ExpectedUnitPrice] DECIMAL(18, 2) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceItems') AND name = N'ExpectedTotalPrice')
BEGIN
    ALTER TABLE PassiveInvoiceItems ADD [ExpectedTotalPrice] DECIMAL(18, 2) NULL;
END
GO
