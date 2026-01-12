USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceInsertTemplateEntryCheckCriteriaParameter')
    DROP PROCEDURE [dbo].[PassiveInvoiceInsertTemplateEntryCheckCriteriaParameter]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceInsertTemplateEntryCheckCriteriaParameter]
    @PassiveInvoiceTemplateEntryId INT,
    @PassiveInvoiceCheckCriteriaParameterId INT
AS
BEGIN
	SET NOCOUNT ON;

	INSERT INTO PassiveInvoiceTemplateEntryCheckCriteriaParameters(PassiveInvoiceTemplateEntryId, PassiveInvoiceCheckCriteriaParameterId)
	VALUES (@PassiveInvoiceTemplateEntryId, @PassiveInvoiceCheckCriteriaParameterId)
END
GO
