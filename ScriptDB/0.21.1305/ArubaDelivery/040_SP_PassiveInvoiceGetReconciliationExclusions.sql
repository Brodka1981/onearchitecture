USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetReconciliationExclusions')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetReconciliationExclusions]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetReconciliationExclusions]
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT RE.PassiveInvoiceReconciliationExclusionId, RE.ShortName, RE.Description
	FROM PassiveInvoiceReconciliationExclusions RE
	ORDER BY RE.ShortName
END
GO
