USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceTemplates') AND type = N'U')
BEGIN

	CREATE TABLE dbo.PassiveInvoiceTemplates
	(
		PassiveInvoiceTemplateId INT NOT NULL IDENTITY(1, 1),
		PassiveInvoiceTypeId INT NOT NULL,
		[Name] VARCHAR(100) NOT NULL,
		[Description] VARCHAR(100) NOT NULL,
		
		IsDeleted BIT NOT NULL DEFAULT 0,
		CreatedOnUtc DATETIME NOT NULL DEFAULT GETUTCDATE(),
		CreatedByUser VARCHAR(50) NOT NULL,
		LastModificationOnUtc DATETIME NULL,
		LastModificationByUser VARCHAR(50) NULL,
		
		CONSTRAINT PK_PassiveInvoiceTemplates PRIMARY KEY CLUSTERED (PassiveInvoiceTemplateId ASC),
		CONSTRAINT FK_PassiveInvoiceTemplates_PassiveInvoiceTypeId FOREIGN KEY (PassiveInvoiceTypeId) REFERENCES PassiveInvoiceTypes(PassiveInvoiceTypeId) ON UPDATE CASCADE ON DELETE NO ACTION,
	) ON [PRIMARY]

END
GO