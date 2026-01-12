USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetCheckCriteriaParameters')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetCheckCriteriaParameters]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetCheckCriteriaParameters]
    @PassiveInvoiceCheckCriteriaId INT = NULL,
    @PassiveInvoiceProviderId INT = NULL,
    @PassiveInvoiceCheckCriteriaParameterId INT = NULL
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
        ccp.PassiveInvoiceCheckCriteriaParameterId, ccp.PassiveInvoiceCheckCriteriaId,
        ccp.PassiveInvoiceProviderId, ccp.PassiveInvoiceCheckCriteriaParameterTypeId,
        ccp.Name, ccp.Kind

    FROM PassiveInvoiceCheckCriteriaParameters ccp

    WHERE 1 = 1
        AND (@PassiveInvoiceCheckCriteriaId IS NULL OR ccp.PassiveInvoiceCheckCriteriaId = @PassiveInvoiceCheckCriteriaId)
        AND (@PassiveInvoiceProviderId IS NULL OR ccp.PassiveInvoiceProviderId = @PassiveInvoiceProviderId)
        AND (@PassiveInvoiceCheckCriteriaParameterId IS NULL OR ccp.PassiveInvoiceCheckCriteriaParameterId = @PassiveInvoiceCheckCriteriaParameterId)

    ORDER BY ccp.PassiveInvoiceCheckCriteriaParameterId ASC

END
GO
