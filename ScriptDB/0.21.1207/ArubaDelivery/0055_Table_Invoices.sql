USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoices') AND type = N'U')
BEGIN

	CREATE TABLE dbo.PassiveInvoices
	(
		PassiveInvoiceId INT NOT NULL IDENTITY(1, 1),
		PassiveInvoiceTemplateId INT NOT NULL,

		LastReconciliationExecutionId INT NULL,
		ReconciliationStatusId INT NOT NULL,
		ReconciliationErrorCode INT NULL,
		ReconciliationErrorDescription VARCHAR(100) NULL,

		[Number] VARCHAR(100) NOT NULL,
		[Date] DATETIME NOT NULL,
		CurrencyId INT NOT NULL,
		TotalNoVat DECIMAL(18, 2) NOT NULL,
		VatPercentage DECIMAL(18, 2) NOT NULL,
		VatValue DECIMAL(18, 2) NOT NULL,
		TotalVat DECIMAL(18, 2) NOT NULL,
		FileNamePdf VARCHAR(100) NOT NULL,
		FileName VARCHAR(100) NOT NULL,

		IsDeleted BIT NOT NULL DEFAULT 0,

		CONSTRAINT PK_PassiveInvoices PRIMARY KEY CLUSTERED (PassiveInvoiceId ASC),
		CONSTRAINT FK_PassiveInvoices_PassiveInvoiceTemplateId FOREIGN KEY (PassiveInvoiceTemplateId) REFERENCES PassiveInvoiceTemplates(PassiveInvoiceTemplateId) ON UPDATE CASCADE ON DELETE NO ACTION,
		CONSTRAINT FK_PassiveInvoices_ReconciliationStatusId FOREIGN KEY (ReconciliationStatusId) REFERENCES PassiveInvoiceReconciliationStatuses(PassiveInvoiceReconciliationStatusId) ON UPDATE NO ACTION ON DELETE NO ACTION,
	) ON [PRIMARY]

END
GO