USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceUpdateTemplateEntry')
    DROP PROCEDURE [dbo].[PassiveInvoiceUpdateTemplateEntry]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceUpdateTemplateEntry]
	@PassiveInvoiceTemplateEntryId INT, 
	@EntryId INT,
	@LastModificationByUser VARCHAR(50)
AS
BEGIN

	DECLARE @LastModificationOnUtc Datetime = GETUTCDATE();

    UPDATE [dbo].[PassiveInvoiceTemplateEntries] SET PassiveInvoiceEntryId = @EntryId,
		LastModificationOnUtc = @LastModificationOnUtc,
		LastModificationByUser = @LastModificationByUser
	WHERE PassiveInvoiceTemplateEntryId = @PassiveInvoiceTemplateEntryId

END

GO