USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceInsertEntry')
    DROP PROCEDURE [dbo].[PassiveInvoiceInsertEntry]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceInsertEntry]
	@PassiveInvoiceProviderId INT, 
	@PassiveInvoiceEntryTypeId INT, 
	@Code VARCHAR(100),
	@Description VARCHAR(100),
	@ValidityStart Datetime, 
	@ValidityEnd Datetime,
	@UnitPrice DECIMAL(18,2),
	@CurrencyId INT,
	@CreatedByUser VARCHAR(50)
AS
BEGIN
	DECLARE @PassiveInvoiceEntryId int;
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @CreatedOnUtc Datetime = GETUTCDATE();

    -- Insert statements for procedure here
	INSERT INTO PassiveInvoiceEntries([PassiveInvoiceProviderId],[PassiveInvoiceEntryTypeId],[Code],[Description],[ValidityStart],[ValidityEnd],[UnitPrice], [CurrencyId],[CreatedOnUtc],[CreatedByUser])
	VALUES (@PassiveInvoiceProviderId, @PassiveInvoiceEntryTypeId, @Code, @Description, @ValidityStart, @ValidityEnd, @UnitPrice, @CurrencyId, @CreatedOnUtc, @CreatedByUser)
	
	SET @PassiveInvoiceEntryId = SCOPE_IDENTITY();

	SELECT @PassiveInvoiceEntryId AS PassiveInvoiceEntryId
END

GO