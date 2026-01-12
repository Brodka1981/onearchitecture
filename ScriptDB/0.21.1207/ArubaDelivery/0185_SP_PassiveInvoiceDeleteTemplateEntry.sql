USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceDeleteTemplateEntry')
    DROP PROCEDURE [dbo].[PassiveInvoiceDeleteTemplateEntry]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceDeleteTemplateEntry]
	@PassiveInvoiceTemplateEntryId INT, 
	@LastModificationByUser VARCHAR(50)
AS
BEGIN

	DECLARE @LastModificationOnUtc Datetime = GETUTCDATE();
	
	UPDATE [dbo].[PassiveInvoiceTemplateEntries] SET LastModificationOnUtc = @LastModificationOnUtc,
		LastModificationByUser = @LastModificationByUser,
		IsDeleted = 1
	WHERE PassiveInvoiceTemplateEntryId = @PassiveInvoiceTemplateEntryId

END

GO