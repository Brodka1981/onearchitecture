SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateSignalledPaymentStatus')
    DROP PROCEDURE dbo.[UpdateSignalledPaymentStatus]
GO

CREATE PROCEDURE [dbo].[UpdateSignalledPaymentStatus]
	@SignalledPaymentID int,
	@SignalledPaymentStatusID int,
	@ModifiedBy varchar(64),
	@ModifiedOnUtc datetime
AS
BEGIN

	UPDATE [dbo].[COMM_SignalledPayments]
	   SET SignalledPaymentStatusID = @SignalledPaymentStatusID,
		   ModifiedBy = @ModifiedBy,
		   ModifiedOnUct = @ModifiedOnUtc
	 WHERE SignalledPaymentID = @SignalledPaymentID
	 
END


GO
COMMIT
GO