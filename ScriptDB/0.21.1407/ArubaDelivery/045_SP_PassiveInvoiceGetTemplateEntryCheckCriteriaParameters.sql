USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetTemplateEntryCheckCriteriaParameters')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetTemplateEntryCheckCriteriaParameters]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetTemplateEntryCheckCriteriaParameters]
    @PassiveInvoiceTemplateEntryId INT
AS
BEGIN
	SET NOCOUNT ON;

    SELECT
        teccp.PassiveInvoiceTemplateEntryId,
        ccp.PassiveInvoiceCheckCriteriaId,
        teccp.PassiveInvoiceCheckCriteriaParameterId,
        ccp.PassiveInvoiceProviderId,
        ccp.PassiveInvoiceCheckCriteriaParameterTypeId,
        ccp.Name,
        ccp.Kind

    FROM PassiveInvoiceTemplateEntryCheckCriteriaParameters teccp
    JOIN PassiveInvoiceCheckCriteriaParameters ccp ON ccp.PassiveInvoiceCheckCriteriaParameterId = teccp.PassiveInvoiceCheckCriteriaParameterId

    WHERE teccp.PassiveInvoiceTemplateEntryId = @PassiveInvoiceTemplateEntryId

END
GO
