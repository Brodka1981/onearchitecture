USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceItems') AND type = N'U')
BEGIN

	CREATE TABLE dbo.PassiveInvoiceItems
	(
		PassiveInvoiceItemId INT NOT NULL IDENTITY(1, 1),
		PassiveInvoiceId INT NOT NULL,

		ReconciliationStatusId INT NOT NULL DEFAULT 1,
		ReconciliationErrorCode INT NULL,
		ReconciliationErrorDescription VARCHAR(150) NULL,

		PassiveInvoiceTemplateEntryId INT NULL,

		Code VARCHAR(100) NULL,
		[Description] VARCHAR(300) NOT NULL,
		ResourceId VARCHAR(100) NOT NULL,
		PeriodStart DATETIME NOT NULL,
		PeriodEnd DATETIME NULL,
		Quantity INT NOT NULL,
		UnitPrice DECIMAL(18, 2) NOT NULL,
		TotalPrice DECIMAL(18, 2) NOT NULL,

		CONSTRAINT PK_PassiveInvoiceItems PRIMARY KEY CLUSTERED (PassiveInvoiceItemId ASC),
		CONSTRAINT FK_PassiveInvoiceItems_PassiveInvoiceId FOREIGN KEY (PassiveInvoiceId) REFERENCES PassiveInvoices(PassiveInvoiceId) ON UPDATE CASCADE ON DELETE NO ACTION,
		CONSTRAINT FK_PassiveInvoiceItems_ReconciliationStatusId FOREIGN KEY (ReconciliationStatusId) REFERENCES PassiveInvoiceReconciliationStatuses(PassiveInvoiceReconciliationStatusId) ON UPDATE NO ACTION ON DELETE NO ACTION,
		CONSTRAINT FK_PassiveInvoiceItems_PassiveInvoiceTemplateEntryId FOREIGN KEY (PassiveInvoiceTemplateEntryId) REFERENCES PassiveInvoiceTemplateEntries(PassiveInvoiceTemplateEntryId) ON UPDATE CASCADE ON DELETE NO ACTION,
	) ON [PRIMARY]

END
GO