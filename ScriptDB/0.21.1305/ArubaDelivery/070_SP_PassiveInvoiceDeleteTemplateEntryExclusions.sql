USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceDeleteTemplateEntryExclusions')
    DROP PROCEDURE [dbo].[PassiveInvoiceDeleteTemplateEntryExclusions]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceDeleteTemplateEntryExclusions]
	@TemplateEntryId INT
AS
BEGIN
	SET NOCOUNT ON;
	
	DELETE FROM PassiveInvoiceTemplateEntryExclusions
	WHERE PassiveInvoiceTemplateEntryId = @TemplateEntryId
END
GO
