SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdatePaymentStatus')
    DROP PROCEDURE dbo.[UpdatePaymentStatus]
GO

CREATE PROCEDURE [dbo].[UpdatePaymentStatus]
	@PaymentID int,
	@PaymentStatusID int,
	@ModifiedBy varchar(64),
	@ModifiedOnUtc datetime
AS
BEGIN

	UPDATE [dbo].[COMM_Payments]
	   SET PaymentStatusID = @PaymentStatusID,
		   ModifiedBy = @ModifiedBy,		   
		   ModifiedOnUct = @ModifiedOnUtc
	 WHERE PaymentID = @PaymentID
	 
END


GO
COMMIT
GO