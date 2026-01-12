USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceTemplateEntries') AND name = N'Priority')
BEGIN
    ALTER TABLE PassiveInvoiceTemplateEntries ADD [Priority] INT NOT NULL DEFAULT (100);
END
GO
