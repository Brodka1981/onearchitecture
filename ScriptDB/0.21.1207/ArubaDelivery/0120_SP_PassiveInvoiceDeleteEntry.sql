USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceDeleteEntry')
    DROP PROCEDURE [dbo].[PassiveInvoiceDeleteEntry]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceDeleteEntry]
	@PassiveInvoiceEntryId INT, 
	@LastModificationByUser VARCHAR(50)
AS
BEGIN

	DECLARE @LastModificationOnUtc Datetime = GETUTCDATE();
	
	UPDATE [dbo].[PassiveInvoiceEntries] SET LastModificationOnUtc = @LastModificationOnUtc,
		LastModificationByUser = @LastModificationByUser,
		IsDeleted = 1
	WHERE PassiveInvoiceEntryId = @PassiveInvoiceEntryId

END

GO