SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateOrderStatus')
    DROP PROCEDURE dbo.[UpdateOrderStatus]
GO

CREATE PROCEDURE [dbo].[UpdateOrderStatus]
	@OrderCode varchar(64),
	@OrderStatusID int,
	@ModifiedBy varchar(64),
	@ModifiedOnUtc datetime
AS
BEGIN

	UPDATE [dbo].[COMM_Orders]
	   SET StatusID = @OrderStatusID,
		   ModifiedBy = @ModifiedBy,		   
		   ModifiedOnUct = @ModifiedOnUtc
	 WHERE OrderCode = @OrderCode
	 
END



GO
COMMIT
GO
