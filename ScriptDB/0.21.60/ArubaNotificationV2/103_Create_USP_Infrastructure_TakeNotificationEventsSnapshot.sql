SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_TakeNotificationEventsSnapshot')
	DROP PROCEDURE [dbo].[USP_Notifications_TakeNotificationEventsSnapshot]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_TakeNotificationEventsSnapshot]
	@TotNotifications INT = NULL OUTPUT,
	@TotDeliveryData INT = NULL OUTPUT
AS
BEGIN
	DELETE FROM NotificationEventsSnapshot;
	 
	INSERT INTO NotificationEventsSnapshot (NotificationEventID, DeliveryDataCount, ToDelete)
	SELECT NotificationEventID,
		   COUNT(dd.DeliveryDataID) As DeliveryDataCount,
		   (CASE (SELECT COUNT(*) 
			        FROM DeliveryData i_dd INNER JOIN NotificationEvents i_ne 
					  ON i_dd.NotificationEventID = i_ne.NotificationEventID
				   WHERE i_dd.NotificationEventID = dd.NotificationEventID  
					 AND (StatusID IN (1,2) 
						OR (StatusID = 4 AND i_dd.Retries < i_ne.MaxRetries)))
			 WHEN 0 THEN 1
			 ELSE 0
			END) AS ToDelete
		FROM DeliveryData dd
		GROUP BY dd.NotificationEventID


	SELECT @TotNotifications = COUNT(*), @TotDeliveryData = SUM(DeliveryDataCount) FROM NotificationEventsSnapshot;

END
GO

COMMIT TRAN
