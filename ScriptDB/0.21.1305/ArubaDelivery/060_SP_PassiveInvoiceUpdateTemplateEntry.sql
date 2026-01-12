USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[PassiveInvoiceUpdateTemplateEntry]
	@PassiveInvoiceTemplateEntryId INT, 
	@EntryId INT,
	@Priority INT,
	@LastModificationByUser VARCHAR(50)
AS
BEGIN

	DECLARE @LastModificationOnUtc Datetime = GETUTCDATE();

    UPDATE [dbo].[PassiveInvoiceTemplateEntries] SET PassiveInvoiceEntryId = @EntryId,
		Priority = @Priority,
		LastModificationOnUtc = @LastModificationOnUtc,
		LastModificationByUser = @LastModificationByUser
		
	WHERE PassiveInvoiceTemplateEntryId = @PassiveInvoiceTemplateEntryId

END
GO
