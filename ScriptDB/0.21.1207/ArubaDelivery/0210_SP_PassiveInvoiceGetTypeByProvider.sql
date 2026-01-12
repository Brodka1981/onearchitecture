USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetTypeByProvider')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetTypeByProvider]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetTypeByProvider]
	@ProviderId INT = NULL
AS
BEGIN
	SET NOCOUNT ON;

    SELECT 
        PassiveInvoiceTypeId, PassiveInvoiceProviderId, Name, EtlClassName
    FROM PassiveInvoiceTypes 
    WHERE (@ProviderId IS NULL OR PassiveInvoiceProviderId = @ProviderId)
    ORDER BY PassiveInvoiceTypeId

END

GO