USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

ALTER PROCEDURE [dbo].[PassiveInvoiceGetTemplateEntries]
	@TemplateId INT = NULL,
	@EntryTypeId INT = NULL,
	@Priority INT = NULL,
	@Code VARCHAR(100) = NULL,
	@ValidityStart DATETIME = NULL,
	@ValidityEnd DATETIME = NULL,
	@UnitPriceStart DECIMAL(18,2) = NULL,
	@UnitPriceEnd DECIMAL(18,2) = NULL,
    @ExclusionId INT = NULL
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
		TEMP_ENT.PassiveInvoiceTemplateEntryId, TEMP_ENT.PassiveInvoiceTemplateId, TEMP_ENT.PassiveInvoiceEntryId, TEMP_ENT.Priority,
		ENT.Code, ENT.Description, ENT.ValidityStart, ENT.ValidityEnd, ENT.UnitPrice, ENT.PassiveInvoiceEntryTypeId, ENT.CurrencyId,
		TEMP_ENT.CreatedOnUtc, TEMP_ENT.CreatedByUser, TEMP_ENT.LastModificationOnUtc, TEMP_ENT.LastModificationByUser
	
	FROM PassiveInvoiceTemplateEntries TEMP_ENT
	JOIN PassiveInvoiceTemplates TEMP ON TEMP.PassiveInvoiceTemplateId = TEMP_ENT.PassiveInvoiceTemplateId
	JOIN PassiveInvoiceEntries ENT ON ENT.PassiveInvoiceEntryId = TEMP_ENT.PassiveInvoiceEntryId

	WHERE TEMP_ENT.IsDeleted = 0
		AND TEMP_ENT.PassiveInvoiceTemplateId = @TemplateId
		AND (@EntryTypeId IS NULL OR ENT.PassiveInvoiceEntryTypeId = @EntryTypeId)
		AND (@Priority IS NULL OR  TEMP_ENT.Priority = @Priority)
		AND (@Code IS NULL OR ENT.Code like '%'+@Code+'%')
		AND (@ValidityStart IS NULL OR CAST(ENT.ValidityStart AS DATE) >= CAST(@ValidityStart AS DATE))
		AND (@ValidityEnd IS NULL OR CAST(ENT.ValidityEnd AS DATE) <= CAST(@ValidityEnd AS DATE))
		AND (@UnitPriceStart IS NULL OR ENT.UnitPrice >= @UnitPriceStart)
		AND (@UnitPriceEnd IS NULL OR ENT.UnitPrice <= @UnitPriceEnd)
		AND (@ExclusionId IS NULL OR EXISTS (SELECT TOP 1 1 FROM PassiveInvoiceTemplateEntryExclusions RE WHERE RE.PassiveInvoiceTemplateEntryId = TEMP_ENT.PassiveInvoiceTemplateEntryId AND RE.PassiveInvoiceReconciliationExclusionId = @ExclusionId))

	ORDER BY TEMP_ENT.PassiveInvoiceTemplateEntryId DESC
END
GO
