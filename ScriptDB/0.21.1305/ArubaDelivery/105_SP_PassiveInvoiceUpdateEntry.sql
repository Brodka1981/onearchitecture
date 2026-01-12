USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[PassiveInvoiceUpdateEntry]
	@PassiveInvoiceEntryId INT,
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
	@LastModificationByUser VARCHAR(50)
AS
BEGIN
	DECLARE @LastModificationOnUtc DATETIME = GETUTCDATE();

    UPDATE PassiveInvoiceEntries SET
		PassiveInvoiceProviderId = @PassiveInvoiceProviderId,
		PassiveInvoiceEntryTypeId = @PassiveInvoiceEntryTypeId,
		PassiveInvoiceEntryModeId = @PassiveInvoiceEntryModeId,
		PassiveInvoiceEntryBoundsStyleId = @PassiveInvoiceEntryBoundsStyleId,
		Code = @Code,
		Description = @Description,
		ValidityStart = @ValidityStart,
		ValidityEnd = @ValidityEnd,
		UnitPrice = @UnitPrice,
		CurrencyId = @CurrencyId,
		LastModificationOnUtc = @LastModificationOnUtc,
		LastModificationByUser = @LastModificationByUser
	WHERE PassiveInvoiceEntryId = @PassiveInvoiceEntryId
END
GO
