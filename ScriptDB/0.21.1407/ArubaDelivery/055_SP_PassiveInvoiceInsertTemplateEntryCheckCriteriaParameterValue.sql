USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceInsertTemplateEntryCheckCriteriaParameterValue')
    DROP PROCEDURE [dbo].[PassiveInvoiceInsertTemplateEntryCheckCriteriaParameterValue]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceInsertTemplateEntryCheckCriteriaParameterValue]
    @PassiveInvoiceTemplateEntryId INT,
    @PassiveInvoiceCheckCriteriaParameterId INT,
    @PassiveInvoiceCheckCriteriaParameterValueId INT
AS
BEGIN
	SET NOCOUNT ON;

	INSERT INTO PassiveInvoiceTemplateEntryCheckCriteriaParameterValues(PassiveInvoiceTemplateEntryId, PassiveInvoiceCheckCriteriaParameterId, PassiveInvoiceCheckCriteriaParameterValueId)
	VALUES (@PassiveInvoiceTemplateEntryId, @PassiveInvoiceCheckCriteriaParameterId, @PassiveInvoiceCheckCriteriaParameterValueId)
END
GO
