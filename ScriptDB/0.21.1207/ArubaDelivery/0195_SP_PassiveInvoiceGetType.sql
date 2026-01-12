USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetType')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetType]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetType]
	@TypeId INT 
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
        PassiveInvoiceTypeId, PassiveInvoiceProviderId, Name, EtlClassName

    FROM PassiveInvoiceTypes 

    WHERE PassiveInvoiceTypeId = @TypeId

    ORDER BY PassiveInvoiceTypeId

END

GO