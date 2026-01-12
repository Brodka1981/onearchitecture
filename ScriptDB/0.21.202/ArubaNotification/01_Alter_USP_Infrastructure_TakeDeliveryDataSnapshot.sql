SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotification]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_TakeDeliveryDataSnapshot')
	DROP PROCEDURE [dbo].[USP_Infrastructure_TakeDeliveryDataSnapshot]
GO

CREATE PROCEDURE [dbo].[USP_Infrastructure_TakeDeliveryDataSnapshot]
	@TimeOutForFailedDataInMinutes INT,
	@TotRec INT = NULL OUTPUT
AS
BEGIN

	DECLARE @NOW DATETIME = GETUTCDATE()

	DELETE FROM DeliveryDataSnapshot;
	 
	INSERT INTO DeliveryDataSnapshot
	SELECT ROW_NUMBER() OVER (ORDER BY CreatedOnUtc, ModifiedOnUtc, NotificationEventID) As RowNum, 
           ID,
			(CASE (SELECT COUNT(*) 
			         FROM DeliverData
					WHERE NotificationEventID = dd.NotificationEventID  
					  AND (	/* Queued or Delivering must be deleted after 2 week */
							(StatusID IN (1,2) AND CreatedOnUtc IS NOT NULL AND CreatedOnUTC > DATEADD(DAY, - 14, @NOW))
						 OR (StatusID = 4 AND CreatedOnUtc IS NOT NULL AND CreatedOnUTC > DATEADD(MINUTE, - @TimeOutForFailedDataInMinutes, @NOW)))
					  )
			 WHEN 0 THEN 1
			 ELSE 0
			END) AS ToDelete
		FROM DeliverData dd


	SELECT @TotRec = COUNT(*) FROM DeliveryDataSnapshot;

END
GO

COMMIT TRAN
GO
