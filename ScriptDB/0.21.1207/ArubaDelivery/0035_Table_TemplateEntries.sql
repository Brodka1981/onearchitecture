USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceTemplateEntries') AND type = N'U')
BEGIN

	CREATE TABLE dbo.PassiveInvoiceTemplateEntries
	(
		PassiveInvoiceTemplateEntryId INT NOT NULL IDENTITY(1, 1),
		PassiveInvoiceTemplateId INT NOT NULL,
		PassiveInvoiceEntryId INT NOT NULL,
		
		IsDeleted BIT NOT NULL DEFAULT 0,
		CreatedOnUtc DATETIME NOT NULL DEFAULT GETUTCDATE(),
		CreatedByUser VARCHAR(50) NOT NULL,
		LastModificationOnUtc DATETIME NULL,
		LastModificationByUser VARCHAR(50) NULL,

		CONSTRAINT PK_PassiveInvoiceTemplateEntries PRIMARY KEY CLUSTERED (PassiveInvoiceTemplateEntryId ASC),
		CONSTRAINT FK_PassiveInvoiceTemplateEntries_PassiveInvoiceTemplateId FOREIGN KEY (PassiveInvoiceTemplateId) REFERENCES PassiveInvoiceTemplates(PassiveInvoiceTemplateId) ON UPDATE NO ACTION ON DELETE NO ACTION,
		CONSTRAINT FK_PassiveInvoiceTemplateEntries_PassiveInvoiceEntryId FOREIGN KEY (PassiveInvoiceEntryId) REFERENCES PassiveInvoiceEntries(PassiveInvoiceEntryId) ON UPDATE NO ACTION ON DELETE NO ACTION,
	) ON [PRIMARY]

END
GO