USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceDeleteMatchCriteria')
    DROP PROCEDURE [dbo].[PassiveInvoiceDeleteMatchCriteria]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceDeleteMatchCriteria]
	@PassiveInvoiceMatchCriteriaId INT, 
	@LastModificationByUser VARCHAR(50)
AS
BEGIN

	DECLARE @LastModificationOnUtc Datetime = GETUTCDATE();
	
	UPDATE [dbo].[PassiveInvoiceMatchCriterias] SET LastModificationOnUtc = @LastModificationOnUtc,
		LastModificationByUser = @LastModificationByUser,
		IsDeleted = 1
	WHERE PassiveInvoiceMatchCriteriaId = @PassiveInvoiceMatchCriteriaId

END

GO