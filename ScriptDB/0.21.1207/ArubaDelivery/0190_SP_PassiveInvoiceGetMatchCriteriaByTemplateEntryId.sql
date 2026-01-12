USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetMatchCriteriaByTemplateEntryId')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetMatchCriteriaByTemplateEntryId]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetMatchCriteriaByTemplateEntryId]
	@TemplateEntryId INT = NULL
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
		TEMP_ENT.PassiveInvoiceTemplateEntryId, CRI.PassiveInvoiceMatchCriteriaId, CRI.Name, CRI.Value
	
	FROM PassiveInvoiceTemplateEntries TEMP_ENT
	JOIN PassiveInvoiceTemplateEntryMatchCriterias TEMP_CRI ON TEMP_CRI.PassiveInvoiceTemplateEntryId = TEMP_ENT.PassiveInvoiceTemplateEntryId
    JOIN PassiveInvoiceMatchCriterias CRI ON TEMP_CRI.PassiveInvoiceMatchCriteriaId = CRI.PassiveInvoiceMatchCriteriaId
    

	WHERE TEMP_ENT.IsDeleted = 0
            AND TEMP_ENT.PassiveInvoiceTemplateEntryId = @TemplateEntryId

	ORDER BY TEMP_ENT.PassiveInvoiceTemplateEntryId
END

GO