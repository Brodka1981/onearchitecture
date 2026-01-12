USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceTemplateEntryExclusions') AND type = N'U')
BEGIN
	CREATE TABLE dbo.PassiveInvoiceTemplateEntryExclusions
	(
		PassiveInvoiceTemplateEntryId INT NOT NULL,
		PassiveInvoiceReconciliationExclusionId INT NOT NULL,
		
		CONSTRAINT PK_PassiveInvoiceTemplateEntryExclusions PRIMARY KEY CLUSTERED (PassiveInvoiceTemplateEntryId, PassiveInvoiceReconciliationExclusionId  ASC),
		
		CONSTRAINT FK_PassiveInvoiceTemplateEntryExclusions_PassiveInvoiceTemplateEntryId FOREIGN KEY (PassiveInvoiceTemplateEntryId) REFERENCES PassiveInvoiceTemplateEntries(PassiveInvoiceTemplateEntryId),
		CONSTRAINT FK_PassiveInvoiceTemplateEntryExclusions_PassiveInvoiceReconciliationExclusionId FOREIGN KEY (PassiveInvoiceReconciliationExclusionId) REFERENCES PassiveInvoiceReconciliationExclusions(PassiveInvoiceReconciliationExclusionId)
	) ON [PRIMARY]
END
GO
