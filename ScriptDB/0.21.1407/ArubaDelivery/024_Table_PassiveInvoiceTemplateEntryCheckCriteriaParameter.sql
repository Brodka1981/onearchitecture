USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceTemplateEntryCheckCriteriaParameters') AND type = N'U')
BEGIN
	CREATE TABLE dbo.PassiveInvoiceTemplateEntryCheckCriteriaParameters
	(
		PassiveInvoiceTemplateEntryId INT NOT NULL,
		PassiveInvoiceCheckCriteriaParameterId INT NOT NULL,

		CONSTRAINT PK_PassiveInvoiceTemplateEntryCheckCriteriaParameters
			PRIMARY KEY CLUSTERED (PassiveInvoiceTemplateEntryId ASC, PassiveInvoiceCheckCriteriaParameterId ASC),
		CONSTRAINT FK_PassiveInvoiceTemplateEntryCheckCriteriaParameters_PassiveInvoiceCheckCriteriaParameterId
			FOREIGN KEY (PassiveInvoiceCheckCriteriaParameterId)
			REFERENCES PassiveInvoiceCheckCriteriaParameters(PassiveInvoiceCheckCriteriaParameterId)
			ON UPDATE NO ACTION ON DELETE NO ACTION,
	) ON [PRIMARY]
END
GO
