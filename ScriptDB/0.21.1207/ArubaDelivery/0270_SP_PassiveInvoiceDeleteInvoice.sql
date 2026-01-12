USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceDeleteInvoice')
    DROP PROCEDURE [dbo].[PassiveInvoiceDeleteInvoice]
GO
		
CREATE PROCEDURE [dbo].[PassiveInvoiceDeleteInvoice]
	@PassiveInvoiceId INT
AS
BEGIN
	SET NOCOUNT ON;

    UPDATE [dbo].[PassiveInvoices] 
        SET IsDeleted = 1
        WHERE PassiveInvoiceId = @PassiveInvoiceId

END

GO
