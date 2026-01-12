USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceEntries') AND name = N'PassiveInvoiceEntryModeId')
BEGIN
	ALTER TABLE PassiveInvoiceEntries ADD PassiveInvoiceEntryModeId INT NULL;
	ALTER TABLE PassiveInvoiceEntries ADD CONSTRAINT FK_PassiveInvoiceEntries_PassiveInvoiceEntryModeId FOREIGN KEY (PassiveInvoiceEntryModeId) REFERENCES PassiveInvoiceEntryModes(PassiveInvoiceEntryModeId)
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceEntries') AND name = N'PassiveInvoiceEntryBoundsStyleId')	
BEGIN
	ALTER TABLE PassiveInvoiceEntries ADD PassiveInvoiceEntryBoundsStyleId INT NULL;
	ALTER TABLE PassiveInvoiceEntries ADD CONSTRAINT FK_PassiveInvoiceEntries_PassiveInvoiceEntryBoundsStyleId FOREIGN KEY (PassiveInvoiceEntryBoundsStyleId) REFERENCES PassiveInvoiceEntryBoundsStyles(PassiveInvoiceEntryBoundsStyleId)
END
GO

-- Canoni -> Solare
UPDATE PassiveInvoiceEntries
	SET PassiveInvoiceEntryModeId = 1
	WHERE PassiveInvoiceEntryModeId IS NULL
		AND PassiveInvoiceEntryTypeId IN (2, 3)

-- Canoni -> Estremi inclusi
UPDATE PassiveInvoiceEntries
	SET PassiveInvoiceEntryBoundsStyleId = 4
	WHERE PassiveInvoiceEntryModeId IS NULL
		AND PassiveInvoiceEntryTypeId IN (2, 3)
