USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceDeleteTemplate')
    DROP PROCEDURE [dbo].[PassiveInvoiceDeleteTemplate]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceDeleteTemplate]
	@PassiveInvoiceTemplateId INT, 
	@LastModificationByUser VARCHAR(50)
AS
BEGIN

	DECLARE @LastModificationOnUtc Datetime = GETUTCDATE();
	
	UPDATE [dbo].[PassiveInvoiceTemplates] SET LastModificationOnUtc = @LastModificationOnUtc,
		LastModificationByUser = @LastModificationByUser,
		IsDeleted = 1
	WHERE PassiveInvoiceTemplateId = @PassiveInvoiceTemplateId
	
	UPDATE [dbo].[PassiveInvoiceTemplateEntries] SET LastModificationOnUtc = @LastModificationOnUtc,
		LastModificationByUser = @LastModificationByUser,
		IsDeleted = 1
	WHERE PassiveInvoiceTemplateId = @PassiveInvoiceTemplateId
	
	DELETE FROM [dbo].[PassiveInvoiceTemplateEntryMatchCriterias]
	WHERE PassiveInvoiceTemplateEntryId IN
	(SELECT PassiveInvoiceTemplateEntryId FROM PassiveInvoiceTemplateEntries WHERE PassiveInvoiceTemplateId = @PassiveInvoiceTemplateId)
END

GO