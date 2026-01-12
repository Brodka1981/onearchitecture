USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceEntries') AND type = N'U')
BEGIN

	CREATE TABLE dbo.PassiveInvoiceEntries
	(
		PassiveInvoiceEntryId INT NOT NULL IDENTITY(1, 1),
		PassiveInvoiceProviderId INT NOT NULL,
		PassiveInvoiceEntryTypeId INT NOT NULL,
		Code VARCHAR(100) NOT NULL,
		[Description] VARCHAR(100) NOT NULL,
		ValidityStart DATETIME NOT NULL,
		ValidityEnd DATETIME NOT NULL,
		UnitPrice DECIMAL(18, 2) NOT NULL,
		CurrencyId INT NOT NULL,
		
		IsDeleted BIT NOT NULL DEFAULT 0,
		CreatedOnUtc DATETIME NOT NULL DEFAULT GETUTCDATE(),
		CreatedByUser VARCHAR(50) NOT NULL,
		LastModificationOnUtc DATETIME NULL,
		LastModificationByUser VARCHAR(50) NULL,

		CONSTRAINT PK_PassiveInvoiceEntries PRIMARY KEY CLUSTERED (PassiveInvoiceEntryId ASC),
		CONSTRAINT FK_PassiveInvoiceEntries_PassiveInvoiceProviderId FOREIGN KEY (PassiveInvoiceProviderId) REFERENCES PassiveInvoiceProviders(PassiveInvoiceProviderId) ON UPDATE CASCADE ON DELETE NO ACTION,
		CONSTRAINT FK_PassiveInvoiceEntries_PassiveInvoiceEntryTypeId FOREIGN KEY (PassiveInvoiceEntryTypeId) REFERENCES PassiveInvoiceEntryTypes(PassiveInvoiceEntryTypeId) ON UPDATE CASCADE ON DELETE NO ACTION,
	) ON [PRIMARY]

END
GO