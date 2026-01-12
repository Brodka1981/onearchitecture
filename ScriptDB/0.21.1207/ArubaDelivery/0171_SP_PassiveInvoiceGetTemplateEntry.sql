USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetTemplateEntry')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetTemplateEntry]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetTemplateEntry]
	@TemplateEntryId INT
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
		TEMP_ENT.PassiveInvoiceTemplateEntryId, TEMP_ENT.PassiveInvoiceTemplateId, TEMP_ENT.PassiveInvoiceEntryId,
		ENT.Code, ENT.Description, ENT.ValidityStart, ENT.ValidityEnd, ENT.UnitPrice, ENT.PassiveInvoiceEntryTypeId, ENT.CurrencyId,
		TEMP_ENT.CreatedOnUtc, TEMP_ENT.CreatedByUser, TEMP_ENT.LastModificationOnUtc, TEMP_ENT.LastModificationByUser
	
	FROM PassiveInvoiceTemplateEntries TEMP_ENT
	JOIN PassiveInvoiceEntries ENT ON ENT.PassiveInvoiceEntryId = TEMP_ENT.PassiveInvoiceEntryId

	WHERE TEMP_ENT.PassiveInvoiceTemplateEntryId = @TemplateEntryId
		AND TEMP_ENT.IsDeleted = 0

	ORDER BY TEMP_ENT.PassiveInvoiceTemplateEntryId
END

GO