USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceDeleteTemplateEntryMatchCriterias')
    DROP PROCEDURE [dbo].[PassiveInvoiceDeleteTemplateEntryMatchCriterias]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceDeleteTemplateEntryMatchCriterias]
	@PassiveInvoiceTemplateEntryId INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	DELETE FROM [dbo].[PassiveInvoiceTemplateEntryMatchCriterias]
    WHERE PassiveInvoiceTemplateEntryId = @PassiveInvoiceTemplateEntryId
	
END

GO