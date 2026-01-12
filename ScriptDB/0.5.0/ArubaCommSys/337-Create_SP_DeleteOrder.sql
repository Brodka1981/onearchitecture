SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'DeleteOrder')
    DROP PROCEDURE dbo.[DeleteOrder]
GO

CREATE PROCEDURE [dbo].[DeleteOrder]
	@OrderID int
AS
BEGIN
	DELETE FROM COMM_Orders 
		WHERE OrderID = @OrderID

	DELETE FROM COMM_OrderElements
		WHERE OrderID = @OrderID

	DELETE FROM COMM_OrderCustomerIdentities 
		WHERE OrderID = @OrderID

END




GO
COMMIT
GO
