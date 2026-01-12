USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceUpdateEntry')
    DROP PROCEDURE [dbo].[PassiveInvoiceUpdateEntry]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceUpdateEntry]
	@PassiveInvoiceEntryId INT,
	@PassiveInvoiceEntryTypeId INT,
	@PassiveInvoiceProviderId INT,
	@Code VARCHAR(100),
	@Description VARCHAR(100),
	@ValidityStart Datetime, 
	@ValidityEnd Datetime,
	@UnitPrice DECIMAL(18,2),
	@CurrencyId INT,
	@LastModificationByUser VARCHAR(50)
AS
BEGIN

	DECLARE @LastModificationOnUtc Datetime = GETUTCDATE();

    UPDATE [dbo].[PassiveInvoiceEntries] SET
		PassiveInvoiceEntryTypeId = @PassiveInvoiceEntryTypeId,
		PassiveInvoiceProviderId = @PassiveInvoiceProviderId,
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