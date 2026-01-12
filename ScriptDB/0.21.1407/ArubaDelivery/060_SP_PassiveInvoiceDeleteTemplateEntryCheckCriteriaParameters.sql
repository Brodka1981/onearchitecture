USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceDeleteTemplateEntryCheckCriteriaParameters')
    DROP PROCEDURE [dbo].[PassiveInvoiceDeleteTemplateEntryCheckCriteriaParameters]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceDeleteTemplateEntryCheckCriteriaParameters]
    @PassiveInvoiceTemplateEntryId INT
AS
BEGIN
	SET NOCOUNT ON;

    DELETE FROM PassiveInvoiceTemplateEntryCheckCriteriaParameterValues
        WHERE PassiveInvoiceTemplateEntryId = @PassiveInvoiceTemplateEntryId

	DELETE FROM PassiveInvoiceTemplateEntryCheckCriteriaParameters
        WHERE PassiveInvoiceTemplateEntryId = @PassiveInvoiceTemplateEntryId
END
GO
