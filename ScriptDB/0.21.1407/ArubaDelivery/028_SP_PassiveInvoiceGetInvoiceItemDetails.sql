USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

ALTER PROCEDURE [dbo].[PassiveInvoiceGetInvoiceItemDetails]
	@InvoiceItemId INT,
    @ColumnName VARCHAR(100) = NULL
AS
BEGIN
	SET NOCOUNT ON;
		
	SELECT 
		ITEM_DETT.PassiveInvoiceItemId, ITEM_DETT.ColumnName, ITEM_DETT.Value

    FROM PassiveInvoiceItemDetails ITEM_DETT

    WHERE ITEM_DETT.PassiveInvoiceItemId = @InvoiceItemId
			AND (@ColumnName IS NULL OR ITEM_DETT.ColumnName = ColumnName)

    ORDER BY ITEM_DETT.PassiveInvoiceItemId

END
GO
