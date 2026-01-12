SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_RemoveDataFromSnapshot')
	DROP PROCEDURE [dbo].[USP_Notifications_RemoveDataFromSnapshot]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_RemoveDataFromSnapshot]
	@Limit INT
AS
BEGIN
	
	BEGIN TRAN;
	BEGIN TRY
	
		SELECT TOP (@Limit) [NotificationEventID], [ToDelete]
		  INTO #AllIds
		  FROM [NotificationEventsSnapshot]
		ORDER BY [NotificationEventID]


		DELETE [DeliveryData] WHERE [NotificationEventID] IN (SELECT [NotificationEventID] FROM #AllIds WHERE [ToDelete] = 1)
		DELETE [NotificationEventParameters] WHERE [NotificationEventID] IN (SELECT [NotificationEventID] FROM #AllIds WHERE [ToDelete] = 1)
		DELETE [NotificationEvents] WHERE [NotificationEventID] IN (SELECT [NotificationEventID] FROM #AllIds WHERE [ToDelete] = 1)

		DELETE [NotificationEventsSnapshot] WHERE [NotificationEventID] IN (SELECT [NotificationEventID] FROM #AllIds)

		COMMIT TRAN;
	END TRY
	BEGIN CATCH
		ROLLBACK TRAN;
	END CATCH
END
GO

COMMIT TRAN
GO
