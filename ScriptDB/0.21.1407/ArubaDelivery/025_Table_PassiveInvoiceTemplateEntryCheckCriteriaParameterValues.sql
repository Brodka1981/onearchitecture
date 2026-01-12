USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceTemplateEntryCheckCriteriaParameterValues') AND type = N'U')
BEGIN
	CREATE TABLE dbo.PassiveInvoiceTemplateEntryCheckCriteriaParameterValues
	(
		PassiveInvoiceTemplateEntryId INT NOT NULL,
		PassiveInvoiceCheckCriteriaParameterId INT NOT NULL,
		PassiveInvoiceCheckCriteriaParameterValueId INT NOT NULL,

		CONSTRAINT PK_PassiveInvoiceTemplateEntryCheckCriteriaParameterValues
			PRIMARY KEY CLUSTERED (PassiveInvoiceTemplateEntryId ASC, PassiveInvoiceCheckCriteriaParameterId ASC, PassiveInvoiceCheckCriteriaParameterValueId ASC),
		CONSTRAINT FK_PassiveInvoiceTemplateEntryCheckCriteriaParameterValues_PassiveInvoiceEntryCheckCriteriaParameter
			FOREIGN KEY (PassiveInvoiceTemplateEntryId, PassiveInvoiceCheckCriteriaParameterId)
			REFERENCES PassiveInvoiceTemplateEntryCheckCriteriaParameters(PassiveInvoiceTemplateEntryId, PassiveInvoiceCheckCriteriaParameterId)
			ON UPDATE NO ACTION ON DELETE NO ACTION,
		CONSTRAINT FK_PassiveInvoiceTemplateEntryCheckCriteriaParameterValues_PassiveInvoiceCheckCriteriaParameterValueId
			FOREIGN KEY (PassiveInvoiceCheckCriteriaParameterValueId)
			REFERENCES PassiveInvoiceCheckCriteriaParameterValues(PassiveInvoiceCheckCriteriaParameterValueId)
			ON UPDATE NO ACTION ON DELETE NO ACTION,
	) ON [PRIMARY]
END
GO
