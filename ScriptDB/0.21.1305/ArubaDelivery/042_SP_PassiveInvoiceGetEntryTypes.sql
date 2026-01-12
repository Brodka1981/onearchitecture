USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetEntryTypes')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetEntryTypes]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetEntryTypes]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT ENT_TYPE.PassiveInvoiceEntryTypeId, ENT_TYPE.Name, ENT_TYPE.PassiveInvoiceEntryTemporalTypeId
	FROM PassiveInvoiceEntryTypes ENT_TYPE
	ORDER BY ENT_TYPE.PassiveInvoiceEntryTypeId
END
GO