USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetTemplateEntries')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetTemplateEntries]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetTemplateEntries]
	@TemplateId INT = NULL,
	@EntryTypeId INT = NULL,
	@Code VARCHAR(100) = NULL,
	@ValidityStart DATETIME = NULL,
	@ValidityEnd DATETIME = NULL,
	@UnitPriceStart DECIMAL(18,2) = NULL,
	@UnitPriceEnd DECIMAL(18,2) = NULL
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
		TEMP_ENT.PassiveInvoiceTemplateEntryId, TEMP_ENT.PassiveInvoiceTemplateId, TEMP_ENT.PassiveInvoiceEntryId,
		ENT.Code, ENT.Description, ENT.ValidityStart, ENT.ValidityEnd, ENT.UnitPrice, ENT.PassiveInvoiceEntryTypeId, ENT.CurrencyId,
		TEMP_ENT.CreatedOnUtc, TEMP_ENT.CreatedByUser, TEMP_ENT.LastModificationOnUtc, TEMP_ENT.LastModificationByUser
	
	FROM PassiveInvoiceTemplateEntries TEMP_ENT
	JOIN PassiveInvoiceTemplates TEMP ON TEMP.PassiveInvoiceTemplateId = TEMP_ENT.PassiveInvoiceTemplateId
	JOIN PassiveInvoiceEntries ENT ON ENT.PassiveInvoiceEntryId = TEMP_ENT.PassiveInvoiceEntryId

	WHERE TEMP_ENT.IsDeleted = 0
			AND (@TemplateId IS NULL OR TEMP_ENT.PassiveInvoiceTemplateId = @TemplateId)
			AND (@EntryTypeId IS NULL OR ENT.PassiveInvoiceEntryTypeId = @EntryTypeId)
			AND (@Code IS NULL OR ENT.Code like '%'+@Code+'%')
			AND (@ValidityStart IS NULL OR CAST(ENT.ValidityStart AS DATE) >= CAST(@ValidityStart AS DATE))
			AND (@ValidityEnd IS NULL OR CAST(ENT.ValidityEnd AS DATE) <= CAST(@ValidityEnd AS DATE))
			AND (@UnitPriceStart IS NULL OR  ENT.UnitPrice >= @UnitPriceStart)
			AND (@UnitPriceEnd IS NULL OR  ENT.UnitPrice <= @UnitPriceEnd)

	ORDER BY TEMP_ENT.PassiveInvoiceTemplateEntryId
END

GO