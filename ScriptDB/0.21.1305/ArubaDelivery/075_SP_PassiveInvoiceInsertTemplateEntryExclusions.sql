USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceInsertTemplateEntryExclusions')
    DROP PROCEDURE [dbo].[PassiveInvoiceInsertTemplateEntryExclusions]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceInsertTemplateEntryExclusions]
	@PassiveInvoiceTemplateEntryId INT,
	@PassiveInvoiceReconciliationExclusionId INT
AS
BEGIN
	SET NOCOUNT ON;

	INSERT INTO PassiveInvoiceTemplateEntryExclusions([PassiveInvoiceTemplateEntryId],[PassiveInvoiceReconciliationExclusionId])
	VALUES (@PassiveInvoiceTemplateEntryId, @PassiveInvoiceReconciliationExclusionId)
END

GO