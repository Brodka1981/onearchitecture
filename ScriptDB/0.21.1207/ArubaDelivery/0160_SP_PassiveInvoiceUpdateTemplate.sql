USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceUpdateTemplate')
    DROP PROCEDURE [dbo].[PassiveInvoiceUpdateTemplate]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceUpdateTemplate]
	@PassiveInvoiceTemplateId INT, 
    @PassiveInvoiceTypeId INT, 
	@Name VARCHAR(100),
	@Description VARCHAR(100),
	@LastModificationByUser VARCHAR(50)
AS
BEGIN

	DECLARE @LastModificationOnUtc Datetime = GETUTCDATE();

    UPDATE [dbo].[PassiveInvoiceTemplates] SET PassiveInvoiceTypeId = @PassiveInvoiceTypeId,
        Name = @Name,
		Description = @Description,
		LastModificationOnUtc = @LastModificationOnUtc,
		LastModificationByUser = @LastModificationByUser
	WHERE PassiveInvoiceTemplateId = @PassiveInvoiceTemplateId

END

GO