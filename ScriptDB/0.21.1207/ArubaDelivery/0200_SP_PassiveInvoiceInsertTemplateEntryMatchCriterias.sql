USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceInsertTemplateEntryMatchCriterias')
    DROP PROCEDURE [dbo].[PassiveInvoiceInsertTemplateEntryMatchCriterias]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceInsertTemplateEntryMatchCriterias]
	@PassiveInvoiceTemplateEntryId INT,
	@PassiveInvoiceMatchCriteriaId INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	INSERT INTO PassiveInvoiceTemplateEntryMatchCriterias([PassiveInvoiceTemplateEntryId],[PassiveInvoiceMatchCriteriaId])
	VALUES (@PassiveInvoiceTemplateEntryId, @PassiveInvoiceMatchCriteriaId)
	
END

GO