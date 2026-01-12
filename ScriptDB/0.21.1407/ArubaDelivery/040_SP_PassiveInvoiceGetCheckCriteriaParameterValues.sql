USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetCheckCriteriaParameterValues')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetCheckCriteriaParameterValues]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetCheckCriteriaParameterValues]
    @PassiveInvoiceCheckCriteriaParameterValueId INT = NULL,
    @PassiveInvoiceCheckCriteriaParameterId INT = NULL
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
        ccpv.PassiveInvoiceCheckCriteriaParameterValueId, ccpv.PassiveInvoiceCheckCriteriaParameterId, ccv.Name

    FROM PassiveInvoiceCheckCriteriaParameterValues ccpv
    JOIN PassiveInvoiceCheckCriteriaValues ccv ON ccv.PassiveInvoiceCheckCriteriaValueId=ccpv.PassiveInvoiceCheckCriteriaValueId

    WHERE 1 = 1
        AND (@PassiveInvoiceCheckCriteriaParameterValueId IS NULL OR ccpv.PassiveInvoiceCheckCriteriaParameterValueId = @PassiveInvoiceCheckCriteriaParameterValueId)
        AND (@PassiveInvoiceCheckCriteriaParameterId IS NULL OR ccpv.PassiveInvoiceCheckCriteriaParameterId = @PassiveInvoiceCheckCriteriaParameterId)

    ORDER BY ccpv.PassiveInvoiceCheckCriteriaParameterValueId ASC

END
GO
