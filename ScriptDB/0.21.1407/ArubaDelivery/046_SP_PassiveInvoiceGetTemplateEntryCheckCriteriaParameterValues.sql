USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetTemplateEntryCheckCriteriaParameterValues')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetTemplateEntryCheckCriteriaParameterValues]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetTemplateEntryCheckCriteriaParameterValues]
    @PassiveInvoiceTemplateEntryId INT,
    @PassiveInvoiceCheckCriteriaParameterId INT = NULL
AS
BEGIN
	SET NOCOUNT ON;

    SELECT
        teccp.PassiveInvoiceTemplateEntryId,
        ccp.PassiveInvoiceCheckCriteriaId,
        teccp.PassiveInvoiceCheckCriteriaParameterId,
        teccpv.PassiveInvoiceCheckCriteriaParameterValueId,
        ccpv.PassiveInvoiceCheckCriteriaValueId

    FROM PassiveInvoiceTemplateEntryCheckCriteriaParameters teccp
    JOIN PassiveInvoiceTemplateEntryCheckCriteriaParameterValues teccpv ON teccpv.PassiveInvoiceCheckCriteriaParameterId = teccp.PassiveInvoiceCheckCriteriaParameterId AND teccpv.PassiveInvoiceTemplateEntryId = teccp.PassiveInvoiceTemplateEntryId
    JOIN PassiveInvoiceCheckCriteriaParameters ccp ON ccp.PassiveInvoiceCheckCriteriaParameterId = teccp.PassiveInvoiceCheckCriteriaParameterId
    JOIN PassiveInvoiceCheckCriteriaParameterValues ccpv ON ccpv.PassiveInvoiceCheckCriteriaParameterValueId = teccpv.PassiveInvoiceCheckCriteriaParameterValueId

    WHERE teccp.PassiveInvoiceTemplateEntryId = @PassiveInvoiceTemplateEntryId
        AND (@PassiveInvoiceCheckCriteriaParameterId IS NULL OR teccp.PassiveInvoiceCheckCriteriaParameterId = @PassiveInvoiceCheckCriteriaParameterId)
END
GO
