USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetCheckCriteriaValues')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetCheckCriteriaValues]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetCheckCriteriaValues]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
        ccv.PassiveInvoiceCheckCriteriaValueId, ccv.Name

    FROM PassiveInvoiceCheckCriteriaValues ccv

    ORDER BY ccv.PassiveInvoiceCheckCriteriaValueId ASC

END
GO