USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetInvoiceItemDetails')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetInvoiceItemDetails]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetInvoiceItemDetails]
	@InvoiceId INT,
    @ColumnName VARCHAR(100) = NULL
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
		ITEM_DETT.PassiveInvoiceItemId, ITEM_DETT.ColumnName, ITEM_DETT.Value

    FROM PassiveInvoiceItemDetails ITEM_DETT
        INNER JOIN PassiveInvoiceItems ITEM ON ITEM.PassiveInvoiceItemId = ITEM_DETT.PassiveInvoiceItemId

    WHERE ITEM.PassiveInvoiceId = @InvoiceId
			AND (@ColumnName IS NULL OR ITEM_DETT.ColumnName = ColumnName)

    ORDER BY ITEM_DETT.PassiveInvoiceItemId

END

GO