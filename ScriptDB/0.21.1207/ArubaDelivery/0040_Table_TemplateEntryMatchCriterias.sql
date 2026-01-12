USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceTemplateEntryMatchCriterias') AND type = N'U')
BEGIN

	CREATE TABLE dbo.PassiveInvoiceTemplateEntryMatchCriterias
	(
		PassiveInvoiceTemplateEntryId INT NOT NULL,
		PassiveInvoiceMatchCriteriaId INT NOT NULL,
		
		CONSTRAINT PK_PassiveInvoiceTemplateEntryMatchCriterias PRIMARY KEY CLUSTERED (PassiveInvoiceTemplateEntryId ASC, PassiveInvoiceMatchCriteriaId ASC),
		CONSTRAINT FK_PassiveInvoiceTemplateEntryMatchCriterias_PassiveInvoiceTemplateEntryId FOREIGN KEY (PassiveInvoiceTemplateEntryId) REFERENCES PassiveInvoiceTemplateEntries(PassiveInvoiceTemplateEntryId) ON UPDATE NO ACTION ON DELETE NO ACTION,
		CONSTRAINT FK_PassiveInvoiceTemplateEntryMatchCriterias_PassiveInvoiceMatchCriteriaId FOREIGN KEY (PassiveInvoiceMatchCriteriaId) REFERENCES PassiveInvoiceMatchCriterias(PassiveInvoiceMatchCriteriaId) ON UPDATE NO ACTION ON DELETE NO ACTION,
	) ON [PRIMARY]

END
GO