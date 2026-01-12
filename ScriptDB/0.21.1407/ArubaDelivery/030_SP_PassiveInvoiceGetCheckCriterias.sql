USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetCheckCriterias')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetCheckCriterias]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetCheckCriterias]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
        cc.PassiveInvoiceCheckCriteriaId, cc.Name , cc.Description, cc.IsImplicit, cc.CheckerClassName

    FROM PassiveInvoiceCheckCriterias cc

    ORDER BY cc.PassiveInvoiceCheckCriteriaId ASC

END
GO
