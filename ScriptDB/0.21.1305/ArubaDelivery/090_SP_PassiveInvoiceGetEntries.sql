USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[PassiveInvoiceGetEntries]
	@ProviderId INT = NULL,
	@EntryTypeId INT = NULL,
	@Code VARCHAR(50) = NULL,
	@Description VARCHAR(50) = NULL,
	@ValidityStart DATETIME = NULL,
	@ValidityEnd DATETIME = NULL,
	@UnitPriceStart DECIMAL(18,2) = NULL,
	@UnitPriceEnd DECIMAL(18,2) = NULL,
	@CurrencyId INT = NULL
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
        ENT.PassiveInvoiceEntryId, ENT.PassiveInvoiceProviderId, ENT.PassiveInvoiceEntryTypeId,
		ENT_TYPE.PassiveInvoiceEntryTemporalTypeId, ENT.PassiveInvoiceEntryModeId, ENT.PassiveInvoiceEntryBoundsStyleId,
        ENT.Code, ENT.Description, ENT.ValidityStart, ENT.ValidityEnd, ENT.UnitPrice, ENT.CurrencyId,
        ENT.CreatedOnUtc, ENT.CreatedByUser, ENT.LastModificationOnUtc, ENT.LastModificationByUser

    FROM PassiveInvoiceEntries ENT
	JOIN PassiveInvoiceEntryTypes ENT_TYPE ON ENT_TYPE.PassiveInvoiceEntryTypeId = ENT.PassiveInvoiceEntryTypeId

    WHERE ENT.IsDeleted = 0
		AND (@ProviderId IS NULL OR ENT.PassiveInvoiceProviderId = @ProviderId)
		AND (@EntryTypeId IS NULL OR ENT.PassiveInvoiceEntryTypeId = @EntryTypeId)
		AND (@Code IS NULL OR  ENT.Code like '%'+@Code+'%')
		AND (@Description IS NULL OR  ENT.Description like '%'+@Description+'%')
		AND (@ValidityStart IS NULL OR CAST(ENT.ValidityStart AS DATE) >= CAST(@ValidityStart AS DATE))
		AND (@ValidityEnd IS NULL OR CAST(ENT.ValidityEnd AS DATE) <= CAST(@ValidityEnd AS DATE))
		AND (@UnitPriceStart IS NULL OR  ENT.UnitPrice >= @UnitPriceStart)
		AND (@UnitPriceEnd IS NULL OR  ENT.UnitPrice <= @UnitPriceEnd)
		AND (@CurrencyId IS NULL OR  ENT.CurrencyId = @CurrencyId)

    ORDER BY ENT.PassiveInvoiceEntryId DESC
END
GO
