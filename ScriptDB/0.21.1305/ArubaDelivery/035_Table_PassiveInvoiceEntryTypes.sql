USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO
		
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceEntryTypes') AND name = N'PassiveInvoiceEntryTemporalTypeId')	
BEGIN
	ALTER TABLE PassiveInvoiceEntryTypes ADD PassiveInvoiceEntryTemporalTypeId INT NULL;
	ALTER TABLE PassiveInvoiceEntryTypes ADD CONSTRAINT FK_PassiveInvoiceEntryTypes_PassiveInvoiceEntryTemporalTypeId FOREIGN KEY (PassiveInvoiceEntryTemporalTypeId) REFERENCES PassiveInvoiceEntryTemporalTypes(PassiveInvoiceEntryTemporalTypeId)
END
GO

-- Contributo una tantum
UPDATE PassiveInvoiceEntryTypes
	SET PassiveInvoiceEntryTemporalTypeId = 1
	WHERE PassiveInvoiceEntryTypeId = 1

-- Canone
UPDATE PassiveInvoiceEntryTypes
	SET PassiveInvoiceEntryTemporalTypeId = 2
	WHERE PassiveInvoiceEntryTypeId IN (2, 3)

ALTER TABLE PassiveInvoiceEntryTypes ALTER COLUMN PassiveInvoiceEntryTemporalTypeId INT NOT NULL;
GO
