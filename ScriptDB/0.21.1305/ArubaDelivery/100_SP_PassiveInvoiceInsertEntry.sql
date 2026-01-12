USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[PassiveInvoiceInsertEntry]
	@PassiveInvoiceProviderId INT, 
	@PassiveInvoiceEntryTypeId INT,
	@PassiveInvoiceEntryModeId INT,
	@PassiveInvoiceEntryBoundsStyleId INT,
	@Code VARCHAR(100),
	@Description VARCHAR(100),
	@ValidityStart Datetime, 
	@ValidityEnd Datetime,
	@UnitPrice DECIMAL(18,2),
	@CurrencyId INT,
	@CreatedByUser VARCHAR(50)
AS
BEGIN
	DECLARE @PassiveInvoiceEntryId INT;

	SET NOCOUNT ON;

	DECLARE @CreatedOnUtc DATETIME = GETUTCDATE();

	INSERT INTO PassiveInvoiceEntries (
			PassiveInvoiceProviderId,
			PassiveInvoiceEntryTypeId,
			PassiveInvoiceEntryModeId,
			PassiveInvoiceEntryBoundsStyleId,
			Code,
			Description,
			ValidityStart,
			ValidityEnd,
			UnitPrice,
			CurrencyId,
			CreatedOnUtc,
			CreatedByUser
		) VALUES (
			@PassiveInvoiceProviderId,
			@PassiveInvoiceEntryTypeId,
			@PassiveInvoiceEntryModeId,
			@PassiveInvoiceEntryBoundsStyleId,
			@Code,
			@Description,
			@ValidityStart,
			@ValidityEnd,
			@UnitPrice,
			@CurrencyId,
			@CreatedOnUtc,
			@CreatedByUser
		)
	
	SET @PassiveInvoiceEntryId = SCOPE_IDENTITY();

	SELECT @PassiveInvoiceEntryId AS PassiveInvoiceEntryId
END
GO
