USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetExclusionsByTemplateEntryId')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetExclusionsByTemplateEntryId]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetExclusionsByTemplateEntryId]
	@TemplateEntryId INT 
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
		TEMP_ENT.PassiveInvoiceTemplateEntryId, RE.PassiveInvoiceReconciliationExclusionId, RE.ShortName, RE.Description
		
	FROM PassiveInvoiceTemplateEntries TEMP_ENT
	JOIN PassiveInvoiceTemplateEntryExclusions TEMP_ENT_EXCL ON TEMP_ENT.PassiveInvoiceTemplateEntryId = TEMP_ENT_EXCL.PassiveInvoiceTemplateEntryId
    JOIN PassiveInvoiceReconciliationExclusions RE ON TEMP_ENT_EXCL.PassiveInvoiceReconciliationExclusionId = RE.PassiveInvoiceReconciliationExclusionId
	
	WHERE TEMP_ENT.IsDeleted = 0 
		AND TEMP_ENT.PassiveInvoiceTemplateEntryId = @TemplateEntryId
	
	ORDER BY RE.PassiveInvoiceReconciliationExclusionId
END
GO
