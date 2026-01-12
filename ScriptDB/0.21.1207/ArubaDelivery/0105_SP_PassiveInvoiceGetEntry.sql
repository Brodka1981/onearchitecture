USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetEntry')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetEntry]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetEntry]
	@EntryId INT
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
        ENT.PassiveInvoiceEntryId, ENT.PassiveInvoiceProviderId, ENT.PassiveInvoiceEntryTypeId,
        ENT.Code, ENT.Description, ENT.ValidityStart, ENT.ValidityEnd, ENT.UnitPrice, ENT.CurrencyId,
        ENT.CreatedOnUtc, ENT.CreatedByUser, ENT.LastModificationOnUtc, ENT.LastModificationByUser

    FROM PassiveInvoiceEntries ENT

    WHERE ENT.PassiveInvoiceEntryId = @EntryId
        AND ENT.IsDeleted = 0

END

GO